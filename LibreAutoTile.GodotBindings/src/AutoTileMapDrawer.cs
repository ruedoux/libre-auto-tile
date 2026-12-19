using Godot;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.GodotBindings;

internal class AutoTileMapDrawer(TileMapLayer[] tileMapLayers, AutoTileMapResource autoTileMapResource) : ITileMapDrawer
{
  private readonly TileMapLayer[] tileMapLayers = tileMapLayers;
  private readonly AutoTileMapResource autoTileMapResource = autoTileMapResource;

  private const int NO_SOURCE = -1;
  private const int UNRESOLVED = -2;

  // Indexed by TileAtlas.ImageFileId, filled the first time an image is drawn. Main thread only.
  private int[] sourceIdByImageFileId = [];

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
    TileMapLayer tileMapLayer = tileMapLayers[tileLayer];
    foreach (var (position, tileData) in positionsToTileData)
    {
      TileAtlas tileAtlas = tileData.TileAtlas;
      int sourceId = GetOrResolveSourceId(tileAtlas);
      Vector2I? atlasCoords = sourceId == NO_SOURCE ? null : new Vector2I(tileAtlas.Position.X, tileAtlas.Position.Y);
      tileMapLayer.SetCell(GodotTypeMapper.Map(position), sourceId, atlasCoords, tileAtlas.Position.Z);
    }
  }

  public int GetSourceId(string imageFileName)
  {
    if (autoTileMapResource.ImageFileToSourceId.TryGetValue(imageFileName, out int sourceId))
      return sourceId;
    return -1;
  }

  private int GetOrResolveSourceId(TileAtlas tileAtlas)
  {
    int imageFileId = tileAtlas.ImageFileId;
    if (imageFileId >= sourceIdByImageFileId.Length)
    {
      int oldLength = sourceIdByImageFileId.Length;
      Array.Resize(ref sourceIdByImageFileId, imageFileId + 1);
      Array.Fill(sourceIdByImageFileId, UNRESOLVED, oldLength, sourceIdByImageFileId.Length - oldLength);
    }

    ref int sourceId = ref sourceIdByImageFileId[imageFileId];
    if (sourceId == UNRESOLVED)
      sourceId = string.IsNullOrEmpty(tileAtlas.ImageFileName) ? NO_SOURCE : GetSourceId(tileAtlas.ImageFileName);
    return sourceId;
  }
}
