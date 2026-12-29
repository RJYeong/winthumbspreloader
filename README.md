# WinThumbsPreloader V2
### Multi-Threaded Thumbnail Preloader for Windows Explorer

Preload Windows Explorer thumbnails faster and more conveniently with WinThumbsPreloader V2.  
This project is designed to help generate thumbnails ahead of time so large folders can feel smoother to browse.

![WinThumbsPreloader Demo](https://raw.githubusercontent.com/Mfarooq360/WinThumbsPreloader/master/demo.gif)

> **Note:** The demo above is from the [original](https://github.com/bruhov/WinThumbsPreloader) single-threaded WinThumbsPreloader project.

---

## Overview

#### WinThumbsPreloader V2 is a Windows utility for pre-generating Explorer thumbnails, with support for:

- Multi-threaded thumbnail generation
- Recursive directory scanning
- Silent command-line usage

#### WinThumbsPreloader V2 also includes a GUI with support for:

- Adjustable thumbnail sizes
- Cache backup and restore
- File extension filtering
- Preloader task scheduling

WinThumbsPreloader V2 is especially useful for improving Explorer performance when browsing folders containing large numbers of images, videos, or other thumbnail-supported files.

---

## Downloads [![Downloads](https://img.shields.io/github/downloads/Mfarooq360/WinThumbsPreloader-V2/total.svg)](https://github.com/Mfarooq360/WinThumbsPreloader-V2/releases)

### WinThumbsPreloader V2
- **Project Page:** [WinThumbsPreloader-V2](https://github.com/Mfarooq360/WinThumbsPreloader-V2)

#### .NET 10
- **Portable:** [WinThumbsPreloader-2.0.0-net10.zip](https://github.com/Mfarooq360/WinThumbsPreloader-V2/releases/download/v2.0.0-beta7/WinThumbsPreloader-2.0.0-net10.zip)
- **Installer:** [WinThumbsPreloader-2.0.0-net10-setup.exe](https://github.com/Mfarooq360/WinThumbsPreloader-V2/releases/download/v2.0.0-beta7/WinThumbsPreloader-2.0.0-net10-setup.exe)

#### .NET 9
- **Portable:** [WinThumbsPreloader-2.0.0-net9.zip](https://github.com/Mfarooq360/WinThumbsPreloader-V2/releases/download/v2.0.0-beta7/WinThumbsPreloader-2.0.0-net9.zip)
- **Installer:** [WinThumbsPreloader-2.0.0-net9-setup.exe](https://github.com/Mfarooq360/WinThumbsPreloader-V2/releases/download/v2.0.0-beta7/WinThumbsPreloader-2.0.0-net9-setup.exe)

### WinThumbsPreloader V1 (Legacy Multi-threaded Fork)
- **Project Page:** [WinThumbsPreloader](https://github.com/Mfarooq360/WinThumbsPreloader)
- **Portable:** [WinThumbsPreloader.exe](https://github.com/Mfarooq360/WinThumbsPreloader/releases/download/v1.2.1/WinThumbsPreloader.exe)
- **Installer:** [WinThumbsPreloader-1.2.1-setup.exe](https://github.com/Mfarooq360/WinThumbsPreloader/releases/download/v1.2.1/WinThumbsPreloader-1.2.1-setup.exe)

---

## Optional Explorer Extensions

For better thumbnail and preview support with certain file types:

- **Fast SVG Explorer Extension**  
  Recommended over PowerToys' SVG implementation for significantly better performance.  
  [Download SVG Explorer Extension](https://github.com/tibold/svg-explorer-extension/releases)

- **HEIF / HEIC Support for Windows**  
  [Download HEIF Image Extensions](https://www.microsoft.com/en-us/p/heif-image-extensions/9pmmsr1cgpwg)

---

## Folder Selection Window

Start `WinThumbsPreloader.exe` without arguments, or from the Start menu, to choose folders in a window:

1. Add folders with **Add folder...**, or drag them from Explorer into the list.
2. Set **Include subfolders**, **Use multiple threads**, and **Regenerate thumbnails that already exist**.
3. Select **Start**. All folders are processed in one run, and the window returns with the result.

### Saved Jobs

A job stores a name, folders, and options:

- **Save job** saves the current folders and options under the job name. **Load** opens a saved job for changes.
- **Run checked** runs the checked jobs one after another, from top to bottom. Canceling a job also stops the jobs after it.
- Select a column header to sort the jobs, or use **Move up** and **Move down**. The order is saved.

Jobs are stored in `%APPDATA%\WinThumbsPreloader\jobs.xml`.

---

## Command-Line Usage

### CLI Options

- `-s` - Silent mode
- `-r` - Recursive directory search
- `-m` - Multi-threaded generation. The number of workers (1 to 64) adapts to the measured images per second
- `-b` - Benchmark. Times 1, 4, 8, 16, and 32 workers with the previous threading model (`Parallel.ForEach`) and the new one (STA threads), then shows the result and saves it to `%TEMP%\WinThumbsPreloader-benchmark.txt`. Use a folder with at least 5,000 images

### Example

```bash
WinThumbsPreloader.exe -m -r "C:\Users\YourName\Pictures"
