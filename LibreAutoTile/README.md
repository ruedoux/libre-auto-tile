# LibreAutoTile Core Library

Implementation of an autotile algorithm for tilemaps with JSON configuration, supporting various tile ID terrain transitions.

## Features

- Fully async compatible
- Game engine agnostic core library
- Isometric tile support (`TileShape.Square` / `TileShape.Isometric`)
- Tile probability for probabilistic tile selection
- Connection groups and wildcard tile IDs
- [High performance](https://github.com/ruedoux/libre-auto-tile/blob/main/LibreAutoTile.Benchmarks/README.md)

## Installation

Link the `.csproj` from this repository (recommended for the most recent version).

## Example usage

> Note: `MyTileMap` is your engine's tilemap implementation. The library only provides the autotiling logic.

Implement a binding for your engine:

```cs
public class MyTileMapDrawerImplementation(MyTileMap myTileMap) : ITileMapDrawer
{
  public void Clear() => myTileMap.Clear();

  public void DrawTiles(
    int tileLayer, IEnumerable<(Vector2 Position, TileData TileData)> positionsToTileData)
  {
    foreach (var (position, tileData) in positionsToTileData)
    {
      // Draw tile on the screen at 'position', on layer 'tileLayer',
      // from image file 'ImageFileName' at 'atlasPosition'
      // (Vector2 to get position on the image, the Z holds the layer if you want to use it)
      myTileMap.DrawTile(
        tileLayer,
        tileData.TileAtlas.ImageFileName,
        position,
        tileData.TileAtlas.Position.ToVector2());
    }
  }
}
```

Load the configuration and compose the drawer:

```cs
AutoTileConfiguration autoTileConfiguration = AutoTileConfiguration.LoadFromFile("file/path.json");
MyTileMapDrawerImplementation drawer = new(myTileMap);

int layerCount = 1;
var tileIdToTileMaskSearcher = AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration);
AutoTiler autoTiler = new(layerCount, tileIdToTileMaskSearcher);
AutoTileDrawer autoTileDrawer = new(drawer, autoTiler);
```

Use the drawer to draw on the tilemap:

```cs
int layer = 0;
int tileId = 0;
Vector2 position = new(0, 0);

autoTileDrawer.DrawTiles(layer, [(position, tileId)]);
```

## Saving and loading state

Save the placed tile Ids (for a map editor, or to reload an already autotiled map) with `AutoTilerState`:

```cs
AutoTilerState state = autoTiler.SaveState();
string json = state.ToJsonString();
state.SaveToFile("map-state.json");
```

Restore it later:

```cs
AutoTilerState state = AutoTilerState.LoadFromFile("map-state.json");
autoTiler.LoadState(state); // recomputes masks and atlases in place
autoTileDrawer.LoadState(state); // does the above + clears and redraws the tilemap
```

Notes:

- Only tile IDs are stored (`{"Layers":[{"(0,0)":1},...]}`). Masks and atlases are recomputed on load, so a state never carries stale data when the configuration changes
- Because atlases are recomputed, random tile variants may differ between saves and loads
- Loading replaces the current tiles. Extra layers in the state are ignored, missing layers are left empty, and tiles whose Ids no longer exist in the configuration are dropped

## Configuration format

Configurations are JSON files loaded with `AutoTileConfiguration.LoadFromFile`. The root object matches the `AutoTileConfiguration` type:

| Key | Type | Description |
| --- | --- | --- |
| `ImageRootPath` | `string` | Root directory that image file paths are resolved against (relative to the working directory / project root). |
| `TileSize` | `uint` | Tile size in pixels. |
| `TileDefinitions` | `object` (map `string` → definition) | Tile definitions keyed by tile ID (as string). |
| `WildcardId` | `uint?` (optional) | A tile ID that acts as a wildcard during mask matching. Defaults to `null` (no wildcard). |
| `TileShape` | `int` (optional) | `0` = `Square` (default), `1` = `Isometric`. |

### Tile definition

| Key | Type | Description |
| --- | --- | --- |
| `ImageFileNameToTileMaskDefinition` | `object` (map file path → mask definition) | Image file path relative to `ImageRootPath`, mapped to its mask definitions. |
| `Name` | `string` (optional) | Display name (default `"<NONE>"`). |
| `Color` | `string` (optional) | `"(r,g,b,a)"` used by tooling (e.g. the GUI). |
| `ConnectionGroup` | `uint?` (optional) | Group ID so distinct tile IDs can match each other's masks. |

### Mask definition

| Key | Type | Description |
| --- | --- | --- |
| `AtlasPositionToTileMaskAndChance` | `object` (map `"(x,y,z)"` → mask entries) | Atlas tile coordinate mapped to a list of mask entries. `z` is a layer/alternative index (usually `0`); it is preserved in `TileAtlas.Position` so bindings can distinguish layered definitions on the same atlas tile. |

### Mask entry

| Key | Type | Description |
| --- | --- | --- |
| `Mask` | `int[8]` | The 8 neighbor tile IDs, in order: `[TopLeft, Top, TopRight, Right, BottomRight, Bottom, BottomLeft, Left]`. Use `-1` for empty tile. |
| `Chance` | `uint` | Relative weight for weighted random selection when multiple entries share the same mask (0 = never selected unless all are 0). |

### Example

```json
{
  "ImageRootPath": "../resources",
  "WildcardId": null,
  "TileSize": 16,
  "TileDefinitions": {
    "0": {
      "ImageFileNameToTileMaskDefinition": {
        "Grass.png": {
          "AtlasPositionToTileMaskAndChance": {
            "(0,0,0)": [
              { "Mask": [-1, -1, -1, -1, -1, -1, -1, -1], "Chance": 1 }
            ]
          }
        }
      },
      "Name": "Grass",
      "Color": "(167,58,145,178)",
      "ConnectionGroup": null
    }
  }
}
```

More complete samples live in [`resources/configurations/`](../resources/configurations), including connection groups and isometric examples.
