using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;
using SimpleTest;

namespace LibreAutoTile.Tests.Tiling;


[TestClass]
public class TilingSetTest
{
  [ModuleInitializer] internal static void Register() => SimpleTestRegistry.Add<TilingSetTest>();

  private string jsonString = "";

  [BeforeAll]
  public void BeforeAll()
  {
    jsonString = File.ReadAllText("../resources/configurations/ExampleConfiguration.json");
  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesNotFullSetFilledSquare_WhenMapEmpty()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    // When
    // Then
    VerifyNotFullSetFilledSquare(tilingStateVerifier);
  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesNotFullSetEmptySquare_WhenMapEmpty()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    // When
    // Then
    VerifyNotFullSetEmptySquare(tilingStateVerifier);

  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesFullSetFilledSquare_WhenMapEmpty()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    // When
    // Then
    VerifyFullSetFilledSquare(tilingStateVerifier);
  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesFullSetEmptySquare_WhenMapEmpty()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    // When
    // Then
    VerifyFullSetEmptySquare(tilingStateVerifier);
  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesNotFullSetFilledSquare_WhenOtherTilesPresent()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    // When
    // Then
    for (int x = -10; x < 10; x++)
      for (int y = -10; y < 10; y++)
        autoTiler.PlaceTiles(0, [(new(x, y), 1)]);

    VerifyNotFullSetFilledSquare(tilingStateVerifier);
  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesNotFullSetEmptySquare_WhenOtherTilesPresent()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    // When
    // Then
    for (int x = -10; x < 10; x++)
      for (int y = -10; y < 10; y++)
        autoTiler.PlaceTiles(0, [(new(x, y), 1)]);

    VerifyNotFullSetEmptySquare(tilingStateVerifier);
  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesFullSetFilledSquare_WhenOtherTilesPresent()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    for (int x = -10; x < 10; x++)
      for (int y = -10; y < 10; y++)
        autoTiler.PlaceTiles(0, [(new(x, y), 3)]);

    // When
    // Then
    VerifyFullSetFilledSquare(tilingStateVerifier);
  }

