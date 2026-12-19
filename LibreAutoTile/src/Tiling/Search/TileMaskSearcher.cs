using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Runtime.InteropServices;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Tiling.Search;


/// <summary>
/// Finds best fitting mask. Thread safe.
/// </summary>
public class TileMaskSearcher
{
  public const int DEFAULT_WILDCARD_ID = -2;

  private readonly FrozenDictionary<TileMask, int> itemIndexByMask;
  private readonly ImmutableArray<TileMask> items;
  private readonly IndexSearcher indexSearcher;
  private readonly TileMaskCache<int>? cache;

  public TileMaskSearcher(
    IEnumerable<TileMask> tileMasks,
    HashSet<int>? connectionGroupTileIds = null,
    uint? wildcardId = null,
    int cacheSize = 4096)
  {
    items = [.. tileMasks.Distinct()];
    itemIndexByMask = items.Select(static (mask, index) => KeyValuePair.Create(mask, index)).ToFrozenDictionary();
    indexSearcher = new(
      items.Length,
      [.. BuildTileIdToItemIndexes(connectionGroupTileIds ?? []).Select(static d => d.ToFrozenDictionary())],
      (int?)wildcardId ?? DEFAULT_WILDCARD_ID);

    if (cacheSize > 0)
      cache = new(cacheSize);
    else
      cache = null;
  }

  /// <summary>
  /// If no field has a match returns random item
  /// </summary>
  public TileMask FindBestMatch(TileMask target)
  {
    int index = FindBestMatchIndex(target);
    return index >= 0 ? items[index] : new();
  }

  internal int ItemCount => items.Length;

  internal TileMask GetItem(int index) => items[index];

  /// <summary>Index of the best matching item, -1 when there are no items</summary>
  internal int FindBestMatchIndex(TileMask target)
  {
    if (itemIndexByMask.TryGetValue(target, out int exactIndex))
      return exactIndex;

    if (cache?.TryGet(target, out int cachedIndex) == true)
      return cachedIndex;

    int bestIndex = indexSearcher.Search(target);
    if (bestIndex < 0 && items.Length > 0)
      bestIndex = 0;

    cache?.Set(target, bestIndex);
    return bestIndex;
  }

  private Dictionary<int, ImmutableArray<int>>[] BuildTileIdToItemIndexes(HashSet<int> connectionGroupTileIds)
  {
    Dictionary<int, HashSet<int>>[] indexes = [[], [], [], [], [], [], [], []];

    for (int itemIndex = 0; itemIndex < items.Length; itemIndex++)
    {
      for (int fieldIndex = 0; fieldIndex < 8; fieldIndex++)
      {
        var dict = indexes[fieldIndex];
        int tileId = items[itemIndex].GetTileIdByIndex(fieldIndex);
        AddItemIndex(dict, tileId, itemIndex);
        if (!connectionGroupTileIds.Contains(tileId))
          continue;

        foreach (int groupId in connectionGroupTileIds)
          AddItemIndex(dict, groupId, itemIndex);
      }
    }

    return [.. indexes.Select(static dict =>
      dict.ToDictionary(static kvp => kvp.Key, static kvp => kvp.Value.ToImmutableArray()))];
  }

  private static void AddItemIndex(Dictionary<int, HashSet<int>> dict, int key, int value)
  {
    ref var values = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, key, out _);
    (values ??= []).Add(value);
  }
}
