# Orientation UI Elements

> **DEPRECATED.** This package is replaced by **view variants** in `com.fixer33.ui-core` 2.0.0. A `ViewEntry` lists
> several prefabs (`ViewVariant`), each for some platforms and a screen layout (`LayoutCondition`: portrait or
> landscape, or a range of the short side / long side ratio). The view service picks the variant for the current
> screen and rebuilds a shown view in place when the layout changes (rotation, window resize), keeping its data and
> UI state. Each orientation is its own prefab, so there are no snapshots of component properties to keep in sync.
> This package keeps working, its types are marked `[Obsolete]`, and it won't get new features.
>
> To migrate: split the prefab into a portrait and a landscape prefab (or keep the shared parts in nested prefabs),
> add both as variants of the view's `ViewEntry` (`Portrait` and `Landscape` conditions), then remove the
> Orientation components. See ui-core's `Documentation/Usage Guide.md` and `Documentation/Migration 1.x to 2.0.md`.

![Unity](https://img.shields.io/badge/Unity-UPM%20Package-blue)
![GitHub](https://img.shields.io/github/license/Fixer33/Orientation-UI-Elements)

Simplifies creating UI screens that are applicable for album and portrait screen orientation at the same time

P.S. Package is in development - you probably going to encounter some bugs

## Installation

### Using UPM (Unity Package Manager)

1. Open Unity and go to **Window > Package Manager**.
2. Click the **+** button and select **Add package from git URL**.
3. Enter the repository URL:
   ```
   https://github.com/Fixer33/Orientation-UI-Elements.git
   ```
4. Click **Add** and wait for Unity to install the package.

## License
This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.


## Documentation

- [Package Description](Documentation/Package%20Description.md)
- [Open Questions](Documentation/Open%20Questions.md)
