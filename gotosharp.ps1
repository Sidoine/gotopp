param([Parameter(ValueFromRemainingArguments=$true)][string[]]$ProgramArguments)

$project = Join-Path $PSScriptRoot 'GotoSharp/GotoSharp.csproj'
& dotnet run --project $project --verbosity quiet --no-launch-profile -- @ProgramArguments
exit $LASTEXITCODE
