using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Benchmark;

internal static class Helper
{
  public const int DEFAULT_SEED = 1729;
  public const int ALTERNATE_SEED = 4104;

  public const string TRANSIENT_CONFIGURATION = "ExampleConfigurationTransient.json";
  public const string FOUR_TILE_CONFIGURATION = "ExampleConfiguration.json";

  public static AutoTileConfiguration LoadConfiguration(string fileName)
    => AutoTileConfiguration.LoadFromFile(
      Path.Combine(AppContext.BaseDirectory, "resources/configurations", fileName));

  public static TileMask[] GetRandomTileMasks(
    int n, int minTileId = -1, int maxTileId = 1000, int seed = DEFAULT_SEED)
  {
    TileMask[] items = new TileMask[n];
    Random random = new(seed);
    for (int i = 0; i < n; i++)
    {
      TileMask tileMask = new(
        random.Next(minTileId, maxTileId),
        random.Next(minTileId, maxTileId),
        random.Next(minTileId, maxTileId),
        random.Next(minTileId, maxTileId),
        random.Next(minTileId, maxTileId),
        random.Next(minTileId, maxTileId),
        random.Next(minTileId, maxTileId),
        random.Next(minTileId, maxTileId)
      );
      items[i] = tileMask;
    }

    return items;
  }

  public static (Vector2 Position, int TileId)[] GetRandomChunk(
    int xRange, int yRange, int minTileId = -1, int maxTileId = 1000, int seed = DEFAULT_SEED)
  {
    Random random = new(seed);
    List<(Vector2, int)> positionsWithIds = [];
    for (int x = 0; x < xRange; x++)
      for (int y = 0; y < yRange; y++)
        positionsWithIds.Add(new(new(x, y), random.Next(minTileId, maxTileId)));

    return [.. positionsWithIds];
  }

  public static (Vector2 Position, int TileId)[][] GetRandomBrushStrokes(
    int strokeCount, int brushSide, int gridSize, int tileIdCount, double eraseRatio = 0, int seed = ALTERNATE_SEED)
  {
    Random random = new(seed);
    var strokes = new (Vector2, int)[strokeCount][];
    for (int s = 0; s < strokeCount; s++)
    {
      int originX = random.Next(0, gridSize - brushSide);
      int originY = random.Next(0, gridSize - brushSide);
      int tileId = random.Next(0, tileIdCount);

      if (eraseRatio > 0 && random.NextDouble() < eraseRatio) tileId = -1;

      var stroke = new (Vector2, int)[brushSide * brushSide];
      for (int y = 0; y < brushSide; y++)
        for (int x = 0; x < brushSide; x++)
          stroke[y * brushSide + x] = (new(originX + x, originY + y), tileId);
      strokes[s] = stroke;
    }
    return strokes;
  }
}
