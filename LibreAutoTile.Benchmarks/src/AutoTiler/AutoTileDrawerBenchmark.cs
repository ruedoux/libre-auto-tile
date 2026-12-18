using BenchmarkDotNet.Attributes;
using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;

namespace LibreAutoTile.Benchmark;

/// <summary>
/// Path used by bindings.
/// </summary>
[MemoryDiagnoser(displayGenColumns: false)]
[WarmupCount(4)]
[IterationCount(15)]
public class AutoTileDrawerBenchmark
{
  [Params(256)]
  public int TileGridSize;

  private AutoTileDrawer drawer = null!;
  private (Vector2, int)[] positionsWithIds = null!;

  [GlobalSetup]
  public void GlobalSetup()
  {
    AutoTileConfiguration configuration = Helper.LoadConfiguration(Helper.TRANSIENT_CONFIGURATION);
    AutoTiler autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(configuration));
    drawer = new(new ConsumingTileMapDrawer(), autoTiler);
    positionsWithIds = Helper.GetRandomChunk(TileGridSize, TileGridSize, minTileId: 0, maxTileId: 2);
  }

  [IterationSetup]
  public void IterationSetup()
    => drawer.Clear();

  [Benchmark]
  public void DrawTiles()
    => drawer.DrawTiles(0, positionsWithIds);

  private sealed class ConsumingTileMapDrawer : ITileMapDrawer
  {
    public int Sink;

    public void Clear() { }

    public void DrawTiles(int tileLayer, IEnumerable<(Vector2 Position, TileData TileData)> positionsToTileData)
    {
      foreach (var (_, tileData) in positionsToTileData)
        Sink += tileData.CentreTileId;
    }
  }
}
