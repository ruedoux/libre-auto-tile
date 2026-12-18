using BenchmarkDotNet.Attributes;
using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;

namespace LibreAutoTile.Benchmark;

/// <summary>
/// Bulk placement of a full random grid into an empty map
/// </summary>
[MemoryDiagnoser(displayGenColumns: false)]
[WarmupCount(4)]
[IterationCount(15)]
public class AutoTilerBenchmark
{
  [Params(Helper.TRANSIENT_CONFIGURATION, Helper.FOUR_TILE_CONFIGURATION)]
  public string Configuration = null!;

  [Params(256, 512)]
  public int TileGridSize;

  private (Vector2, int)[] positionsWithIds = null!;
  private AutoTiler autoTilerNoCache = null!;
  private AutoTiler autoTilerWithCache = null!;

  [GlobalSetup]
  public void GlobalSetup()
  {
    AutoTileConfiguration configuration = Helper.LoadConfiguration(Configuration);
    positionsWithIds = Helper.GetRandomChunk(
      TileGridSize, TileGridSize, minTileId: 0, maxTileId: configuration.TileDefinitions.Count);

    autoTilerNoCache = new(
      1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(configuration, 0));
    autoTilerWithCache = new(
      1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(configuration, 1024));
  }

  [IterationSetup]
  public void IterationSetup()
  {
    autoTilerNoCache.Clear();
    autoTilerWithCache.Clear();
  }

  [Benchmark]
  public void PlaceTiles_NoCache()
    => autoTilerNoCache.PlaceTiles(0, positionsWithIds);

  [Benchmark]
  public void PlaceTiles_WithCache()
    => autoTilerWithCache.PlaceTiles(0, positionsWithIds);
}
