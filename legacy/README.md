# Legacy C++

This directory contains the historical C++ interpreter/compiler, native modules, bundled Boehm GC, native tests, resources, and their original CMake project.

From the repository root, configure and build it on Unix with:

```sh
cmake -S legacy -B build-legacy -DCMAKE_POLICY_VERSION_MINIMUM=3.5
cmake --build build-legacy
```

The bundled collector requires a 32-bit build on Windows. With Visual Studio 2019, use `cmake -S legacy -B build-legacy-win32 -A Win32 '-DCMAKE_POLICY_VERSION_MINIMUM=3.5'`, then `cmake --build build-legacy-win32 --config Release --target gotopp`. The original Windows build directory is preserved in `build-legacy-win32/`; its interpreter executable can still be used by the regression harness by setting `GOTOPP_LEGACY` (from the repository root) to `legacy/build-legacy-win32/interpreteur/Release/gotopp.exe`.

The original project notes are in [`LISEZMOI.md`](LISEZMOI.md) and [`LISEZMOI.html`](LISEZMOI.html).
