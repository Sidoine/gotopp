$root = Split-Path -Parent $PSScriptRoot
$app = Join-Path $root 'GotoSharp/bin/Debug/net10.0/GotoSharp.dll'

function Invoke-GotoSharp([string]$workingDirectory, [string[]]$arguments) {
  $start = [System.Diagnostics.ProcessStartInfo]::new()
  $start.FileName = 'dotnet'
  $start.ArgumentList.Add($app)
  foreach ($argument in $arguments) { $start.ArgumentList.Add($argument) }
  $start.WorkingDirectory = $workingDirectory
  $start.UseShellExecute = $false
  $start.RedirectStandardOutput = $true
  $start.RedirectStandardError = $true
  $process = [System.Diagnostics.Process]::new()
  $process.StartInfo = $start
  $null = $process.Start()
  $stdout = $process.StandardOutput.ReadToEnd()
  $stderr = $process.StandardError.ReadToEnd()
  $process.WaitForExit()
  [pscustomobject]@{ ExitCode = $process.ExitCode; Output = $stdout.TrimEnd("`r", "`n"); Error = $stderr.TrimEnd("`r", "`n") }
}

$defaultDirectory = Join-Path $PSScriptRoot 'projects/default-discovery'
$default = Invoke-GotoSharp $defaultDirectory @()
if ($default.ExitCode -ne 0 -or $default.Output -cne 'default project') {
  throw "Default project discovery failed: exit=$($default.ExitCode), stdout=[$($default.Output)], stderr=[$($default.Error)]"
}
Write-Host 'PASS: CLI discovers majeur.yml without arguments'

$launcher = Join-Path $root 'gotosharp.ps1'
Push-Location $defaultDirectory
try {
  $launchedOutput = (& $launcher | Out-String).TrimEnd("`r", "`n")
  $launchedExitCode = $LASTEXITCODE
}
finally { Pop-Location }
if ($launchedExitCode -ne 0 -or $launchedOutput -cne 'default project') {
  throw "Repository launcher failed from a nested working directory: exit=$launchedExitCode, stdout=[$launchedOutput]"
}
Write-Host 'PASS: repository launcher runs from a nested working directory'

$projectPath = Join-Path $PSScriptRoot 'projects/explicit-file/project.yml'
$explicit = Invoke-GotoSharp $root @($projectPath, 'runtime argument')
if ($explicit.ExitCode -ne 0 -or $explicit.Output -cne 'runtime argument') {
  throw "Explicit YAML project failed: exit=$($explicit.ExitCode), stdout=[$($explicit.Output)], stderr=[$($explicit.Error)]"
}
Write-Host 'PASS: CLI loads an explicit YAML project and forwards program arguments'
