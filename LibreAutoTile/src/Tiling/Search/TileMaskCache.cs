using System.Numerics;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Tiling.Search;

/// <summary>
/// Direct-mapped cache: each key has one slot (by hash) and Set overwrites it. Lock-free and thread safe.
/// </summary>
internal sealed class TileMaskCache<TValue>
{
  private sealed record Entry(TileMask Key, TValue Value);

  private readonly Entry?[] slots;

  public TileMaskCache(int capacity)
  {
    if (capacity <= 0)
      throw new ArgumentOutOfRangeException(nameof(capacity));

    slots = new Entry?[BitOperations.RoundUpToPowerOf2((uint)capacity)];
  }

  public bool TryGet(TileMask key, out TValue value)
  {
    Entry? entry = Volatile.Read(ref slots[GetSlotIndex(key)]);
    if (entry is not null && entry.Key.Equals(key))
    {
      value = entry.Value;
      return true;
    }

    value = default!;
    return false;
  }

  public void Set(TileMask key, TValue value)
    => Volatile.Write(ref slots[GetSlotIndex(key)], new Entry(key, value));

  private int GetSlotIndex(TileMask key)
    => key.GetHashCode() & (slots.Length - 1);
}
