using BenchmarkDotNet.Attributes;
using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;

namespace LibreAutoTile.Benchmark;

/// <summary>
/// Editor workload: many small brush strokes painted onto an already populated map
/// </summary>
[MemoryDiagnoser(displayGenColumns: false)]
public class AutoTilerIncrementalBenchmark
{
  private const int GRID_SIZE = 512;
  private const int STROKE_COUNT = 1_000;

  [Params(Helper.TRANSIENT_CONFIGURATION, Helper.FOUR_TILE_CONFIGURATION)]
  public string Configuration = null!;

  [Params(1, 4, 8)]
  public int BrushSide;

  [Params(0, 0.5)]
  public double EraseRatio;

  private AutoTiler autoTiler = null!;
  private (Vector2, int)[][] strokes = null!;
  private (Vector2, int)[][] alternateStrokes = null!;
  private int invocation;

  [GlobalSetup]
  public void GlobalSetup()
  {
    AutoTileConfiguration configuration = Helper.LoadConfiguration(Configuration);
    int tileIdCount = configuration.TileDefinitions.Count;
    autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(configuration));
    autoTiler.PlaceTiles(0, Helper.GetRandomChunk(GRID_SIZE, GRID_SIZE, minTileId: 0, maxTileId: tileIdCount));
    strokes = Helper.GetRandomBrushStrokes(STROKE_COUNT, BrushSide, GRID_SIZE, tileIdCount, EraseRatio);
    alternateStrokes = GetAlternateStrokes(strokes, tileIdCount, EraseRatio);
  }

  [Benchmark(OperationsPerInvoke = STROKE_COUNT)]
  public int PaintStrokes()
  {
    // Alternate stroke sets so replayed strokes always change the map (unchanged tiles are skipped)
    var isEven = (invocation++ & 1) == 0;
    var currentStrokes = isEven ? strokes : alternateStrokes;
    int sink = 0;
    for (int i = 0; i < currentStrokes.Length; i++)
      sink += autoTiler.PlaceTiles(0, currentStrokes[i]).Count;
    return sink;
  }

  // Simply mix tileIds for strokes
  private static (Vector2, int)[][] GetAlternateStrokes(
    (Vector2, int)[][] strokes, int tileIdCount, double eraseRatio)
  {
    Random random = new(Helper.DEFAULT_SEED);
    var alternate = new (Vector2, int)[strokes.Length][];
    for (int i = 0; i < strokes.Length; i++)
    {
      int tileId = strokes[i][0].Item2;
      int alternateTileId = tileId < 0
        ? random.Next(0, tileIdCount)
        : eraseRatio > 0 && random.NextDouble() < eraseRatio
          ? -1
          : (tileId + 1 + random.Next(0, tileIdCount - 1)) % tileIdCount;
      alternate[i] = [.. strokes[i].Select(t => (t.Item1, alternateTileId))];
    }
    return alternate;
  }
}
