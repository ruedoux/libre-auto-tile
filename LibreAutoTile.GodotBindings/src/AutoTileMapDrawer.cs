using Godot;

namespace LibreAutoTile.GodotBindings;

internal class AutoTileMapDrawer(TileMapLayer[] tileMapLayers, AutoTileMapResource autoTileMapResource) : ITileMapDrawer
{
  private readonly TileMapLayer[] tileMapLayers = tileMapLayers;
  private readonly AutoTileMapResource autoTileMapResource = autoTileMapResource;

  public void Clear()
  {
    if (OS.GetThreadCallerId() == OS.GetMainThreadId())
      ClearImmediate();
    else
      Callable.From(ClearImmediate).CallDeferred();
  }

  private void ClearImmediate()
  {
    foreach (var tileMapLayer in tileMapLayers)
      tileMapLayer.Clear();
  }

  public void DrawTiles(
    int tileLayer, IEnumerable<(Configuration.Models.Vector2, Tiling.TileData)> positionsToTileData)
  {
    if (tileLayer >= tileMapLayers.Length)
      throw new ArgumentException($"No layer: {tileLayer}");

    if (OS.GetThreadCallerId() == OS.GetMainThreadId())
      DrawTilesImmediate(tileLayer, positionsToTileData);
    else
      Callable.From(() => DrawTilesImmediate(tileLayer, positionsToTileData)).CallDeferred();
  }

  private void DrawTilesImmediate(
    int tileLayer, IEnumerable<(Configuration.Models.Vector2, Tiling.TileData)> positionsToTileData)
  {
    foreach (var (position, tileData) in positionsToTileData)
    {
      Vector2I? atlasCoords = null;
      var sourceId = -1;
      if (tileData.TileAtlas.ImageFileName is not null && tileData.TileAtlas.ImageFileName != "")
      {
        if (autoTileMapResource.ImageFileToSourceId.TryGetValue(tileData.TileAtlas.ImageFileName, out int overrideSourceId))
        {
          var atlas = GodotTypeMapper.Map(tileData.TileAtlas.Position.ToVector2());
          var source = tileMapLayers[tileLayer].TileSet.GetSource(overrideSourceId);
          if (source.HasTile(atlas))
          {
            atlasCoords = atlas;
            sourceId = overrideSourceId;
          }
        }
      }

      tileMapLayers[tileLayer].SetCell(GodotTypeMapper.Map(position), sourceId, atlasCoords, tileData.TileAtlas.Position.Z);
    }
  }

  public int GetSourceId(string imageFileName)
  {
    int sourceId = -1;
    if (autoTileMapResource.ImageFileToSourceId.TryGetValue(imageFileName, out int foundSourceId))
      return foundSourceId;
    return sourceId;
  }
}