  [TestMethod]
  public void PlaceTile_CorrectlyPlacesFullSetEmptySquare_WhenOtherTilesPresent()
  {
    // Given
    var autoTileConfiguration = AutoTileConfiguration.FromJsonString(jsonString)
      ?? throw new ArgumentException();
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileConfiguration));
    TilingStateVerifier tilingStateVerifier = new(autoTiler, autoTileConfiguration);

    for (int x = -10; x < 10; x++)
      for (int y = -10; y < 10; y++)
        autoTiler.PlaceTiles(0, [(new(x, y), 3)]);

    // When
    // Then
    VerifyFullSetEmptySquare(tilingStateVerifier);
  }

  public static void VerifyNotFullSetFilledSquare(TilingStateVerifier tilingStateVerifier)
  {
    tilingStateVerifier.AddTile(0, Vector2.Zero, new(-1, -1, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.Top, new(-1, -1, -1, -1, -1, 0, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Zero, new(-1, 0, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.Bottom, new(-1, 0, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Zero, new(-1, 0, -1, -1, -1, 0, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.Left, new(-1, -1, -1, 0, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Zero, new(-1, 0, -1, -1, -1, 0, -1, 0));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.Right, new(-1, -1, -1, -1, -1, -1, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.Zero, new(-1, 0, -1, 0, -1, 0, -1, 0));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.TopLeft, new(-1, -1, -1, 0, -1, 0, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Top, new(-1, -1, -1, -1, -1, 0, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.Left, new(-1, 0, -1, 0, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.TopRight, new(-1, -1, -1, -1, -1, 0, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.Top, new(-1, -1, -1, 0, -1, 0, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.Right, new(-1, 0, -1, -1, -1, -1, -1, 0));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.BottomRight, new(-1, 0, -1, -1, -1, -1, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.Bottom, new(-1, 0, -1, 0, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Right, new(-1, 0, -1, -1, -1, 0, -1, 0));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.BottomLeft, new(-1, 0, -1, 0, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Bottom, new(-1, 0, -1, 0, -1, -1, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.Left, new(-1, 0, -1, 0, -1, 0, -1, -1));
    tilingStateVerifier.Verify();
  }

  public static void VerifyNotFullSetEmptySquare(TilingStateVerifier tilingStateVerifier)
  {
    tilingStateVerifier.AddTile(0, Vector2.Left, new(-1, -1, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.TopLeft, new(-1, -1, -1, -1, -1, 0, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Left, new(-1, 0, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.BottomLeft, new(-1, 0, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Left, new(-1, 0, -1, -1, -1, 0, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.Top, new(-1, -1, -1, -1, -1, -1, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.TopLeft, new(-1, -1, -1, 0, -1, 0, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.TopRight, new(-1, -1, -1, -1, -1, -1, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.Top, new(-1, -1, -1, 0, -1, -1, -1, 0));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.Right, new(-1, 0, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.TopRight, new(-1, -1, -1, -1, -1, 0, -1, 0));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.BottomRight, new(-1, 0, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.Right, new(-1, 0, -1, -1, -1, 0, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(0, Vector2.Bottom, new(-1, -1, -1, 0, -1, -1, -1, 0));
    tilingStateVerifier.UpdateTile(0, Vector2.BottomLeft, new(-1, 0, -1, 0, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(0, Vector2.BottomRight, new(-1, 0, -1, -1, -1, -1, -1, 0));
    tilingStateVerifier.Verify();
  }

  public static void VerifyFullSetFilledSquare(TilingStateVerifier tilingStateVerifier)
  {
    tilingStateVerifier.AddTile(2, Vector2.Zero, new(-1, -1, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.Top, new(-1, -1, -1, -1, -1, 2, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(-1, 2, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.Bottom, new(-1, 2, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(-1, 2, -1, -1, -1, 2, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.Left, new(-1, -1, -1, 2, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(-1, 2, -1, -1, -1, 2, -1, 2));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.Right, new(-1, -1, -1, -1, -1, -1, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(-1, 2, -1, 2, -1, 2, -1, 2));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.TopLeft, new(-1, -1, -1, 2, 2, 2, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(2, 2, -1, 2, -1, 2, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Top, new(-1, -1, -1, -1, -1, 2, 2, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Left, new(-1, 2, 2, 2, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.TopRight, new(-1, -1, -1, -1, -1, 2, 2, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(2, 2, 2, 2, -1, 2, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Top, new(-1, -1, -1, 2, 2, 2, 2, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Right, new(2, 2, -1, -1, -1, -1, -1, 2));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.BottomRight, new(2, 2, -1, -1, -1, -1, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(2, 2, 2, 2, 2, 2, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Bottom, new(-1, 2, 2, 2, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Right, new(2, 2, -1, -1, -1, 2, 2, 2));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.BottomLeft, new(-1, 2, 2, 2, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Zero, new(2, 2, 2, 2, 2, 2, 2, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Bottom, new(2, 2, 2, 2, -1, -1, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Left, new(-1, 2, 2, 2, 2, 2, -1, -1));
    tilingStateVerifier.Verify();
  }

  public static void VerifyFullSetEmptySquare(TilingStateVerifier tilingStateVerifier)
  {
    tilingStateVerifier.AddTile(2, Vector2.Top, new(-1, -1, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.Bottom, new(-1, -1, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.Left, new(-1, -1, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.Right, new(-1, -1, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.TopLeft, new(-1, -1, -1, 2, -1, 2, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Top, new(-1, -1, -1, -1, -1, -1, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Left, new(-1, 2, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.TopRight, new(-1, -1, -1, -1, -1, 2, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Top, new(-1, -1, -1, 2, -1, -1, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Right, new(-1, 2, -1, -1, -1, -1, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.BottomRight, new(-1, 2, -1, -1, -1, -1, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Bottom, new(-1, -1, -1, 2, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Right, new(-1, 2, -1, -1, -1, 2, -1, -1));
    tilingStateVerifier.Verify();

    tilingStateVerifier.AddTile(2, Vector2.BottomLeft, new(-1, 2, -1, 2, -1, -1, -1, -1));
    tilingStateVerifier.UpdateTile(2, Vector2.Bottom, new(-1, -1, -1, 2, -1, -1, -1, 2));
    tilingStateVerifier.UpdateTile(2, Vector2.Left, new(-1, 2, -1, -1, -1, 2, -1, -1));
    tilingStateVerifier.Verify();
  }
}
