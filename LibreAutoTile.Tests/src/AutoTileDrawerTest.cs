using LibreAutoTile.Tiling;
using SimpleTest;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling.Search;

namespace LibreAutoTile.Tests;


[TestClass]
public class AutoTileDrawerTest
{
  [ModuleInitializer] internal static void Register() => SimpleTestRegistry.Add<AutoTileDrawerTest>();

  [TestMethod]
  public void DrawTiles_ShouldDrawTiles_WhenMockedDrawer()
  {
    // Given
    Vector2[] positions = Helpers.GetVector2Rectangle(Vector2.Zero, new(16, 16));
    AutoTiler autoTiler = new(1, new Dictionary<int, TileSearcher>() { { 0, new(new([], []), new([])) } });
    MockedTileMapDrawer testTileMapDrawer = new(1);
    AutoTileDrawer autoTileDrawer = new(testTileMapDrawer, autoTiler);

    // When
    autoTileDrawer.DrawTiles(0, Helpers.GetMockedPositionsToTileIds(positions));

    // Then
    foreach (var position in positions)
      Assertions.AssertEqual(
        Helpers.TILE_ID, testTileMapDrawer.Data[0][new(position.X, position.Y)].CentreTileId);
  }

  [TestMethod]
  public void DrawTilesAsync_ShouldDrawTiles_WhenMockedDrawer()
  {
    // Given
    Vector2[] positions = Helpers.GetVector2Rectangle(Vector2.Zero, new(16, 16));

    AutoTiler autoTiler = new(1, new Dictionary<int, TileSearcher>() { { 0, new(new([], []), new([])) } });
    MockedTileMapDrawer testTileMapDrawer = new(1);
    AutoTileDrawer autoTileDrawer = new(testTileMapDrawer, autoTiler);

    // When
    Assertions.AssertAwaitAtMost(100, () => // 100ms is more than enough for 16x16 tiles
      autoTileDrawer.DrawTilesAsync(0, Helpers.GetMockedPositionsToTileIds(positions)));

    // Then
    foreach (var position in positions)
      Assertions.AssertEqual(
        Helpers.TILE_ID, testTileMapDrawer.Data[0][new(position.X, position.Y)].CentreTileId);
  }

  [TestMethod]
  public void DrawTilesAsync_ShouldDrawTiles_WhenMockedDrawerAndWait()
  {
    // Given
    Vector2[] positions = Helpers.GetVector2Rectangle(Vector2.Zero, new(16, 16));

    AutoTiler autoTiler = new(1, new Dictionary<int, TileSearcher>() { { 0, new(new([], []), new([])) } });
    MockedTileMapDrawer testTileMapDrawer = new(1);
    AutoTileDrawer autoTileDrawer = new(testTileMapDrawer, autoTiler);

    // When
    var task = autoTileDrawer.DrawTilesAsync(0, Helpers.GetMockedPositionsToTileIds(positions));
    task.Wait();

    // Then
    foreach (var position in positions)
      Assertions.AssertEqual(
        Helpers.TILE_ID, testTileMapDrawer.Data[0][new(position.X, position.Y)].CentreTileId);
  }
}


