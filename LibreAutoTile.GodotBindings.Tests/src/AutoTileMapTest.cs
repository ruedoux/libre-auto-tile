using SimpleTest;
using LibreAutoTile.Configuration;
using Godot;

namespace LibreAutoTile.GodotBindings.Tests;

[TestClass]
public class AutoTileMapTest
{
  [ModuleInitializer] internal static void Register() => SimpleTestRegistry.Add<AutoTileMapTest>();

  private enum TILES { GRASS = 0, WATER = 1 }
  private const string SQUARE_CONFIG_PATH = "../resources/configurations/ExampleConfigurationTransient.json";
  private const string ISOMETRIC_CONFIG_PATH = "../resources/configurations/ExampleConfigurationIsometric.json";

  [TestMethod]
  public void DrawTiles_PlacesTileMapTile_WhenCalled()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    autoTileMap.DrawTiles(0, [(Vector2I.Zero, (int)TILES.GRASS)]);
    GodotAccess.WaitNextFrames();
    var sourceId = GodotAccess.RunOnMainThread(
      () => autoTileMap.GetTileMapLayer(0).GetCellSourceId(Vector2I.Zero));

    // Then
    Assertions.AssertNotEqual(-1, sourceId);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void DrawTiles_PlacesTileMapTileSynchronously_WhenCalledOnMainThread()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    var sourceId = GodotAccess.RunOnMainThread(() =>
    {
      autoTileMap.DrawTiles(0, [(Vector2I.Zero, (int)TILES.GRASS)]);
      return autoTileMap.GetTileMapLayer(0).GetCellSourceId(Vector2I.Zero);
    });

    // Then
    Assertions.AssertNotEqual(-1, sourceId);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void Constructor_Throws_WhenCalledOffMainThread()
  {
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    Assertions.AssertThrows<InvalidOperationException>(
      () => new AutoTileMap(1, autoTileConfiguration));
  }

  [TestMethod]
  public void DrawTilesAsync_PlacesTileMapTile_WhenCalled()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    var task = autoTileMap.DrawTilesAsync(0, [(Vector2I.Zero, (int)TILES.GRASS)]);
    task.Wait();
    GodotAccess.WaitNextFrames();
    var sourceId = GodotAccess.RunOnMainThread(
      () => autoTileMap.GetTileMapLayer(0).GetCellSourceId(Vector2I.Zero));

