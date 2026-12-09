# gotopp
A compiler for GOTO++, the best language in the universe.

See http://gotopp.org

## Run GotoSharp locally

From any working directory, call the launcher in this repository. It builds and runs the current source, forwarding all arguments:

- PowerShell: `& C:/path/to/gotopp/gotosharp.ps1 [project.yml]`
- Command Prompt: `C:\path\to\gotopp\gotosharp.cmd [project.yml]`
- POSIX shell: `sh /path/to/gotopp/gotosharp.sh [project.yml]`

With no program argument, GotoSharp searches for `majeur.yml` in the current working directory. See the [project format and options](doc/markdown/projets.md).

## GitHub Actions and website deployment

The [build and deployment workflow](.github/workflows/build-release-deploy.yml) creates per-platform standalone CLI artifacts, packages the VS Code extension, and deploys the site to Dokku on pushes to `master`. See [deployment setup](DEPLOYMENT.md) for the required GitHub SSH secret.

## Historical C++ implementation

The legacy interpreter, native modules, bundled collector, and their native tests are kept in [`legacy/`](legacy/). On Unix, build it separately with CMake:

```sh
cmake -S legacy -B build-legacy -DCMAKE_POLICY_VERSION_MINIMUM=3.5
cmake --build build-legacy
```

The bundled collector requires a 32-bit build on Windows. The Visual Studio 2019 command is `cmake -S legacy -B build-legacy-win32 -A Win32 '-DCMAKE_POLICY_VERSION_MINIMUM=3.5'`, followed by `cmake --build build-legacy-win32 --config Release --target gotopp`. Original Windows build artifacts are preserved in `legacy/build-legacy-win32/`. To compare that interpreter with GotoSharp in the regression suite, set `GOTOPP_LEGACY` to `legacy/build-legacy-win32/interpreteur/Release/gotopp.exe` before running `pwsh -File tests/run.ps1`.
