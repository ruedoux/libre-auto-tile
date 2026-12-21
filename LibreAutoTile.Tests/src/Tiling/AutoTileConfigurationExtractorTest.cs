using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;
using SimpleTest;

namespace LibreAutoTile.Tests.Tiling;

[TestClass]
public class AutoTileConfigurationExtractorTest
{
  [ModuleInitializer] internal static void Register() => SimpleTestRegistry.Add<AutoTileConfigurationExtractorTest>();

  [TestMethod]
  public void GetImageFileNameToAtlasPositions_CollectsAllAtlasPositions_WhenMultipleDefinitions()
  {
    // Given
    TileMaskDefinition tileMaskDefinition = TileMaskDefinition.Construct(new()
    {
      { new Vector3(1, 2, 0), [TileMaskData.Construct([0, 0, 0, 0, 0, 0, 0, 0], 1)] },
      { new Vector3(3, 4, 1), [TileMaskData.Construct([0, 0, 0, 0, 0, 0, 0, 0], 1)] },
    });
    AutoTileConfiguration config = AutoTileConfiguration.Construct("", 32, new()
    {
      { 0, TileDefinition.Construct(new() { { "a.png", tileMaskDefinition } }) },
    });

    // When
    var result = AutoTileConfigurationExtractor.GetImageFileNameToAtlasPositions(config);

    // Then
    Assertions.AssertTrue(result.TryGetValue("a.png", out var positions));
    Assertions.AssertEqual(2, positions!.Count);
    Assertions.AssertTrue(positions.Contains(new Vector3(1, 2, 0)));
    Assertions.AssertTrue(positions.Contains(new Vector3(3, 4, 1)));
  }

  [TestMethod]
  public void GetSortedItems_ReturnsItemsSortedByImageThenAtlasPosition()
  {
    // Given
    TileMaskData firstMask = TileMaskData.Construct([1, 1, 1, 1, 1, 1, 1, 1], 1);
    TileMaskData secondMask = TileMaskData.Construct([0, 0, 0, 0, 0, 0, 0, 0], 1);
    TileMaskDefinition tileMaskDefinition = TileMaskDefinition.Construct(new()
    {
      { new Vector3(0, 1, 0), [firstMask] },
      { new Vector3(1, 0, 1), [firstMask] },
      { new Vector3(1, 0, 0), [firstMask, secondMask] },
      { new Vector3(0, 0, 0), [firstMask] },
    });
    TileDefinition tileDefinition = TileDefinition.Construct(new()
    {
      { "b.png", tileMaskDefinition },
      { "a.png", tileMaskDefinition },
    });

    // When
    var items = AutoTileConfigurationExtractor.GetSortedItems(tileDefinition);

    // Then
    string[] expected = [
      "a.png (0,0,0) [1,1,1,1,1,1,1,1]",
      "a.png (1,0,0) [1,1,1,1,1,1,1,1]",
      "a.png (1,0,0) [0,0,0,0,0,0,0,0]",
      "a.png (1,0,1) [1,1,1,1,1,1,1,1]",
      "a.png (0,1,0) [1,1,1,1,1,1,1,1]",
    ];
    string[] actual = [.. items.Select(static item =>
      $"{item.TileAtlas.ImageFileName} {item.TileAtlas.Position} {item.TileMask}")];
    Assertions.AssertEqual(10, actual.Length);
    for (int i = 0; i < expected.Length; i++)
    {
      Assertions.AssertEqual(expected[i], actual[i]);
      Assertions.AssertEqual(expected[i].Replace("a.png", "b.png"), actual[i + expected.Length]);
    }
  }
}
