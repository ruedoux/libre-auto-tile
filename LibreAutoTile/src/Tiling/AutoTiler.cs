using System.Collections.Frozen;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling.Chunks;
using LibreAutoTile.Tiling.Search;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Tiling;

/// <summary>
/// Class that manages auto tiling. Thread safe.
/// </summary>
public class AutoTiler
{
  private static readonly Vector2[] CELL_SURROUNDING_DIRECTIONS = [
    Vector2.TopLeft, Vector2.Top, Vector2.TopRight, Vector2.Right, Vector2.BottomRight, Vector2.Bottom, Vector2.BottomLeft, Vector2.Left];

  private readonly FrozenDictionary<int, TileSearcher> tileSearcherById;
  private readonly AutoTilerData autoTilerData;

  private readonly object[] layerToLock;
  private readonly DirtyPositionTracker[] layerToDirtyPositions;

  /// <summary>
  /// chunkSize must be a power of two and controls the size of each dynamically allocated chunk.
  /// chunkPoolCapacity controls how many freed chunk arrays are kept for reuse (0 disables pooling).
  /// Memory note: a chunk holds chunkSize^2 × ~64 B. At the default 128^2 that is ~1 MB/chunk,
  /// so a pool of 64 retains up to ~64 MB of chunk arrays in steady state
  /// </summary>
  public AutoTiler(
    int layerCount,
    IReadOnlyDictionary<int, TileSearcher> tileIdToTileMaskSearcher,
    int chunkSize = 128,
    int chunkPoolCapacity = 64)
  {
    if (layerCount < 1)
      throw new ArgumentOutOfRangeException(nameof(layerCount), $"Layer count must be at least 1, given: {layerCount}");

    autoTilerData = new AutoTilerData(layerCount, chunkSize, chunkPoolCapacity);

    tileSearcherById = tileIdToTileMaskSearcher.ToFrozenDictionary();
    layerToLock = new object[layerCount];
    layerToDirtyPositions = new DirtyPositionTracker[layerCount];
    for (int i = 0; i < layerCount; i++)
    {
      layerToLock[i] = new object();
      layerToDirtyPositions[i] = new(chunkSize);
    }
  }

  public void Clear()
    => LockAllLayers(0, autoTilerData.Clear);

  public int GetLayerCount()
    => autoTilerData.LayerCount;

  /// <summary>
  /// Captures a snapshot of the placed tile IDs. See <see cref="AutoTilerState"/>.
  /// </summary>
  public AutoTilerState SaveState()
  {
    List<Dictionary<Vector2, int>> layers = [];
    for (int layer = 0; layer < autoTilerData.LayerCount; layer++)
      layers.Add([]);

    LockAllLayers(0, () =>
    {
      for (int layer = 0; layer < layers.Count; layer++)
      {
        var layerTiles = layers[layer];
        foreach (var position in autoTilerData.GetAllPositions(layer))
          layerTiles[position] = autoTilerData.Get(layer, position).CentreTileId;
      }
    });

    return AutoTilerState.Construct(layers);
  }

  /// <summary>
  /// Replaces the current tiles with the given state and recomputes all masks and atlases.
  /// Extra layers in the state are ignored, missing layers are left empty, and tiles whose
  /// Id is not present in the configuration are dropped.
  /// </summary>
  public void LoadState(AutoTilerState state)
  {
    LockAllLayers(0, () =>
    {
      autoTilerData.Clear();
      for (int layer = 0; layer < layerToDirtyPositions.Length; layer++)
        layerToDirtyPositions[layer].Reset();

      int layerCount = Math.Min(state.Layers.Length, autoTilerData.LayerCount);
      for (int layer = 0; layer < layerCount; layer++)
      {
        var tiles = new List<(Vector2, int)>(state.Layers[layer].Count);
        foreach (var (position, tileId) in state.Layers[layer])
          if (tileId >= 0 && tileSearcherById.ContainsKey(tileId))
            tiles.Add((position, tileId));

        if (tiles.Count > 0)
          PlaceTilesLocked(layer, [.. tiles]);
      }
    });
  }

  public Vector2[] GetAllPositions(int layer)
  {
    ValidateLayer(layer);
    lock (layerToLock[layer])
    {
      return autoTilerData.GetAllPositions(layer);
    }
  }

  public TileData GetTile(int layer, Vector2 position)
  {
    ValidateLayer(layer);
    lock (layerToLock[layer])
    {
      return GetTileDataAt(layer, position);
    }
  }

  /// <summary>
  /// Returns the tiles at the given positions, read under a single lock.
  /// </summary>
  public (Vector2 Position, TileData TileData)[] GetTiles(int layer, IReadOnlyCollection<Vector2> positions)
  {
    ValidateLayer(layer);
    var tiles = new (Vector2, TileData)[positions.Count];
    lock (layerToLock[layer])
    {
      int i = 0;
      foreach (var position in positions)
        tiles[i++] = (position, GetTileDataAt(layer, position));
    }
    return tiles;
  }

  /// <summary>
  /// Places tiles on the given layer and recomputes the affected positions. Returns affected positions.
  /// </summary>
  public IReadOnlyCollection<Vector2> PlaceTiles(int layer, IEnumerable<(Vector2 Position, int TileId)> tiles)
  {
    ValidateLayer(layer);
    var tileArray = tiles as (Vector2 Position, int TileId)[] ?? [.. tiles];
    foreach (var (_, tileId) in tileArray)
      ValidateTileId(tileId);

    lock (layerToLock[layer])
    {
      return PlaceTilesLocked(layer, tileArray);
    }
  }

  private Vector2[] PlaceTilesLocked(int layer, (Vector2 Position, int TileId)[] tileArray)
  {
    DirtyPositionTracker dirtyPositions = layerToDirtyPositions[layer];
    foreach (var (position, tileId) in tileArray)
      if (autoTilerData.SetCentreTileId(layer, position, tileId))
        dirtyPositions.MarkWithSurrounding(position);

    Vector2[] positions = dirtyPositions.DrainToArray();
    foreach (var position in positions)
      RecomputeTileAt(layer, position);
    return positions;
  }

  private void RecomputeTileAt(int layer, Vector2 position)
  {
    Span<int> tileMaskArray = stackalloc int[8];
    TileData tileData = autoTilerData.GetCenterAndSurrounding(layer, position, CELL_SURROUNDING_DIRECTIONS, tileMaskArray);
    if (tileData.IsEmpty())
      return;

    TileMask tileMask = TileMask.FromArray(tileMaskArray);
    var bestMatch = tileSearcherById[tileData.CentreTileId].FindBestMatch(tileMask);
    autoTilerData.Set(layer, position, new(tileData.CentreTileId, tileMask, bestMatch.TileAtlas));
  }

  private TileData GetTileDataAt(int layer, Vector2 position)
    => autoTilerData.Get(layer, position);

  private void ValidateTileId(int tileId)
  {
    if (!tileSearcherById.ContainsKey(tileId) && tileId > -1)
      throw new ArgumentException($"Tile of id does not exist: {tileId}");
  }

  private void ValidateLayer(int layer)
  {
    if (layer >= autoTilerData.LayerCount || layer < 0)
      throw new ArgumentOutOfRangeException(nameof(layer), $"AutoTiler does not contain layer: {layer}");
  }

  private void LockAllLayers(int index, Action action)
  {
    if (index == layerToLock.Length)
    {
      action();
      return;
    }

    lock (layerToLock[index])
    {
      LockAllLayers(index + 1, action);
    }
  }
}
