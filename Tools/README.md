# Release tools

Version source: `Tools/product.json`. A bump keeps `AssetStore/Listing.md` and the package `CHANGELOG.md` in sync.

## Link source into a Unity project

```powershell
.\Tools\Link-Tween.ps1 -Project 'C:\Path\To\UnityProject'
```

Run the linker with the consumer Unity Editor closed. It creates junctions for `Runtime`, `Foundation` and `UGUI`,
preserves existing Unity metadata, and ignores the linked source folders in the consumer project. The source remains in
this checkout; no package code is copied.

```powershell
.\Tools\Release.ps1 -Show
.\Tools\Release.ps1 -Check                  # validate only
.\Tools\Release.ps1 -Bump patch             # or minor / major / -Version 1.2.0
.\Tools\Release.ps1 -Bump minor -NoBuild
.\Tools\Release.ps1 -Test                   # Edit Mode tests, then rebuild the current version
```

1. Bump. The script adds a `## <version>` stub to `CHANGELOG.md`; replace the `TODO` line (validation fails until you do).
2. Validation checks version consistency, `.meta` files and GUIDs, forbidden files, path length, assembly references,
   required files and media sizes (icon 160x160, card 420x280, cover 1950x1300, 3+ screenshots at 1200px or wider).
3. The package is exported to `Build/RD.Tween-<version>.unitypackage`.
4. In Unity: `Tools > Asset Store > Uploader` (Pre-exported .unitypackage), then submit in the Publisher Portal.
5. Commit and tag `v<version>`. Tools never commit, tag or upload.

The same steps are in the editor under `Tools/RD/Release`. From the editor the export runs in-process, so the
project can stay open. The command-line build starts Unity in batch mode and needs the project closed.
