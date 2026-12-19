## LibreAutoTile.Benchmark.AutoTileDrawerBenchmark-20261218-224551

```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 12 (bookworm)
AMD Ryzen 7 7800X3D 2.98GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  InvocationCount=1  IterationCount=15  
LaunchCount=1  UnrollFactor=1  WarmupCount=4  
Error=11.96 ms  StdDev=11.18 ms  

```
| Method    | TileGridSize | Mean     | Median   | Allocated |
|---------- |------------- |---------:|---------:|----------:|
| DrawTiles | 256          | 19.17 ms | 11.44 ms |   5.35 MB |


## LibreAutoTile.Benchmark.AutoTilerBenchmark-20261218-224552

```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 12 (bookworm)
AMD Ryzen 7 7800X3D 2.98GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  InvocationCount=1  IterationCount=15  
LaunchCount=1  UnrollFactor=1  WarmupCount=4  

```
| Method               | Configuration        | TileGridSize | Mean      | Allocated   |
|--------------------- |--------------------- |------------- |----------:|------------:|
| **PlaceTiles_NoCache**   | **Examp(...).json [25]** | **256**          |  **28.14 ms** |   **520.05 KB** |
| PlaceTiles_WithCache | Examp(...).json [25] | 256          |  28.80 ms |  4048.44 KB |
| **PlaceTiles_NoCache**   | **Examp(...).json [25]** | **512**          | **113.73 ms** |  **2064.05 KB** |
| PlaceTiles_WithCache | Examp(...).json [25] | 512          | 116.75 ms | 16176.55 KB |
| **PlaceTiles_NoCache**   | **Examp(...).json [34]** | **256**          |  **21.30 ms** |   **520.05 KB** |
| PlaceTiles_WithCache | Examp(...).json [34] | 256          |  11.32 ms |   802.35 KB |
| **PlaceTiles_NoCache**   | **Examp(...).json [34]** | **512**          |  **87.89 ms** |  **2064.05 KB** |
| PlaceTiles_WithCache | Examp(...).json [34] | 512          |  39.22 ms |  3170.55 KB |


## LibreAutoTile.Benchmark.AutoTilerChunkBenchmark-20261218-224606

```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 12 (bookworm)
AMD Ryzen 7 7800X3D 2.98GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  InvocationCount=1  IterationCount=15  
LaunchCount=1  UnrollFactor=1  WarmupCount=4  

```
| Method     | TileGridSize | StorageChunkSize | ChunkPoolCapacity | Mean     | Median    | Allocated   |
|----------- |------------- |----------------- |------------------ |---------:|----------:|------------:|
| **PlaceTiles** | **256**          | **32**               | **0**                 | **26.98 ms** | **11.725 ms** |  **4904.05 KB** |
| **PlaceTiles** | **256**          | **32**               | **64**                | **20.35 ms** | **10.494 ms** |   **806.55 KB** |
| **PlaceTiles** | **256**          | **64**               | **0**                 | **11.39 ms** | **10.905 ms** |  **4901.14 KB** |
| **PlaceTiles** | **256**          | **64**               | **64**                | **10.53 ms** | **10.085 ms** |   **803.17 KB** |
| **PlaceTiles** | **256**          | **128**              | **0**                 | **12.49 ms** | **10.952 ms** |  **4902.77 KB** |
| **PlaceTiles** | **256**          | **128**              | **64**                | **11.18 ms** |  **9.557 ms** |   **802.35 KB** |
| **PlaceTiles** | **512**          | **32**               | **0**                 | **46.41 ms** | **45.298 ms** | **19600.23 KB** |
| **PlaceTiles** | **512**          | **32**               | **64**                | **45.28 ms** | **45.289 ms** | **15502.73 KB** |
| **PlaceTiles** | **512**          | **64**               | **0**                 | **43.85 ms** | **43.835 ms** | **19577.43 KB** |
| **PlaceTiles** | **512**          | **64**               | **64**                | **40.85 ms** | **40.476 ms** |  **3190.43 KB** |
| **PlaceTiles** | **512**          | **128**              | **0**                 | **42.61 ms** | **42.580 ms** | **19556.54 KB** |
| **PlaceTiles** | **512**          | **128**              | **64**                | **38.57 ms** | **38.551 ms** |  **3170.55 KB** |


## LibreAutoTile.Benchmark.AutoTilerConcurrentBenchmark-20261218-224620

```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 12 (bookworm)
AMD Ryzen 7 7800X3D 2.98GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  InvocationCount=1  IterationCount=15  
LaunchCount=1  UnrollFactor=1  WarmupCount=4  

```
| Method                                | LayerCount | TileGridSize | Mean      | Allocated |
|-------------------------------------- |----------- |------------- |----------:|----------:|
| **PlaceTiles_DifferentLayers_Sequential** | **4**          | **256**          |  **70.67 ms** |   **9.82 MB** |
| PlaceTiles_DifferentLayers_Parallel   | 4          | 256          |  19.15 ms |   8.67 MB |
| **PlaceTiles_DifferentLayers_Sequential** | **8**          | **256**          | **143.67 ms** |  **19.65 MB** |
| PlaceTiles_DifferentLayers_Parallel   | 8          | 256          |  24.57 ms |  16.96 MB |


## LibreAutoTile.Benchmark.AutoTilerIncrementalBenchmark-20261218-224629

```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 12 (bookworm)
AMD Ryzen 7 7800X3D 2.98GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method       | Configuration        | BrushSide | EraseRatio | Mean      | Allocated |
|------------- |--------------------- |---------- |----------- |----------:|----------:|
| **PaintStrokes** | **Examp(...).json [25]** | **1**         | **0**          | **0.0040 ms** |     **584 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **1**         | **0.5**        | **0.0039 ms** |     **567 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **4**         | **0**          | **0.0125 ms** |    **1732 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **4**         | **0.5**        | **0.0117 ms** |    **1639 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **8**         | **0**          | **0.0252 ms** |    **2953 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **8**         | **0.5**        | **0.0220 ms** |    **2840 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **1**         | **0**          | **0.0012 ms** |     **136 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **1**         | **0.5**        | **0.0017 ms** |     **225 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **4**         | **0**          | **0.0041 ms** |     **411 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **4**         | **0.5**        | **0.0051 ms** |     **614 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **8**         | **0**          | **0.0112 ms** |     **925 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **8**         | **0.5**        | **0.0110 ms** |    **1194 B** |


## LibreAutoTile.Benchmark.AutoTilerStateBenchmark-20261218-224800

```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 12 (bookworm)
AMD Ryzen 7 7800X3D 2.98GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=15  LaunchCount=1  
WarmupCount=4  

```
| Method    | TileGridSize | Mean     | Allocated |
|---------- |------------- |---------:|----------:|
| SaveState | 512          | 97.54 ms |  36.34 MB |
| LoadState | 512          | 52.43 ms |   11.1 MB |


