using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling.Search;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Tiling;

public static class AutoTileConfigurationExtractor
{
  public static Dictionary<uint, HashSet<int>> GetConnectionGroupToTileIds(
    AutoTileConfiguration autoTileConfiguration)
  => autoTileConfiguration.TileDefinitions
      .Where(td => td.Value.ConnectionGroup != null)
      .GroupBy(td => td.Value.ConnectionGroup!.Value)
      .ToDictionary(g => g.Key, g => new HashSet<int>(g.Select(td => (int)td.Key)));

  public static Dictionary<string, HashSet<Vector3>> GetImageFileNameToAtlasPositions(
    AutoTileConfiguration autoTileConfiguration)
  {
    Dictionary<string, HashSet<Vector3>> imageFileNamesToAtlasPositions = [];
    foreach (var (_, tileDefinition) in autoTileConfiguration.TileDefinitions)
    {
      foreach (var (imageFileName, tileMaskDefinition) in tileDefinition.ImageFileNameToTileMaskDefinition)
      {
        foreach (var (atlasPosition, _) in tileMaskDefinition.AtlasPositionToTileMaskAndChance)
        {
          if (!imageFileNamesToAtlasPositions.TryGetValue(imageFileName, out var atlasPositions))
          {
            atlasPositions = [];
            imageFileNamesToAtlasPositions[imageFileName] = atlasPositions;
          }
          atlasPositions.Add(atlasPosition);
        }
      }
    }

    return imageFileNamesToAtlasPositions;
  }

  public static (TileMask TileMask, TileAtlas TileAtlas)[] GetSortedItems(
    TileDefinition tileDefinition)
  {
    List<(TileMask TileMask, TileAtlas TileAtlas)> items = [];
    var imageFileNamesInOrder = tileDefinition.ImageFileNameToTileMaskDefinition
      .OrderBy(static entry => entry.Key, StringComparer.Ordinal);
    foreach (var (imageFileName, tileMaskDefinition) in imageFileNamesInOrder)
    {
      var atlasPositionsInOrder = tileMaskDefinition.AtlasPositionToTileMaskAndChance
        .OrderBy(static entry => entry.Key.Y)
        .ThenBy(static entry => entry.Key.X)
        .ThenBy(static entry => entry.Key.Z);
      foreach (var (position, tileMaskAndChanceArray) in atlasPositionsInOrder)
      {
        foreach (var (mask, chance) in tileMaskAndChanceArray)
        {
          TileMask tileMask = TileMask.FromArray([.. mask]);
          TileAtlas tileAtlas = new(position, imageFileName, chance);
          items.Add(new(tileMask, tileAtlas));
        }
      }
    }
    return [.. items];
  }

  public static Dictionary<int, TileSearcher> BuildTileIdToTileMaskSearcher(
    AutoTileConfiguration autoTileConfiguration, int cacheSize = 1024)
  {
    var connectionGroupToTileIds = GetConnectionGroupToTileIds(autoTileConfiguration);

    Dictionary<int, TileSearcher> tileIdToTileSearcher = [];
    foreach (var (tileId, tileDefinition) in autoTileConfiguration.TileDefinitions)
    {
      var items = GetSortedItems(tileDefinition);

      HashSet<int>? connectionGroupArray = null;
      if (tileDefinition.ConnectionGroup is not null)
        connectionGroupArray = connectionGroupToTileIds[(uint)tileDefinition.ConnectionGroup];

      TileMaskSearcher tileMaskSearcher = new(
        items.Select(x => x.TileMask),
        connectionGroupArray,
        autoTileConfiguration.WildcardId,
        cacheSize);
      TileAtlasResolver tileAtlasResolver = new(items);
      tileIdToTileSearcher.Add((int)tileId, new(tileMaskSearcher, tileAtlasResolver));
    }
    return tileIdToTileSearcher;
  }
}
