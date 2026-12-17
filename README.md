# ![frame generation but better](art/logo.png)

**Choose a frame generation multiplier from ×2 to ×6 for Vodka RDNA.**

A Windows x64 setup by **tpheremk**. Pick a multiplier, check the last session and restore the previous profile from one window. The interface is available in English and French.

[Download for Windows](https://github.com/tpheremk/frame-generation-but-better/releases/latest) · [Guide en français](README.fr.md)

![Setup with the five multipliers and the ×4 profile selected](art/setup-en.png)

## Install and use

This experimental profile is for **offline single-player only**. It can cause visual artifacts or crashes. A multiplier is a request to the frame generator. Actual performance depends on your hardware and the game.

1. Configure **Vodka RDNA** once. Install AMD FidelityFX from the launcher's Runtimes section, then close the game and launcher.
2. Run `frame-generation-but-better-1.2.0-windows-x64.exe` from [GitHub Releases](https://github.com/tpheremk/frame-generation-but-better/releases/latest). If needed, use **Browse** to select the launcher's `launcher-config.json`.
3. Pick **×2, ×3, ×4, ×5 or ×6**. Setup reads a fixed XeFG multiplier when available and defaults to ×4 otherwise. Select **Install** or **Apply** and confirm the folder and multiplier.
4. Launch the game yourself. After a session, choose the same multiplier and click **Verify**. The check compares the files and the latest launcher log. A matching configuration alone cannot confirm that frame generation ran.
5. To undo the latest change, close the game and launcher and click **Restore**. Each restore goes back one saved step. If you see ghosting at high speed, restore and try again with the high-speed switch off.

## What changes

The game uses FSR Ultra Quality and a fixed FSR ×2 input. OptiScaler passes it to XeFG. The selected output requests one to five interpolated frames per rendered frame, with dynamic generation disabled. The setup disables the launcher's own MFG module if enabled. The high-speed switch sets `LARP_FG_PAUSE_SPEED` to zero when enabled and leaves the existing value alone when disabled.

The setup verifies the two archives and extracted files with SHA-256. It reuses matching local modules when switching profiles. Backups are kept under `%LOCALAPPDATA%\VodkaRDNA-X4\Sauvegardes` for compatibility with earlier versions. Keep this folder if you want to restore previous settings.

For offline setup, put both unmodified archives next to the executable. If Windows cannot extract the 7z archive, install [7-Zip x64](https://www.7-zip.org/).

- [OptiScaler 10 pre1 · ce7aba6e](https://github.com/optiscaler/OptiScaler-nightly/releases/tag/nightly-20261217) · `OptiScaler_v10.0.0-pre1_20261217_ce7aba6e.7z`
- [MFG Unlocker 1.7.3](https://github.com/dashdogy/MFG-Unlocker/releases/tag/v1.7.3) · `MFGUnlocker-v1.7.3.zip`

## Build from source

On Windows x64 with .NET Framework 4.8 and Windows PowerShell, run these commands from the repository root.

```powershell
.\compiler.cmd
.\tests\run.cmd
```

The build produces `frame generation but better.exe`. The tests use temporary settings and simulated logs. For a full install and restore test, close Vodka and run `.\tests\run.cmd "C:\path\to\archives"` with the two archives above. This uses a temporary game folder and never starts the game.

## Third-party components

[OptiScaler](https://github.com/optiscaler/OptiScaler) and [MFG Unlocker](https://github.com/dashdogy/MFG-Unlocker) are separate projects downloaded during setup. Their respective terms apply. Gaegu Bold and the adapted Encre FR font are distributed under the [SIL Open Font License](art/OFL.txt). The optional [font script](art/build_font.py) adds French accents and adjusts apostrophe spacing.

The source is public. No license has been selected for the setup code yet.
