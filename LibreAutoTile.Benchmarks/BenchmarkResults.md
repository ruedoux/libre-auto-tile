## LibreAutoTile.Benchmark.AutoTilerChunkBenchmark-20261218-194123

```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 12 (bookworm)
AMD Ryzen 7 7800X3D 2.98GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  InvocationCount=1  IterationCount=15  
LaunchCount=1  UnrollFactor=1  WarmupCount=4  

```
| Method     | TileGridSize | StorageChunkSize | ChunkPoolCapacity | Mean     | Median   | Allocated   |
|----------- |------------- |----------------- |------------------ |---------:|---------:|------------:|
| **PlaceTiles** | **256**          | **32**               | **0**                 | **13.50 ms** | **13.59 ms** |   **4622.9 KB** |
| **PlaceTiles** | **256**          | **32**               | **64**                | **13.22 ms** | **10.49 ms** |    **525.4 KB** |
| **PlaceTiles** | **256**          | **64**               | **0**                 | **19.52 ms** | **11.74 ms** |  **4618.02 KB** |
| **PlaceTiles** | **256**          | **64**               | **64**                | **18.71 ms** | **10.43 ms** |   **520.05 KB** |
| **PlaceTiles** | **256**          | **128**              | **0**                 | **12.04 ms** | **11.18 ms** |  **4617.77 KB** |
| **PlaceTiles** | **256**          | **128**              | **64**                | **12.14 ms** | **10.01 ms** |   **520.05 KB** |
| **PlaceTiles** | **512**          | **32**               | **0**                 | **48.08 ms** | **47.03 ms** | **18492.65 KB** |
| **PlaceTiles** | **512**          | **32**               | **64**                | **47.84 ms** | **46.84 ms** | **14395.15 KB** |
| **PlaceTiles** | **512**          | **64**               | **0**                 | **47.24 ms** | **46.48 ms** | **18469.92 KB** |
| **PlaceTiles** | **512**          | **64**               | **64**                | **43.13 ms** | **43.11 ms** |   **2082.9 KB** |
| **PlaceTiles** | **512**          | **128**              | **0**                 | **45.37 ms** | **45.52 ms** | **18450.05 KB** |
| **PlaceTiles** | **512**          | **128**              | **64**                | **40.27 ms** | **40.24 ms** |  **2064.05 KB** |


## LibreAutoTile.Benchmark.AutoTilerIncrementalBenchmark-20261218-194137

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
| **PaintStrokes** | **Examp(...).json [25]** | **1**         | **0**          | **0.0049 ms** |      **96 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **1**         | **0.5**        | **0.0047 ms** |      **96 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **4**         | **0**          | **0.0147 ms** |     **309 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **4**         | **0.5**        | **0.0141 ms** |     **310 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **8**         | **0**          | **0.0274 ms** |     **793 B** |
| **PaintStrokes** | **Examp(...).json [25]** | **8**         | **0.5**        | **0.0261 ms** |     **795 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **1**         | **0**          | **0.0013 ms** |      **96 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **1**         | **0.5**        | **0.0016 ms** |      **96 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **4**         | **0**          | **0.0049 ms** |     **307 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **4**         | **0.5**        | **0.0053 ms** |     **308 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **8**         | **0**          | **0.0127 ms** |     **761 B** |
| **PaintStrokes** | **Examp(...).json [34]** | **8**         | **0.5**        | **0.0124 ms** |     **783 B** |


