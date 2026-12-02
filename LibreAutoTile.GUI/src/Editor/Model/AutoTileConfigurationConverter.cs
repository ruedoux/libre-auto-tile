using Godot;
using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.GodotBindings;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.GUI.Editor.Model;

public static class AutoTileConfigurationConverter
{
  public static AutoTileConfiguration GetAsAutoTileConfiguration(
    IEnumerable<TileModel> createdTiles,
    BitmaskDatabase tileDatabase,
    string imageRootPath,
    int tileSize,
    TileShape tileShape,
    int? wildcardId,
    string? projectRoot = null)
  {
    var allMasks = GroupMasksByTileId(tileDatabase, imageRootPath, projectRoot);

    Dictionary<uint, TileDefinition> tileDefinitions = [];
    foreach (var tile in createdTiles)
    {
      Color color = tile.Color;
      TileColor tileColor = new(
        r: (byte)color.R8, g: (byte)color.G8, b: (byte)color.B8, a: (byte)color.A8);

      var tileDefinition = TileDefinition.Construct(
        BuildTileMaskDefinitions(allMasks, tile.TileId),
        name: tile.TileName,
        color: tileColor,
        connectionGroup: tile.ConnectionGroup);
      tileDefinitions[(uint)tile.TileId] = tileDefinition;
    }

    return AutoTileConfiguration.Construct(
      imageRootPath,
      (uint)tileSize,
      tileDefinitions,
      wildcardId: wildcardId is int id ? (uint)id : null,
      tileShape: tileShape);
  }

  public static AutoTileConfiguration LoadConfiguration(
    string filePath, TileCollection tiles, BitmaskDatabase bitmaskDatabase, string? projectRoot = null)
  {
    if (!File.Exists(filePath))
      throw new InvalidOperationException($"File doesnt exist: '{filePath}'");

    var jsonString = File.ReadAllText(filePath);
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new InvalidOperationException("Loading json file results in null");
    if (autoTileConfiguration.TileDefinitions.Count == 0)
      throw new InvalidOperationException("To load you need at least one tile definition");

    tiles.Clear();
    bitmaskDatabase.Clear();

    foreach (var (tileId, tileDefinition) in autoTileConfiguration.TileDefinitions)
      tiles.Add(
        tileId: (int)tileId,
        tileName: tileDefinition.Name,
        color: GodotTypeMapper.Map(tileDefinition.Color),
        connectionGroup: tileDefinition.ConnectionGroup);

    Dictionary<string, Dictionary<Configuration.Models.Vector3, BitmaskData>> imageFileNameToMappedBitmaskData = [];
    foreach (var (tileId, tileDefinition) in autoTileConfiguration.TileDefinitions)
    {
      foreach (var (imageFileName, tileMaskDefinition) in tileDefinition.ImageFileNameToTileMaskDefinition)
      {
        if (!imageFileNameToMappedBitmaskData.TryGetValue(imageFileName, out var positionToTileData))
        {
          positionToTileData = [];
          imageFileNameToMappedBitmaskData[imageFileName] = positionToTileData;
        }

        foreach (var (position, tileMasksAndChance) in tileMaskDefinition.AtlasPositionToTileMaskAndChance)
        {
          if (!positionToTileData.TryGetValue(position, out var bitmaskData))
          {
            bitmaskData = new();
            positionToTileData[position] = bitmaskData;
          }

          bitmaskData.SetCentreTileId(position.Z, (int)tileId);
          foreach (var (tileMask, chance) in tileMasksAndChance)
          {
            bitmaskData.AddTileMask(position.Z, TileMask.FromArray([.. tileMask]));
            bitmaskData.SetProbability(position.Z, chance);
          }
        }
      }
    }

    foreach (var (imageFileName, mappedTileData) in imageFileNameToMappedBitmaskData)
      foreach (var (position, guiTileData) in mappedTileData)
        bitmaskDatabase.SetPackedTileData(
          ToAbsoluteImagePath(projectRoot, autoTileConfiguration.ImageRootPath, imageFileName), GodotTypeMapper.Map(position.ToVector2()), guiTileData);

    return autoTileConfiguration;
  }

