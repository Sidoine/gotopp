param([string]$Legacy = $env:GOTOPP_LEGACY)
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'GotoSharp/GotoSharp.csproj'
$cases = Get-Content (Join-Path $PSScriptRoot 'manifest.json') -Raw | ConvertFrom-Json
dotnet build $project --nologo -v:q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$registrySmoke = Join-Path $PSScriptRoot 'registry/GotoPP.RegistrySmoke.csproj'
dotnet run --project $registrySmoke --nologo -v:q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$languageServiceSmoke = Join-Path $PSScriptRoot 'language-service/GotoPP.LanguageServiceSmoke.csproj'
dotnet run --project $languageServiceSmoke --nologo -v:q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$languageServerProject = Join-Path $root 'GotoSharp.LanguageServer/GotoSharp.LanguageServer.csproj'
dotnet build $languageServerProject --nologo -v:q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if (Get-Command node -ErrorAction SilentlyContinue) {
  node (Join-Path $PSScriptRoot 'language-service/server-protocol-smoke.cjs')
  if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
} else { Write-Host 'SKIP: language-server protocol smoke test requires Node.js' }
$documentationConversion = Join-Path $PSScriptRoot 'docs/test_conversion.py'
python -B $documentationConversion
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$documentationSmoke = Join-Path $PSScriptRoot 'docs/GotoPP.DocumentationTests.csproj'
dotnet run --project $documentationSmoke --nologo -v:q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$projectSmoke = Join-Path $PSScriptRoot 'project-cli.ps1'
& $projectSmoke
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$fail = 0
$legacyTemp = Join-Path ([System.IO.Path]::GetTempPath()) 'gotopp-legacy-tests'
if ($Legacy) { New-Item -ItemType Directory -Force -Path $legacyTemp | Out-Null }
foreach ($case in $cases) {
  $source = Join-Path $PSScriptRoot $case.source
  $results = @()
  $csharpSource = Join-Path (Split-Path $source) ('.codex-run-' + [guid]::NewGuid().ToString('N') + '.gpp')
  [System.IO.File]::WriteAllText($csharpSource, "niveaugourou 0`n" + [System.IO.File]::ReadAllText($source), [System.Text.UTF8Encoding]::new($false))
  try { $csharpOutput = ((& dotnet run --no-build --project $project -- $csharpSource | Out-String).TrimEnd("`r", "`n")).Replace("`r`n", "`n") }
  finally { Remove-Item -LiteralPath $csharpSource -ErrorAction SilentlyContinue }
  $results += [pscustomobject]@{ Engine='C#'; Output=$csharpOutput }
  if ($Legacy -and $case.compareLegacy -ne $false) {
    # Keep test sources UTF-8. The legacy process writes Latin-1 to redirected
    # stdout, so use ProcessStartInfo to decode that output explicitly.
    $legacySource = Join-Path $legacyTemp ([System.IO.Path]::GetFileName($case.source))
    $legacyText = "niveaugourou 0`n" + (Get-Content $source -Raw)
    [System.IO.File]::WriteAllText($legacySource, $legacyText, [System.Text.UTF8Encoding]::new($false))
    $startInfo = [System.Diagnostics.ProcessStartInfo]::new()
    $startInfo.FileName = (Resolve-Path $Legacy).Path
    $startInfo.ArgumentList.Add($legacySource)
    $startInfo.WorkingDirectory = Split-Path -Parent $source
    $startInfo.UseShellExecute = $false
    $startInfo.RedirectStandardOutput = $true
    $startInfo.RedirectStandardError = $true
    $startInfo.StandardOutputEncoding = [System.Text.Encoding]::Latin1
    $startInfo.StandardErrorEncoding = [System.Text.Encoding]::Latin1
    $process = [System.Diagnostics.Process]::new()
    $process.StartInfo = $startInfo
    $null = $process.Start()
    $legacyOutput = $process.StandardOutput.ReadToEnd()
    $legacyError = $process.StandardError.ReadToEnd()
    $process.WaitForExit()
    if ($legacyError) { Write-Host $legacyError.TrimEnd("`r", "`n") }
    $results += [pscustomobject]@{ Engine='legacy'; Output=$legacyOutput.TrimEnd("`r", "`n").Replace("`r`n", "`n") }
  }
  foreach ($result in $results) {
    $ok = $result.Output -ceq $case.stdout.Replace("`r`n", "`n")
    '{0}: {1} ({2})' -f $(if ($ok) {'PASS'} else {'FAIL'}), $case.name, $result.Engine
    if (!$ok) { " expected: [$($case.stdout)]`n   actual: [$($result.Output)]"; $fail++ }
  }
}
if ($fail) { exit 1 }
