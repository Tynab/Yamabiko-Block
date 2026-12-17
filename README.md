# YAMABIKO BLOCK TOOL
Tool to help 西山 team of エマール group calculate ブロック of ヤマビコ from 文化シャッター partner.

## MASK
<p align='center'>
<img src='pic/0.png'></img>
</p>

## HOW IT WORKS
For each opening the tool asks for the number of sub-areas, the width and height of each sub-area, then the total width and height.

- **Perimeter (m):** `P = ⌈(W + H) × 2 / 1000⌉` for the total and for each sub-area.
- **Area (m²):** `S = ⌈w × h / 1 000 000⌉` for each sub-area.
- **Boxes:** `⌈(P + ΣS) / 50⌉`.

All maths uses `Decimal`, so inputs such as `8.3` grids never pick up rounding noise.

## INPUT RULES
- A value **below 30** is read as a number of 910 mm grids (`2` → 1820 mm, `0.5` → 455 mm). A value of **30 or more** is read as millimetres.
- `1,500` is one thousand five hundred. A comma that is not a thousands separator (`1,5`) is refused, not guessed.
- Full-width digits and punctuation (`１５００`, `２．５`) are accepted.
- The sub-area count must be a whole number from 1 to 100.
- Typing `0` goes back one step: on a height it returns to the width, on the next width it returns to the previous height.
- If the sub-areas add up to more than the total, the tool warns you but still shows the result.

## UPDATES
On start the tool reads the latest version and installer link from `Tynab/Tynab` (`ver/Yamabiko Block`, `app/Yamabiko Block`). It only accepts an installer that:

1. is an `.msi` under `https://github.com/Tynab/Yamabiko-Block/releases/download/<tag>/`, and
2. whose tag matches the announced version.

The SHA-256 of the installer comes from `sha/Yamabiko Block` in `Tynab/Tynab` if that file exists, otherwise from the `digest` that GitHub records for the release asset. The installer runs only if the downloaded file matches. When no hash can be found, the tool offers to open the release page instead of installing. A slow or broken network never blocks the calculator; the update window can always be closed (Esc or Alt+F4).

## RELEASING
1. Bump the version in `My Project/AssemblyInfo.vb`, `ApplicationVersion` in the `.vbproj`, `app_ver` in `Resources.resx`, and `ProductVersion` (with a new `ProductCode`) in the setup project.
2. Build the setup project and tag **the commit that contains the version bump** as `v<version>`.
3. Upload `Yamabiko.Block.Setup.msi` to that release. GitHub then records its SHA-256 digest.
4. Update `ver/Yamabiko Block` and `app/Yamabiko Block` (and optionally `sha/Yamabiko Block`) in `Tynab/Tynab`.

## BUILDING
- App: Visual Studio 2022 or `msbuild "Yamabiko Block/Yamabiko Block.vbproj" /p:Configuration=Release` (.NET Framework 4.8.1).
- Tests: `dotnet test "Yamabiko Block.Tests/Yamabiko Block.Tests.vbproj"`. The tests also run on .NET 8, so they work on Linux and macOS.
- `.gitattributes` marks images for Git LFS, but the images in this repo are still stored as normal files.
