# WinThumbsPreloader

A Windows tool that creates Explorer thumbnails ahead of time, so that large folders of images and videos are ready when you open them.

![Demo of the original WinThumbsPreloader](demo.gif)

The demo shows the [original WinThumbsPreloader](https://github.com/bruhov/WinThumbsPreloader), not the features below.

## What is new

- **Folder selection window:** start the program without arguments, then add folders with **Add folder...** or drag them from Explorer.
- **Saved jobs:** store folders and options under a name, and run several jobs one after another.
- **Adaptive multithreading:** the number of workers (1 to 64, starting at 8) adjusts to the measured images per second.
- **Benchmark:** `-b` compares the previous and the new threading model on your own files.

The speed of the new threading model has not been measured on Windows yet.

## Using the window

1. Add one or more folders.
2. Choose **Include subfolders**, **Use multiple threads**, and **Regenerate thumbnails that already exist**.
3. Select **Start**.

### Saved jobs

- **Save job** stores the current folders and options under the job name. Saving under an existing name replaces that job.
- **Load** puts a saved job back into the window. **Delete** removes it.
- **Run checked** runs the checked jobs from top to bottom. Canceling a job also stops the jobs after it.
- Select a column header to sort the jobs, or use **Move up** and **Move down**. The order is saved.

Jobs are stored in `%APPDATA%\WinThumbsPreloader\jobs.xml`.

## Command line

```bat
WinThumbsPreloader.exe [-r] [-m] [-s] [-b] <folder or file>
```

| Option | Effect |
| --- | --- |
| `-r` | Include subfolders |
| `-m` | Use multiple threads |
| `-s` | Silent: no progress window |
| `-b` | Run the benchmark (folder only) |

A single file path creates the thumbnail for that file. Example:

```bat
WinThumbsPreloader.exe -m -r "C:\Users\YourName\Pictures"
```

The benchmark times 1, 4, 8, 16, and 32 workers with each threading model. It shows the report (unless `-s` is set) and saves it to `%TEMP%\WinThumbsPreloader-benchmark.txt`. Use a folder with at least 5,000 images for a reliable result.

## File types

The default extensions are avif, bmp, gif, heic, jpg, jpeg, mkv, mov, mp4, png, svg, tif, tiff, and webp. Windows must be able to create a thumbnail for the type; some need an extra codec or extension.

To change the list, edit `ThumbnailExtensions.txt`. The window reads it from the program folder. Command-line runs read it from the current folder.

## Build

Requires Windows, MSBuild (included with Visual Studio), and .NET Framework 4.8. The signing key is not in the repository, so turn signing off:

```bat
msbuild WinThumbsPreloader\WinThumbsPreloader.sln /p:Configuration=Release /p:SignManifests=false /p:GenerateManifests=false /p:RegisterForComInterop=false
```

The program is written to `WinThumbsPreloader\WinThumbsPreloader\bin\Release\`.

The [Inno Setup](https://jrsoftware.org/isinfo.php) script in `InnoSetup\` builds an installer that adds an Explorer context menu. It expects `LICENSE.txt` in the `Release` folder, which the build does not copy there.

## Credits and license

Based on work by Dmitry Bruhov, inthebrilliantblue, arturdd, and Mfarooq360. See [LICENSE](LICENSE).
