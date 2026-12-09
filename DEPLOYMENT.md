# Builds and Dokku deployment

The `Build, package and deploy` workflow runs on pull requests and pushes to `master`.

## Artifacts

- `gotosharp-win-x64`, `gotosharp-linux-x64`, `gotosharp-linux-arm64`, `gotosharp-osx-x64`, and `gotosharp-osx-arm64` each contain one self-contained executable for that operating system and CPU architecture. A single executable is portable within its target RID; one binary cannot run on every operating system.
- `gotopp-vscode-extension` contains the installable `.vsix`, including the compiled extension and language server. The language server is framework-dependent and needs the .NET 10 runtime on the workstation.

Artifacts are available from the workflow run for 30 days.

## Production site

On a push to `master`, Actions deploys the current commit to the existing Dokku app `gotopp` on `sidoine.net`. The app already owns the `gotopp.org` and `www.gotopp.org` domains. Since the app currently uses Herokuish, the workflow explicitly selects Dokku's Dockerfile builder before deploying. Nginx serves the published Blazor WebAssembly files on the app's existing container port `5000` and routes documentation paths back to `index.html`.

Add the private key for a dedicated deployment key as the GitHub repository Actions secret `DOKKU_SSH_PRIVATE_KEY`. Its matching public key must be authorized for the Dokku SSH user on the server. Do not commit the private key. The deployment job updates the Dokku app's `master` branch from the repository's `master` commit.

The job uses a forced update of the Dokku-only deployment branch so the current GitHub branch can replace the app's older deployment history. This does not force-push to GitHub.
