## Breaking Changes

- **Namespaces and projects renamed**: the prefix is gone (`Qwaitumin.LibreAutoTile.*` → `LibreAutoTile.*`), and the `.csproj`/`.sln` files are renamed to match
- **NuGet distribution dropped**: link the `.csproj` from the repository instead. The `build.sh --publish` option has been removed
- **Targets .NET 10** and GodotSharp 4.7.2
- **Godot bindings `AutoTileMap` API reworked**:
  - Constructors are now `AutoTileMap(layerCount, configuration)` and `AutoTileMap(layerCount, tileSet, configuration)`. The `TileShapeEnum` parameter is removed because the shape now comes from the configuration
  - `UpdateTiles` is removed
  - It must be constructed on the main thread and throws `InvalidOperationException` otherwise
- **`AutoTileDrawer.UpdateTiles` removed** from the core library
- **`TileAtlas.Position` keeps the `z` component** of the atlas coordinate. Call `.ToVector2()` on it where a 2D atlas position is expected
- **Image paths are resolved against the new `ImageRootPath`** configuration key. The sample configurations were updated to use it

## New Features

- **Saving and loading state**: the new `AutoTilerState` stores the placed tile Ids as JSON (`SaveState`/`LoadState`, `SaveToFile`/`LoadFromFile`). Masks and atlases are recomputed when the state is loaded
- **`ImageRootPath`**: a configuration level root directory for image files, with a matching "project root" setting in the GUI
- **Godot TileSet integration**:
  - `AutoTileMap.GenerateTileSet` builds a Godot `TileSet` from a configuration
  - `AutoTileMap.UpdateTileSet` updates an existing `TileSet` incrementally and keeps settings made in Godot, such as collisions and animations
  - The new `TileSetExample` scene shows how to use them
- **Thread safe bindings**: `DrawTiles` draws synchronously when called on the main thread and defers otherwise. `QueueFree` is safe to call from any thread
- **GUI refactor**: the editor is restructured into MVC

## Performance

- Chunked tile storage (`Chunks/`) with array pooling and dirty-position tracking for incremental updates
- Faster tile mask cache, searcher and atlas resolver
- Draws terrain about 55x faster than Godot native terrains with JIT and about 130x faster with AOT (512x512 map: ~18-22 s in Godot vs ~140 ms with AOT)
- New benchmarks: drawer, incremental placement, state, and chunks

## Fixes

- Fixed sourceId lookup in the Godot bindings when `ImageRootPath` is set
- `AutoTiler.PlaceTiles` now returns a copy of the affected positions instead of a reused buffer
