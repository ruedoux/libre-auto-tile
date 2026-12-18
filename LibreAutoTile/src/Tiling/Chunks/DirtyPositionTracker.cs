using LibreAutoTile.Configuration.Models;
using BitOperations = System.Numerics.BitOperations;

namespace LibreAutoTile.Tiling.Chunks;

/// <summary>
/// Set of positions to recompute, stored as one bitmap per chunk (bit = cell).
/// Not thread safe: used under the owning layer's lock.
/// </summary>
internal sealed class DirtyPositionTracker
{
  private const int MAX_POOLED_BITMAPS = 64;
  private const int MAX_RETAINED_CHUNK_ENTRIES = 1024;

  private readonly int chunkPower;

  private readonly ChunkArrayPool<ulong> bitmapPool;
  private Dictionary<long, ulong[]> chunkKeyToBitmap = []; // Faster than Vector2 lookup (int+int hash is slower than ulong)

  // Cache for lookup
  private long lastChunkKey;
  private ulong[]? lastBitmap;

  public int Count { get; private set; }

  public DirtyPositionTracker(int chunkSize)
  {
    if (!ChunkMath.IsPowerOfTwo(chunkSize))
      throw new ArgumentOutOfRangeException(nameof(chunkSize), "Chunk size must be a power of two.");

    chunkPower = ChunkMath.GetChunkPower(chunkSize);
    bitmapPool = new(Bitset.GetWordCount(chunkSize * chunkSize), MAX_POOLED_BITMAPS, emptyValue: 0);
  }

  /// <summary>Marks the position and its 8 surrounding positions.</summary>
  public void MarkWithSurrounding(Vector2 position)
  {
    for (int dy = -1; dy <= 1; dy++)
      for (int dx = -1; dx <= 1; dx++)
        Mark(new(position.X + dx, position.Y + dy));
  }

  public void Mark(Vector2 position)
  {
    ulong[] bitmap = GetOrAddBitmap(ChunkMath.GetChunkKey(position, chunkPower));
    if (Bitset.TrySet(bitmap, ChunkMath.GetLocalIndex(position, chunkPower)))
      Count++;
  }

  /// <summary>
  /// Returns all marked positions (row-major within each chunk) and empties the tracker.
  /// </summary>
  public Vector2[] DrainToArray()
  {
    var positions = new Vector2[Count];
    int written = 0;
    // No single keys are ever removed, so the dictionary enumerates in insertion order.
    foreach (var (chunkKey, bitmap) in chunkKeyToBitmap)
    {
      for (int wordIndex = 0; wordIndex < bitmap.Length; wordIndex++)
      {
        ulong word = bitmap[wordIndex];
        while (word != 0)
        {
          int localIndex = Bitset.GetBitIndex(wordIndex, Bitset.PopLowestSetBit(ref word));
          positions[written++] = ChunkMath.ToWorldPosition(chunkKey, localIndex, chunkPower);
        }
      }
    }

    Reset();
    return positions;
  }

  public void Reset()
  {
    foreach (var bitmap in chunkKeyToBitmap.Values)
      bitmapPool.Return(bitmap);

    // Dictionary.Clear() also wipes its whole capacity; drop it if a huge batch inflated it.
    if (chunkKeyToBitmap.Count > MAX_RETAINED_CHUNK_ENTRIES)
      chunkKeyToBitmap = [];
    else
      chunkKeyToBitmap.Clear();

    lastBitmap = null;
    Count = 0;
  }

  private ulong[] GetOrAddBitmap(long chunkKey)
  {
    if (lastBitmap is not null && chunkKey == lastChunkKey)
      return lastBitmap;

    if (!chunkKeyToBitmap.TryGetValue(chunkKey, out var bitmap))
    {
      bitmap = bitmapPool.Rent();
      chunkKeyToBitmap.Add(chunkKey, bitmap);
    }

    lastChunkKey = chunkKey;
    lastBitmap = bitmap;
    return bitmap;
  }

  /// <summary>Bit operations over a ulong[], 64 bits per word</summary>
  private static class Bitset
  {
    private const int BITS_PER_WORD = 64;

    public static int GetWordCount(int bitCount)
      => (bitCount + BITS_PER_WORD - 1) / BITS_PER_WORD;

    /// <summary>Sets the bit; returns false if it was already set.</summary>
    public static bool TrySet(ulong[] words, int bitIndex)
    {
      ref ulong word = ref words[bitIndex / BITS_PER_WORD];
      ulong bit = 1UL << (bitIndex % BITS_PER_WORD);
      if ((word & bit) != 0)
        return false;

      word |= bit;
      return true;
    }

    /// <summary>Clears the lowest set bit of a non zero word and returns its position (0-63)</summary>
    public static int PopLowestSetBit(ref ulong word)
    {
      int bitInWord = BitOperations.TrailingZeroCount(word);
      word &= word - 1;
      return bitInWord;
    }

    public static int GetBitIndex(int wordIndex, int bitInWord)
      => (wordIndex * BITS_PER_WORD) + bitInWord;
  }
}
