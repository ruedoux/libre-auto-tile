using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;
using LibreAutoTile.Tiling.Search;
using LibreAutoTile.Tiling.Search.Models;
using SimpleTest;

namespace LibreAutoTile.Tests.Tiling;


[TestClass]
public class AutoTilerStateTest
{
  [ModuleInitializer] internal static void Register() => SimpleTestRegistry.Add<AutoTilerStateTest>();

  [TestMethod]
  public void SaveState_LoadState_RoundTrip_RestoresTileIds()
  {
    // Given
    AutoTiler autoTiler = new(2, BuildSingleTileSearchers(0, 1));
    autoTiler.PlaceTiles(0, [(new Vector2(0, 0), 0), (new Vector2(1, 0), 0)]);
    autoTiler.PlaceTiles(1, [(new Vector2(5, 5), 1)]);

    // When
    var state = autoTiler.SaveState();
    AutoTiler restored = new(2, BuildSingleTileSearchers(0, 1));
    restored.LoadState(state);

    // Then
    Assertions.AssertEqual(0, restored.GetTile(0, new Vector2(0, 0)).CentreTileId);
    Assertions.AssertEqual(0, restored.GetTile(0, new Vector2(1, 0)).CentreTileId);
    Assertions.AssertEqual(1, restored.GetTile(1, new Vector2(5, 5)).CentreTileId);
    Assertions.AssertTrue(restored.GetTile(0, new Vector2(2, 0)).IsEmpty());
  }

  [TestMethod]
  public void State_JsonRoundTrip_RestoresTileIds()
  {
    // Given
    AutoTiler autoTiler = new(1, BuildSingleTileSearchers(0));
    autoTiler.PlaceTiles(0, [(new Vector2(3, 4), 0), (new Vector2(-1, 2), 0)]);

    // When
    var state = autoTiler.SaveState();
    var restored = AutoTilerState.FromJsonString(state.ToJsonString())
      ?? throw new ArgumentException("Deserialization failed");

    // Then
    Assertions.AssertEqual(state.Layers.Length, restored.Layers.Length);
    Assertions.AssertEqual(state.Layers[0].Count, restored.Layers[0].Count);
    foreach (var (position, tileId) in state.Layers[0])
      Assertions.AssertEqual(tileId, restored.Layers[0][position]);
  }

  [TestMethod]
  public void State_SaveToFile_LoadFromFile_RoundTrip_RestoresTileIds()
  {
    // Given
    AutoTiler autoTiler = new(1, BuildSingleTileSearchers(0));
    autoTiler.PlaceTiles(0, [(new Vector2(0, 0), 0), (new Vector2(2, 2), 0)]);

    using var directory = new SimpleTestDirectory();
    string filePath = Path.Combine(directory.DirectoryInfo.FullName, "state.json");

    // When
    autoTiler.SaveState().SaveToFile(filePath);
    var state = AutoTilerState.LoadFromFile(filePath);

    AutoTiler restored = new(1, BuildSingleTileSearchers(0));
    restored.LoadState(state);

    // Then
    Assertions.AssertEqual(0, restored.GetTile(0, new Vector2(0, 0)).CentreTileId);
    Assertions.AssertEqual(0, restored.GetTile(0, new Vector2(2, 2)).CentreTileId);
  }

  [TestMethod]
  public void LoadState_ReplacesExistingTiles()
  {
    // Given
    AutoTiler autoTiler = new(1, BuildSingleTileSearchers(0));
    autoTiler.PlaceTiles(0, [(new Vector2(0, 0), 0)]);

    AutoTiler other = new(1, BuildSingleTileSearchers(0));
    other.PlaceTiles(0, [(new Vector2(9, 9), 0)]);

    // When
    autoTiler.LoadState(other.SaveState());

    // Then
    Assertions.AssertTrue(autoTiler.GetTile(0, new Vector2(0, 0)).IsEmpty());
    Assertions.AssertEqual(0, autoTiler.GetTile(0, new Vector2(9, 9)).CentreTileId);
  }

