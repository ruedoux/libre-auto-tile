using BenchmarkDotNet.Attributes;
using LibreAutoTile.Tiling.Search;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Benchmark;

[MemoryDiagnoser(displayGenColumns: false)]
public class TileMaskSearcherConcurrentBenchmark
{
  private const int LOOKUP_COUNT = 100_000;

  [Params(1_000)]
  public int TileMaskCount;

  [Params(0, 1024)]
  public int CacheSize;

  [Params(1, 4, 8)]
  public int WorkerCount;

  private TileMaskSearcher tileMaskSearcher = null!;
  private TileMask[] targets = null!;

  [GlobalSetup]
  public void GlobalSetup()
  {
    tileMaskSearcher = new(Helper.GetRandomTileMasks(TileMaskCount, maxTileId: 3), cacheSize: CacheSize);
    targets = Helper.GetRandomTileMasks(LOOKUP_COUNT, maxTileId: 3, seed: Helper.ALTERNATE_SEED);
  }

  [Benchmark]
  public long FindBestMatch()
  {
    long total = 0;
    int perWorker = Math.DivRem(LOOKUP_COUNT, WorkerCount, out int remainder);
    Parallel.For(
      0,
      WorkerCount,
      new ParallelOptions { MaxDegreeOfParallelism = WorkerCount },
      () => 0L,
      (workerIndex, _, local) =>
      {
        int start = workerIndex * perWorker + Math.Min(workerIndex, remainder);
        int count = perWorker + (workerIndex < remainder ? 1 : 0);
        return local + ComputeRangeSum(start, count);
      },
      local => Interlocked.Add(ref total, local));

    return total;
  }

  private long ComputeRangeSum(int start, int count)
  {
    long sink = 0;
    for (int i = start; i < start + count; i++)
      sink += tileMaskSearcher.FindBestMatch(targets[i]).Bottom;
    return sink;
  }
}
