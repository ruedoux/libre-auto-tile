using System.Collections.Frozen;
using System.Collections.Immutable;
using Godot;
using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.GodotBindings;


internal class AutoTileMapResource
{
  private const string SOURCE_META_IMAGE_NAME = "imageFileName";
  private const int TERRAIN_SET_INDEX = 0;

  public readonly AutoTileConfiguration AutoTileConfiguration;
  public readonly FrozenDictionary<string, int> ImageFileToSourceId;
  public readonly TileSet TileSet;

  public AutoTileMapResource(AutoTileConfiguration autoTileConfiguration)
    : this(new TileSet(), autoTileConfiguration)
  {
  }

  public AutoTileMapResource(TileSet tileSet, AutoTileConfiguration autoTileConfiguration)
  {
    var imageFileToSourceId = UpdateTileSet(tileSet, autoTileConfiguration);

    AutoTileConfiguration = autoTileConfiguration;
    ImageFileToSourceId = imageFileToSourceId.ToFrozenDictionary();
    TileSet = tileSet;
  }

  private static Dictionary<string, int> UpdateTileSet(TileSet tileSet, AutoTileConfiguration autoTileConfiguration)
  {
    autoTileConfiguration.VerifyFiles();
    TileSet.TileShapeEnum godotTileShape = GodotTypeMapper.Map(autoTileConfiguration.TileShape);
    tileSet.TileShape = godotTileShape;
    tileSet.TileSize = GodotTypeMapper.Map(autoTileConfiguration.TileShape.GetCellSize((int)autoTileConfiguration.TileSize));
    if (godotTileShape == TileSet.TileShapeEnum.Isometric)
      tileSet.TileLayout = TileSet.TileLayoutEnum.DiamondDown;

    var existingSources = RetrieveMetaFromTileSet(tileSet);
    var imageFileNamesToAtlasPositions = AutoTileConfigurationExtractor.GetImageFileNameToAtlasPositions(
      autoTileConfiguration);

    Dictionary<string, int> imageFileToSourceId = [];
    foreach (var (imageFileName, _) in imageFileNamesToAtlasPositions)
    {
      int sourceId = existingSources.TryGetValue(imageFileName, out int existingSourceId)
        ? existingSourceId
        : tileSet.AddSource(new TileSetAtlasSource());
      imageFileToSourceId[imageFileName] = sourceId;
      var tileSize = (int)autoTileConfiguration.TileSize;
      var imageFilePath = Path.Join(autoTileConfiguration.ImageRootPath, imageFileName);
      var image = Image.LoadFromFile(imageFilePath);

      var source = (TileSetAtlasSource)tileSet.GetSource(sourceId);
      source.ResourceName = imageFileName;
      source.SetMeta(SOURCE_META_IMAGE_NAME, imageFileName);
      source.TextureRegionSize = new Vector2I(tileSize, tileSize);
      source.Texture = ImageTexture.CreateFromImage(image);
    }

    ApplyTerrains(tileSet, autoTileConfiguration, imageFileToSourceId);

    return imageFileToSourceId;
  }

  private static void ApplyTerrains(
    TileSet tileSet, AutoTileConfiguration autoTileConfiguration, Dictionary<string, int> imageFileToSourceId)
  {
    var tileIdToTerrainIndex = BuildTerrainSet(tileSet, autoTileConfiguration);
    foreach (var (tileId, tileDefinition) in autoTileConfiguration.TileDefinitions)
    {
      int centreTerrainIndex = tileIdToTerrainIndex[(int)tileId];
      foreach (var (imageFileName, tileMaskDefinition) in tileDefinition.ImageFileNameToTileMaskDefinition)
      {
        if (!imageFileToSourceId.TryGetValue(imageFileName, out int sourceId))
          continue;

        var source = (TileSetAtlasSource)tileSet.GetSource(sourceId);
        foreach (var (atlasPosition, tileMaskData) in tileMaskDefinition.AtlasPositionToTileMaskAndChance)
        {
          if (tileMaskData.IsDefaultOrEmpty)
            continue;

          var coords = GodotTypeMapper.Map(atlasPosition.ToVector2());
          if (!source.HasTile(coords))
            source.CreateTile(coords);

          if (atlasPosition.Z > 0 && !source.HasAlternativeTile(coords, atlasPosition.Z))
            source.CreateAlternativeTile(coords, atlasPosition.Z);

          var tileData = source.GetTileData(coords, atlasPosition.Z);

          tileData.TerrainSet = TERRAIN_SET_INDEX;
          tileData.Terrain = centreTerrainIndex;
          tileData.Probability = tileMaskData[0].Chance;
        }
      }
    }
  }

  private static Dictionary<int, int> BuildTerrainSet(TileSet tileSet, AutoTileConfiguration autoTileConfiguration)
  {
    if (tileSet.GetTerrainSetsCount() == 0)
    {
      tileSet.AddTerrainSet(TERRAIN_SET_INDEX);
      tileSet.SetTerrainSetMode(TERRAIN_SET_INDEX, TileSet.TerrainMode.CornersAndSides);
    }

    Dictionary<string, int> terrainNameToIndex = [];
    for (int i = 0; i < tileSet.GetTerrainsCount(TERRAIN_SET_INDEX); i++)
    {
      string terrainName = tileSet.GetTerrainName(TERRAIN_SET_INDEX, i);
      if (!string.IsNullOrEmpty(terrainName))
        terrainNameToIndex[terrainName] = i;
    }

    Dictionary<int, int> tileIdToTerrainIndex = [];
    foreach (var (tileId, tileDefinition) in autoTileConfiguration.TileDefinitions.OrderBy(kvp => kvp.Key))
    {
      int terrainIndex;
      if (!terrainNameToIndex.TryGetValue(tileDefinition.Name, out terrainIndex))
      {
        terrainIndex = tileSet.GetTerrainsCount(TERRAIN_SET_INDEX);
        tileSet.AddTerrain(TERRAIN_SET_INDEX, -1);
        tileSet.SetTerrainName(TERRAIN_SET_INDEX, terrainIndex, tileDefinition.Name);
        terrainNameToIndex[tileDefinition.Name] = terrainIndex;
      }

      tileIdToTerrainIndex[(int)tileId] = terrainIndex;
      var terrainColor = GodotTypeMapper.Map(tileDefinition.Color);
      terrainColor.A = 1.0f; // Godot screams if alpha is not 1
      tileSet.SetTerrainColor(TERRAIN_SET_INDEX, terrainIndex, terrainColor);
    }

    return tileIdToTerrainIndex;
  }

  private static Dictionary<string, int> RetrieveMetaFromTileSet(TileSet tileSet)
  {
    Dictionary<string, int> imageFileToSourceId = [];
    for (int i = 0; i < tileSet.GetSourceCount(); i++)
    {
      var sourceId = tileSet.GetSourceId(i);
      var source = tileSet.GetSource(sourceId);

      // Skip sources that were not added by the library
      if (source.HasMeta(SOURCE_META_IMAGE_NAME) && source is TileSetAtlasSource)
        imageFileToSourceId[(string)source.GetMeta(SOURCE_META_IMAGE_NAME)] = sourceId;
    }

    return imageFileToSourceId;
  }
}