  [TestMethod]
  public void LoadState_DropsUnknownTileIds()
  {
    // Given
    AutoTiler autoTiler = new(1, BuildSingleTileSearchers(0));
    var state = AutoTilerState.Construct([
      new Dictionary<Vector2, int>
      {
        [new Vector2(0, 0)] = 0,
        [new Vector2(1, 0)] = 99,
      }
    ]);

    // When
    autoTiler.LoadState(state);

    // Then
    Assertions.AssertEqual(0, autoTiler.GetTile(0, new Vector2(0, 0)).CentreTileId);
    Assertions.AssertTrue(autoTiler.GetTile(0, new Vector2(1, 0)).IsEmpty());
  }

  [TestMethod]
  public void LoadState_IgnoresExtraLayers()
  {
    // Given
    var state = AutoTilerState.Construct([
      new Dictionary<Vector2, int> { [new Vector2(0, 0)] = 0 },
      new Dictionary<Vector2, int> { [new Vector2(1, 1)] = 0 },
      new Dictionary<Vector2, int> { [new Vector2(2, 2)] = 0 },
    ]);

    AutoTiler autoTiler = new(2, BuildSingleTileSearchers(0));

    // When
    autoTiler.LoadState(state);

    // Then
    Assertions.AssertEqual(0, autoTiler.GetTile(0, new Vector2(0, 0)).CentreTileId);
    Assertions.AssertEqual(0, autoTiler.GetTile(1, new Vector2(1, 1)).CentreTileId);
  }

  [TestMethod]
  public void LoadState_LeavesMissingLayersEmpty()
  {
    // Given
    var state = AutoTilerState.Construct([
      new Dictionary<Vector2, int> { [new Vector2(0, 0)] = 0 },
    ]);

    AutoTiler autoTiler = new(2, BuildSingleTileSearchers(0));

    // When
    autoTiler.LoadState(state);

    // Then
    Assertions.AssertEqual(0, autoTiler.GetTile(0, new Vector2(0, 0)).CentreTileId);
    Assertions.AssertEqual(0, autoTiler.GetAllPositions(1).Length);
  }

  [TestMethod]
  public void LoadState_RecomputesAtlas_FromCurrentConfiguration()
  {
    // Given
    AutoTiler source = new(1, BuildSearcherWithAtlas(0, new TileAtlas(new(0, 0, 0), "a.png")));
    source.PlaceTiles(0, [(new Vector2(0, 0), 0)]);

    AutoTiler target = new(1, BuildSearcherWithAtlas(0, new TileAtlas(new(0, 0, 0), "b.png")));

    // When
    target.LoadState(source.SaveState());

    // Then
    Assertions.AssertEqual("b.png", target.GetTile(0, new Vector2(0, 0)).TileAtlas.ImageFileName);
  }

  [TestMethod]
  public void LoadState_OnDrawer_ClearsAndRedrawsTiles()
  {
    // Given
    AutoTiler source = new(1, BuildSingleTileSearchers(0));
    source.PlaceTiles(0, [(new Vector2(0, 0), 0), (new Vector2(1, 0), 0)]);
    var state = source.SaveState();

    AutoTiler autoTiler = new(1, BuildSingleTileSearchers(0));
    MockedTileMapDrawer drawer = new(1);
    AutoTileDrawer autoTileDrawer = new(drawer, autoTiler);

    // When
    autoTileDrawer.LoadState(state);

    // Then
    Assertions.AssertEqual(0, drawer.Data[0][new Vector2(0, 0)].CentreTileId);
    Assertions.AssertEqual(0, drawer.Data[0][new Vector2(1, 0)].CentreTileId);
  }

  private static Dictionary<int, TileSearcher> BuildSingleTileSearchers(params int[] tileIds)
  {
    Dictionary<int, TileSearcher> searchers = [];
    foreach (var tileId in tileIds)
      searchers[tileId] = new(new([], []), new([]));
    return searchers;
  }

  private static Dictionary<int, TileSearcher> BuildSearcherWithAtlas(int tileId, TileAtlas atlas)
  {
    (TileMask, TileAtlas)[] pairs = [(TileMask.GetMinusOne(), atlas)];
    return new Dictionary<int, TileSearcher>
    {
      { tileId, new(new(pairs.Select(pair => pair.Item1), []), new(pairs)) }
    };
  }
}
