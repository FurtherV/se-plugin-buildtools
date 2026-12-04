# BuildTools

Offline Creative building tools for Space Engineers 1 and Pulsar.

## Build and enable

Run `dotnet build BuildTools.sln -c Release` with the .NET 10 SDK. If Steam detection needs an override or you want local deployment, create an ignored `Directory.Build.props.user` beside the solution.

```xml
<Project>
  <PropertyGroup>
    <Bin64>E:\SteamLibrary\steamapps\common\SpaceEngineers\Bin64</Bin64>
    <Pulsar>C:\path\to\Pulsar</Pulsar>
  </PropertyGroup>
</Project>
```

Use your local paths. With Pulsar configured, build again and enable BuildTools in the Pulsar plugin list.

## Command overview

| Command | What it does |
| --- | --- |
| `/bt` or `/bt help` | Shows usage in local chat. |
| `/bt circle <radius> [height] [thickness\|filled] [large\|small]` | Makes a light armor disk or open ring with sloped edges. Default height is one layer. |
| `/bt sphere <diameter>` or `/bt sphere <x> <y> <z>` | Makes a sphere or a rounded shape with independently sized axes. |
| `/bt box <x> <y> <z>` | Makes a rectangular box. |
| `/bt cyl <x> <y> <z>` | Makes an elliptical cylinder along Z. `cylinder` is an alias. |
| `/bt ellipsoid <x> <y> <z>` | Makes an ellipsoid. |
| `/bt torus <x> <y> <z> <tube>` | Makes a torus with X/Z outer diameters, Y height, and the specified horizontal tube width. |
| `/bt pyramid <x> <y> <z>` | Makes a pyramid with its rectangular base at −Y. |
| `/bt convert <light\|heavy>` | Converts paired vanilla armor on the targeted grid within 200 m in place, preserving colors and skins. |

Shape commands open the vanilla creative paste preview and default to filled large grids. Dimensions are in blocks. The circle takes a radius. The other shapes take full sizes, use full light armor cubes, and accept `[wall|filled] [large|small]` after their dimensions. A positive wall thickness creates a closed shell, or hollows the tube of a torus. These shapes are limited to 160 blocks per axis. All shapes are limited to 50,000 blocks.

For example, `/bt circle 12 5 2` previews a five-layer ring with a two-block wall. `/bt sphere 21 1 small` previews a one-block shell on small grid.

## License

BuildTools is licensed under the [MIT License](LICENSE).

## Credits

- Armor replacement and pair data are adapted from Viktor Ferenczi's se-sections. See the [original MIT notice](LICENSE).
- The blueprint composer in [Drydock](https://github.com/MalzSmith/Drydock) was the reference for the voxel geometry, dimensions, and wall behavior. Drydock is licensed under GPL-3.0-or-later.
