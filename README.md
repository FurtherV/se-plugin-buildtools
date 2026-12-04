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

## Commands

- `/bt` shows usage.
- `/bt circle <radius> [height] [thickness|filled] [large|small]` opens the creative paste preview. Dimensions are in blocks. Defaults are one layer, filled, and large grid.
- `/bt circle 12 5 filled` makes a five-layer disk. `/bt circle 12 5 2` makes a five-layer ring two blocks thick.
- `/bt convert light|heavy` converts paired vanilla armor on the grid under the crosshair within 200 m. Save first if you need to undo.


## Drydock shapes

Each command opens the vanilla paste preview. Dimensions are full sizes in blocks. Append a positive wall thickness for a closed shell, or use `filled` for a solid shape. The default is filled large grid. Append `small` after the wall thickness or `filled` to use small grid.

| Command | Required dimensions |
| --- | --- |
| `/bt sphere` | `<x> <y> <z>` or `<diameter>` |
| `/bt box` | `<x> <y> <z>` |
| `/bt cyl` or `/bt cylinder` | `<x> <y> <z>`, with the cylinder along Z |
| `/bt ellipsoid` | `<x> <y> <z>` |
| `/bt torus` | `<x> <y> <z> <tube>`, with X/Z outer diameters, Y height, and horizontal tube width |
| `/bt pyramid` | `<x> <y> <z>`, with the base at −Y |

For example, `/bt sphere 21 1 small` creates a one-block shell on small grid. A filled torus has a solid tube around the central hole. A wall thickness hollows the tube.

These shapes use full light armor cubes. Each axis is limited to 160 blocks, with a maximum of 50,000 placed blocks per shape.

## License and credits

BuildTools is licensed under [MIT License](LICENSE).

- Drydock's blueprint composer was the reference for the voxel shapes and their dimensions and wall behavior. Drydock is licensed under GPL-3.0-or-later.
- Armor replacement and pair data are adapted from Viktor Ferenczi's se-sections. See the [original MIT notice](LICENSE).