    // Then
    Assertions.AssertNotEqual(-1, sourceId);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void GenerateTileSet_AppliesCentreTerrain_WhenConfigured()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    try
    {
      // When
      GodotAccess.RunOnMainThread(() =>
      {
        var tileSet = autoTileMap.TileSet;
        var groundSourceId = autoTileMap.GetSourceId("GrassHillsWater.png");
        var groundSource = (TileSetAtlasSource)tileSet.GetSource(groundSourceId);
        var groundTileData = groundSource.GetTileData(new Vector2I(0, 10), 0);

        // Then
        Assertions.AssertEqual(1, tileSet.GetTerrainSetsCount());
        Assertions.AssertEqual(TileSet.TerrainMode.CornersAndSides, tileSet.GetTerrainSetMode(0));
        Assertions.AssertEqual(2, tileSet.GetTerrainsCount(0));
        Assertions.AssertEqual("Ground", tileSet.GetTerrainName(0, 0));
        Assertions.AssertEqual("Water", tileSet.GetTerrainName(0, 1));

        Assertions.AssertEqual(0, groundTileData.GetTerrainSet());
        Assertions.AssertEqual(0, groundTileData.GetTerrain());
        Assertions.AssertEqual(1.0f, groundTileData.GetProbability());
        return true;
      });
    }
    finally
    {
      autoTileMap.QueueFree();
    }
  }

  [TestMethod]
  public void UpdateTileSet_PreservesExistingTerrains_WhenMatchingByName()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    GodotAccess.RunOnMainThread(() =>
    {
      var tileSet = new TileSet();
      tileSet.AddTerrainSet(0);
      tileSet.SetTerrainSetMode(0, TileSet.TerrainMode.CornersAndSides);
      tileSet.AddTerrain(0, -1);
      tileSet.SetTerrainName(0, 0, "UserTerrain");
      tileSet.AddTerrain(0, -1);
      tileSet.SetTerrainName(0, 1, "Ground");

      // When
      AutoTileMap.UpdateTileSet(tileSet, autoTileConfiguration);

      // Then
      Assertions.AssertEqual(3, tileSet.GetTerrainsCount(0));
      Assertions.AssertEqual("UserTerrain", tileSet.GetTerrainName(0, 0));
      Assertions.AssertEqual("Ground", tileSet.GetTerrainName(0, 1));
      Assertions.AssertEqual("Water", tileSet.GetTerrainName(0, 2));
      return true;
    });
  }

  [TestMethod]
  public void DrawTiles_RemovesTileMapTile_WhenCalled()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    autoTileMap.DrawTiles(0, [(Vector2I.Zero, (int)TILES.GRASS)]);
    GodotAccess.WaitNextFrames();
    autoTileMap.DrawTiles(0, [(Vector2I.Zero, -1)]);
    GodotAccess.WaitNextFrames();
    var sourceId = GodotAccess.RunOnMainThread(
      () => autoTileMap.GetTileMapLayer(0).GetCellSourceId(Vector2I.Zero));

    // Then
    Assertions.AssertEqual(-1, sourceId);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void DrawTilesAsync_RemovesTileMapTile_WhenCalled()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    var task = autoTileMap.DrawTilesAsync(0, [(Vector2I.Zero, (int)TILES.GRASS)]);
    task.Wait();
    GodotAccess.WaitNextFrames();
    task = autoTileMap.DrawTilesAsync(0, [(Vector2I.Zero, -1)]);
    task.Wait();
    GodotAccess.WaitNextFrames();
    var sourceId = GodotAccess.RunOnMainThread(
      () => autoTileMap.GetTileMapLayer(0).GetCellSourceId(Vector2I.Zero));

    // Then
    Assertions.AssertEqual(-1, sourceId);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void Clear_RemovesAllTileMapTiles_WhenCalled()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    autoTileMap.DrawTiles(0, [(Vector2I.Zero, (int)TILES.GRASS)]);
    GodotAccess.WaitNextFrames();
    autoTileMap.Clear();
    GodotAccess.WaitNextFrames();
    var usedCells = GodotAccess.RunOnMainThread(
      () => autoTileMap.GetTileMapLayer(0).GetUsedCells());

    // Then
    Assertions.AssertEqual(0, usedCells.Count);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void Clear_RemovesAllTileMapTilesSynchronously_WhenCalledOnMainThread()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    var usedCellCount = GodotAccess.RunOnMainThread(() =>
    {
      autoTileMap.DrawTiles(0, [(Vector2I.Zero, (int)TILES.GRASS)]);
      autoTileMap.Clear();
      return autoTileMap.GetTileMapLayer(0).GetUsedCells().Count;
    });

    // Then
    Assertions.AssertEqual(0, usedCellCount);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void Isometric_ConfiguresTileShapeTileLayoutAndTileSize_WhenConstructed()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(ISOMETRIC_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    var tileSet = autoTileMap.GetTileMapLayer(0).TileSet;
    var expectedTileSize = new Vector2I(
      (int)autoTileConfiguration.TileSize, (int)autoTileConfiguration.TileSize / 2);

    // Then
    Assertions.AssertEqual(TileSet.TileShapeEnum.Isometric, tileSet.TileShape);
    Assertions.AssertEqual(TileSet.TileLayoutEnum.DiamondDown, tileSet.TileLayout);
    Assertions.AssertEqual(expectedTileSize, tileSet.TileSize);
    autoTileMap.QueueFree();
  }

  [TestMethod]
  public void WorldToMap_RoundTripsMapToLocal_WhenIsometric()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(ISOMETRIC_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(1, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    try
    {
      var layer = autoTileMap.GetTileMapLayer(0);

      // When / Then
      foreach (var cell in new[] { Vector2I.Zero, new Vector2I(1, 0), new Vector2I(0, 1), new Vector2I(3, -2) })
        Assertions.AssertEqual(cell, autoTileMap.WorldToMap(layer.MapToLocal(cell)));
    }
    finally
    {
      autoTileMap.QueueFree();
    }
  }

  [TestMethod]
  public void GetLayerCount_GetsExactLayerCount_WhenCalled()
  {
    // Given
    int shouldBeLayerCount = 1;
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(SQUARE_CONFIG_PATH);
    AutoTileMap autoTileMap = GodotAccess.RunOnMainThread(
      () => new AutoTileMap(shouldBeLayerCount, autoTileConfiguration));
    GodotAccess.AddNodeToTree(autoTileMap);

    // When
    var layerCount = autoTileMap.GetLayerCount();

    // Then
    Assertions.AssertEqual(shouldBeLayerCount, layerCount);
    autoTileMap.QueueFree();
  }
}
