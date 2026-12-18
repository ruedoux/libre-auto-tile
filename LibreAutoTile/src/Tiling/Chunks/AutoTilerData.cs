using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LibreAutoTile.Configuration.Models;

namespace LibreAutoTile.Tiling.Chunks;

internal class AutoTilerData
{
  private struct Chunk(TileData[] tiles, int nonEmptyCount)
  {
    public TileData[] Tiles = tiles;
    public int NonEmptyCount = nonEmptyCount;
  }

  public int LayerCount => chunks.Length;

  private readonly int chunkPower;
  private readonly Dictionary<long, Chunk>[] chunks;
  private readonly ChunkArrayPool<TileData>[] pool;

  public AutoTilerData(int layerCount, int chunkSize, int chunkPoolCapacity)
  {
    if (layerCount < 1)
      throw new ArgumentOutOfRangeException(nameof(layerCount));

    if (!ChunkMath.IsPowerOfTwo(chunkSize))
      throw new ArgumentOutOfRangeException(nameof(chunkSize), "Chunk size must be a power of two and at least 1.");

    if (chunkPoolCapacity < 0)
      throw new ArgumentOutOfRangeException(nameof(chunkPoolCapacity), "Chunk pool capacity cannot be negative.");

    chunkPower = ChunkMath.GetChunkPower(chunkSize);

    chunks = new Dictionary<long, Chunk>[layerCount];
    pool = new ChunkArrayPool<TileData>[layerCount];
    for (int i = 0; i < layerCount; i++)
    {
      chunks[i] = [];
      pool[i] = new(chunkSize * chunkSize, chunkPoolCapacity, TileData.Empty);
    }
  }

  public TileData Get(int layer, Vector2 position)
  {
    if (!chunks[layer].TryGetValue(GetKey(position), out var chunk))
      return TileData.Empty;
    return chunk.Tiles[GetLocalIndex(position)];
  }

  public TileData GetCenterAndSurrounding(
    int layer,
    Vector2 position,
    ReadOnlySpan<Vector2> surroundingDirections,
    Span<int> surroundingCentreTileIds)
  {
    long key = GetKey(position);
    ref var chunk = ref CollectionsMarshal.GetValueRefOrNullRef(chunks[layer], key);
    if (Unsafe.IsNullRef(ref chunk))
    {
      for (int i = 0; i < surroundingDirections.Length; i++)
        surroundingCentreTileIds[i] = Get(layer, position + surroundingDirections[i]).CentreTileId;
      return TileData.Empty;
    }

    TileData center = chunk.Tiles[GetLocalIndex(position)];
    for (int i = 0; i < surroundingDirections.Length; i++)
    {
      Vector2 neighbour = position + surroundingDirections[i];
      if (GetKey(neighbour) == key)
        surroundingCentreTileIds[i] = chunk.Tiles[GetLocalIndex(neighbour)].CentreTileId;
      else
        surroundingCentreTileIds[i] = Get(layer, neighbour).CentreTileId;
    }
    return center;
  }

  public bool Set(int layer, Vector2 position, TileData tileData)
  {
    long key = GetKey(position);
    ref var chunk = ref CollectionsMarshal.GetValueRefOrNullRef(chunks[layer], key);
    if (Unsafe.IsNullRef(ref chunk))
    {
      if (tileData.IsEmpty())
        return true;

      var array = pool[layer].Rent();
      array[GetLocalIndex(position)] = tileData;
      chunks[layer].Add(key, new Chunk(array, 1));
      return true;
    }

    int localIndex = GetLocalIndex(position);
    ref var cell = ref chunk.Tiles[localIndex];
    bool wasEmpty = cell.IsEmpty();
    bool isEmpty = tileData.IsEmpty();
    cell = tileData;

    if (wasEmpty && !isEmpty)
      chunk.NonEmptyCount++;
    else if (!wasEmpty && isEmpty && --chunk.NonEmptyCount == 0)
    {
      var array = chunk.Tiles;
      chunks[layer].Remove(key);
      pool[layer].Return(array, alreadyCleared: true); // chunk is freed only once all its cells are empty
    }

    return true;
  }

  /// <summary>
  /// Sets only the centre tile id (negative removes the tile). Returns false when there is nothing to change
  /// </summary>
  public bool SetCentreTileId(int layer, Vector2 position, int tileId)
  {
    int currentTileId = Get(layer, position).CentreTileId;
    if (tileId < 0)
      return currentTileId >= 0 && Remove(layer, position);

    if (currentTileId == tileId)
      return false;

    Set(layer, position, new(tileId, default, default));
    return true;
  }

  public bool Remove(int layer, Vector2 position)
  {
    long key = GetKey(position);
    ref var chunk = ref CollectionsMarshal.GetValueRefOrNullRef(chunks[layer], key);
    if (Unsafe.IsNullRef(ref chunk))
      return false;

    int localIndex = GetLocalIndex(position);
    ref var cell = ref chunk.Tiles[localIndex];
    if (cell.IsEmpty())
      return false;

    cell = TileData.Empty;
    if (--chunk.NonEmptyCount == 0)
    {
      var array = chunk.Tiles;
      chunks[layer].Remove(key);
      pool[layer].Return(array, alreadyCleared: true); // chunk is freed only once all its cells are empty
    }

    return true;
  }

  public void Clear()
  {
    for (int layer = 0; layer < chunks.Length; layer++)
    {
      foreach (var chunk in chunks[layer].Values)
        pool[layer].Return(chunk.Tiles);
      chunks[layer].Clear();
    }
  }

  public Vector2[] GetAllPositions(int layer)
  {
    List<Vector2> positions = [];
    foreach (var (key, chunk) in chunks[layer])
    {
      for (int localIndex = 0; localIndex < chunk.Tiles.Length; localIndex++)
      {
        if (!chunk.Tiles[localIndex].IsEmpty())
          positions.Add(ChunkMath.ToWorldPosition(key, localIndex, chunkPower));
      }
    }
    return [.. positions];
  }

  private long GetKey(Vector2 position)
    => ChunkMath.GetChunkKey(position, chunkPower);

  private int GetLocalIndex(Vector2 position)
    => ChunkMath.GetLocalIndex(position, chunkPower);
}
