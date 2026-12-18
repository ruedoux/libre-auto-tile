using BenchmarkDotNet.Attributes;
using LibreAutoTile.Tiling.Search;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Benchmark;

[MemoryDiagnoser(displayGenColumns: false)]
public class TileMaskSearcherBenchmark
{
  private const int CACHE_SIZE = 1024;
  private const int UNIQUE_MISS_COUNT = CACHE_SIZE * 4; // more than LRU holds

  [Params(1_000, 10_000)]
  public int TileMaskCount;

  [Params(1_000)]
  public int LookupCount;

  private readonly TileMask missMask = TileMask.GetZero();
  private TileMaskSearcher tileMaskSearcherNoCache = null!;
  private TileMaskSearcher tileMaskSearcherWithCache = null!;
  private TileMask[] items = null!;
  private TileMask[] uniqueItems = null!;

  [GlobalSetup]
  public void GlobalSetup()
  {
    items = Helper.GetRandomTileMasks(TileMaskCount);
    if (items.Contains(missMask))
      throw new InvalidOperationException("Items contain missMask - try changing seed for random");

    uniqueItems = Helper.GetRandomTileMasks(UNIQUE_MISS_COUNT, seed: Helper.ALTERNATE_SEED);
    tileMaskSearcherNoCache = new(items, cacheSize: 0);
    tileMaskSearcherWithCache = new(items, cacheSize: CACHE_SIZE);
  }

  [Benchmark]
  public int FindBestMatch_ExactMaskFastPath()
  {
    int sink = 0;
    for (int i = 0; i < LookupCount; i++)
      sink += tileMaskSearcherNoCache.FindBestMatch(items[i % items.Length]).Bottom;
    return sink;
  }

  [Benchmark]
  public int FindBestMatch_RepeatedMiss_WithCache()
  {
    int sink = 0;
    for (int i = 0; i < LookupCount; i++)
      sink += tileMaskSearcherWithCache.FindBestMatch(missMask).Bottom;
    return sink;
  }

  [Benchmark]
  public int FindBestMatch_RepeatedMiss_NoCache()
  {
    int sink = 0;
    for (int i = 0; i < LookupCount; i++)
      sink += tileMaskSearcherNoCache.FindBestMatch(missMask).Bottom;
    return sink;
  }

  [Benchmark(OperationsPerInvoke = UNIQUE_MISS_COUNT / 1_000)]
  public int FindBestMatch_UniqueMisses_WithCache()
  {
    int sink = 0;
    for (int i = 0; i < uniqueItems.Length; i++)
      sink += tileMaskSearcherWithCache.FindBestMatch(uniqueItems[i]).Bottom;
    return sink;
  }

  [Benchmark(OperationsPerInvoke = UNIQUE_MISS_COUNT / 1_000)]
  public int FindBestMatch_UniqueMisses_NoCache()
  {
    int sink = 0;
    for (int i = 0; i < uniqueItems.Length; i++)
      sink += tileMaskSearcherNoCache.FindBestMatch(uniqueItems[i]).Bottom;
    return sink;
  }
}
