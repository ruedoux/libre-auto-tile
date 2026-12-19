# LibreAutoTile

Implementation of an autotile algorithm for tilemaps with JSON configuration, supporting various tile ID terrain transitions. Meant for runtime TileMap editing and procedural maps with transient terrains.

![GUI Demo](resources/gui.gif)

## Features

- Isometric tile support
- Tile probability for same bitmask
- Connection groups and wildcard tile Ids
- Fully async compatible
- Dedicated GUI for configuration
- Game engine agnostic core library
- [High performance](LibreAutoTile.Benchmarks/README.md), ~130x faster than Godot terrains with [AOT](LibreAutoTile.GodotExample/Scenes/Comparasion)

## Usage

For documentation, see the `README.md` files in the subdirectories:

- [Core library](LibreAutoTile/README.md)
- [Godot bindings](LibreAutoTile.GodotBindings/README.md)
- [Tests](LibreAutoTile.Tests/README.md)
- [Benchmarks](LibreAutoTile.Benchmarks/README.md)
- [GUI](LibreAutoTile.GUI/README.md)
- [Godot example project](LibreAutoTile.GodotExample/README.md)

A dedicated [GUI](LibreAutoTile.GUI) is available. Compiled binaries are in [Releases](https://github.com/ruedoux/libre-auto-tile/releases).

Sample JSON configurations are in [`resources/configurations/`](resources/configurations).

## Installation

Link the `.csproj` from this repository (for the latest version).

> Library targets:

```xml
<TargetFramework>net10.0</TargetFramework>
<LangVersion>12.0</LangVersion>
```

## Compilation

Use the `build.sh` script (on Windows use WSL or compile each project manually):

- `./build.sh --build-libs` — build the core and Godot bindings libraries
- `./build.sh --build-gui` — export the GUI for Linux and Windows
- `./build.sh --build-all` — build libraries and GUI
- `./build.sh --run-tests` — run the core and Godot bindings tests
- `./build.sh --run-benchmark` — run the benchmarks

## Game Engine Integration

Currently, only Godot engine bindings are supported. Contributions for other game engine bindings are welcome.

Example usage in a live project [here](LibreAutoTile.GodotExample/Scenes/Examples).

Library bindings draw terrains [~55x (JIT) and ~130x (AOT)](LibreAutoTile.GodotExample/Scenes/Comparasion) faster than the Godot terrain implementation (relative, might vary).

| 512x512 map, exported release build | Time |
|---|---|
| Godot terrain (`SetCellsTerrainConnect`) | ~18-22 s |
| LibreAutoTile, JIT | ~380-400 ms |
| LibreAutoTile, AOT | ~140 ms |

With JIT the first large draws run before .NET optimizes the code, so they are slower. For AOT set `PublishAot` and keep Godots assemblies from being trimmed in your games `.csproj`, as in the [example project](LibreAutoTile.GodotExample/LibreAutoTile.GodotExample.csproj):

```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
</PropertyGroup>
<ItemGroup>
  <TrimmerRootAssembly Include="GodotSharp" />
  <TrimmerRootAssembly Include="LibreAutoTile.GodotBindings" />
  <TrimmerRootAssembly Include="$(TargetName)" />
</ItemGroup>
```

## Contributions

Anyone is free to contribute. Before creating a large component, please open an issue to ensure it aligns with the project's direction.

## Additional Mentions

- Check out [better-terrain](https://github.com/Portponky/better-terrain) which partially inspired this project.
