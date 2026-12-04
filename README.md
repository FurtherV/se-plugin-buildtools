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

Armor replacement and pair data are adapted from se-sections. See LICENSE.

