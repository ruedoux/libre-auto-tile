using BenchmarkDotNet.Attributes;
using LibreAutoTile.Configuration;
using LibreAutoTile.Tiling;

namespace LibreAutoTile.Benchmark;

[MemoryDiagnoser(displayGenColumns: false)]
[WarmupCount(4)]
[IterationCount(15)]
public class AutoTilerStateBenchmark
{
  [Params(512)]
  public int TileGridSize;

  private AutoTiler autoTiler = null!;
  private AutoTilerState state = null!;

  [GlobalSetup]
  public void GlobalSetup()
  {
    AutoTileConfiguration configuration = Helper.LoadConfiguration(Helper.TRANSIENT_CONFIGURATION);
    autoTiler = new(1, AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(configuration));
    autoTiler.PlaceTiles(0, Helper.GetRandomChunk(TileGridSize, TileGridSize, minTileId: 0, maxTileId: 2));
    state = autoTiler.SaveState();
  }

  [Benchmark]
  public AutoTilerState SaveState()
    => autoTiler.SaveState();

  [Benchmark]
  public void LoadState()
    => autoTiler.LoadState(state);
}