  private static (
    List<string> ImageFileNames,
    Dictionary<int, Dictionary<string, Dictionary<Configuration.Models.Vector3, List<TileMaskData>>>> ByTileId)
    GroupMasksByTileId(BitmaskDatabase tileDatabase, string imageRootPath, string? projectRoot)
  {
    List<string> imageFileNames = [];
    Dictionary<int, Dictionary<string, Dictionary<Configuration.Models.Vector3, List<TileMaskData>>>> byTileId = [];

    foreach (var (fileName, positionToBitmaskData) in tileDatabase.GetAll())
    {
      string relativeFileName = projectRoot is null
        ? fileName
        : Path.GetRelativePath(ImagesBaseDir(projectRoot, imageRootPath), fileName);
      imageFileNames.Add(relativeFileName);

      foreach (var (position, bitmaskData) in positionToBitmaskData)
      {
        foreach (var (layer, fullTileMask) in bitmaskData.GetAll())
        {
          int centreTileId = fullTileMask.CentreTileId;
          if (centreTileId < 0)
            continue;

          var positionWithLayer = Configuration.Models.Vector3.From(GodotTypeMapper.Map(position), layer);

          if (!byTileId.TryGetValue(centreTileId, out var imageToPositions))
          {
            imageToPositions = [];
            byTileId[centreTileId] = imageToPositions;
          }

          if (!imageToPositions.TryGetValue(relativeFileName, out var positions))
          {
            positions = [];
            imageToPositions[relativeFileName] = positions;
          }

          if (!positions.TryGetValue(positionWithLayer, out var tileMasks))
          {
            tileMasks = [];
            positions[positionWithLayer] = tileMasks;
          }

          tileMasks.Add(TileMaskData.Construct(
            fullTileMask.TileMask.ToArray(), bitmaskData.GetProbability(layer)));
        }
      }
    }

    return (imageFileNames, byTileId);
  }

  private static string BaseDir(string? projectRoot)
    => string.IsNullOrEmpty(projectRoot) ? "." : projectRoot;

  public static string GetAbsoluteImageRootPath(string? projectRoot, string imageRootPath)
    => ImagesBaseDir(projectRoot, imageRootPath);

  private static string ImagesBaseDir(string? projectRoot, string imageRootPath)
    => Path.GetFullPath(Path.Combine(BaseDir(projectRoot), imageRootPath));

  private static string ToAbsoluteImagePath(string? projectRoot, string imageRootPath, string imageFileName)
    => Path.GetFullPath(Path.Combine(BaseDir(projectRoot), imageRootPath, imageFileName));

  private static Dictionary<string, TileMaskDefinition> BuildTileMaskDefinitions(
    (List<string> ImageFileNames,
      Dictionary<int, Dictionary<string, Dictionary<Configuration.Models.Vector3, List<TileMaskData>>>> ByTileId) allMasks,
    int tileId)
  {
    Dictionary<string, TileMaskDefinition> imageFileNameToTileMaskDefinition = [];
    allMasks.ByTileId.TryGetValue(tileId, out var imageToPositions);

    foreach (var imageFileName in allMasks.ImageFileNames)
    {
      Dictionary<Configuration.Models.Vector3, List<TileMaskData>> positions =
        imageToPositions is not null && imageToPositions.TryGetValue(imageFileName, out var p) ? p : [];

      imageFileNameToTileMaskDefinition[imageFileName] = TileMaskDefinition.Construct(
        positions.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray()));
    }

    return imageFileNameToTileMaskDefinition;
  }

  public static Dictionary<uint, (Configuration.Models.Vector3, string)> GetTileIdToImageLocation(
    AutoTileConfiguration autoTileConfiguration)
  {
    Dictionary<uint, (Configuration.Models.Vector3, string)> tileIdToImageLocation = [];
    foreach (var (tileId, tileDefinition) in autoTileConfiguration.TileDefinitions)
    {
      var bestImageLocation = FindBestImageLocation(tileDefinition);
      if (bestImageLocation is not null)
        tileIdToImageLocation[tileId] = bestImageLocation.Value;
    }

    return tileIdToImageLocation;
  }

  private static (Configuration.Models.Vector3, string)? FindBestImageLocation(
    TileDefinition tileDefinition)
  {
    var defaultMask = TileMask.FromArray([-1, -1, -1, -1, -1, -1, -1, -1]);
    (Configuration.Models.Vector3, string)? latestMatch = null;
    foreach (var (imageFileName, tileMaskDefinition) in tileDefinition.ImageFileNameToTileMaskDefinition)
    {
      foreach (var (atlasPosition, tileMaskDatas) in tileMaskDefinition.AtlasPositionToTileMaskAndChance)
      {
        if (tileMaskDatas.Any(tileMaskData => TileMask.FromArray([.. tileMaskData.Mask]) == defaultMask))
          return new(atlasPosition, imageFileName);
        latestMatch = new(atlasPosition, imageFileName);
      }
    }

    return latestMatch;
  }
}
