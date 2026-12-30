# KeyFlip | زبان اشتباهی

[فارسی](README.md) · [User guide](docs/GUIDE.md) · [Test record](docs/TESTS.md)

Select mistyped text in an editable field and press **Ctrl + Alt + K**. KeyFlip maps the same physical key positions between English US, Persian and Persian Standard. For example, `sghl` becomes **سلام** and **اثممخ** becomes `hello`. It performs no translation or transliteration.

![English UI with Lalezar](docs/english.png)

## Quick start

[Download the portable Windows x64 build](https://github.com/imantaheri97/KeyFlip/releases/latest/download/KeyFlip-Portable-win-x64.zip) or [browse releases](https://github.com/imantaheri97/KeyFlip/releases/latest). Extract, launch KeyFlip.exe, select the mistyped text and press Ctrl + Alt + K.

Starting with v1.0.1, backslash and backtick both produce پ in either layout. Turn off **Map backslash and backtick to پ** to follow the exact Windows tables. Reverse mapping still uses the canonical key for the selected layout.

## Run

Target platforms are Windows 10 and 11 x64. Windows 11 was exercised locally. Extract the portable archive and keep all files beside KeyFlip.exe. The standalone build is also self-contained and may unpack native runtime components under the user's temporary directory. No elevated access, installed font, separate runtime or network connection is required to run the program. Binaries are unsigned.

| Default shortcut | Action |
| --- | --- |
| Ctrl + Alt + K | Detect direction and convert |
| Ctrl + Alt + F | US to the configured Persian layout |
| Ctrl + Alt + E | Persian layout to US |
| Ctrl + Alt + Z | Undo the last replacement in the same field |
| Ctrl + Alt + O | Open the main window |

The initial interface is Persian. Click the gear, enable the English switch at the top and save. Persian Standard is the default layout. Switch it off for legacy Persian. Choose a direction in the editor or use the global shortcuts. The app can remain in the system tray and launch at sign-in by preference.

## Implementation and scope

C# and WPF on .NET 10. The app registers global shortcuts and queries Windows UI Automation only on demand for external conversions. No global keyboard hook, network client, telemetry or persistent text history is used. It retains one undo pair per workflow in process memory. Clipboard replacement uses Unicode text, an in-memory copy of restorable formats, a clipboard ownership check and sequence-number checks. A background clipboard manager, an inaccessible field or a changed selection can interrupt the operation. Read the guide before using rich documents.

## Rebuild

Use a Windows x64 host with .NET 10 SDK and PowerShell 7. The first restore needs the Microsoft runtime packs. Build dependencies and automatic testing are separate from offline app operation.

```powershell
dotnet run --project tests -c Release
./scripts/Release.ps1
```

The script generates both application distributions, the source ZIP, a combined ZIP and checksums under `artifacts`. The workflow runs on pushes, pull requests and manual dispatch. Download the resulting artifacts for a GitHub Release. Commit only the source tree.

Optional developer tasks from the project root follow. The icon generator requires Python with Pillow. The keyboard fixture generator reads the Windows x64 layout DLLs. Both generated assets are checked in.

```powershell
python scripts/icon.py
python scripts/fixtures.py
dotnet publish src -c Release -r win-x64 --self-contained true -p:Capture=true -o artifacts/Render
./artifacts/Render/KeyFlip.exe docs
```

The last build only renders documentation screenshots using the actual WPF view and synthetic examples. Publish again without Capture for interactive use.

KeyFlip code and icon use the [MIT license](LICENSE). [Lalezar](https://github.com/google/fonts/tree/main/ofl/lalezar) uses the [SIL Open Font License 1.1](src/Assets/OFL.txt). Runtime notices accompany binaries.
