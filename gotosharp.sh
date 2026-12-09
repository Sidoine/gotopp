#!/usr/bin/env sh
script_dir=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
exec dotnet run --project "$script_dir/GotoSharp/GotoSharp.csproj" --verbosity quiet --no-launch-profile -- "$@"
