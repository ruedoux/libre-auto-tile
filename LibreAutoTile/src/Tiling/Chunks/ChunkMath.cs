using LibreAutoTile.Configuration.Models;
using BitOperations = System.Numerics.BitOperations;

namespace LibreAutoTile.Tiling.Chunks;

/// <summary>
/// Conversions between world positions, chunk keys and indexes inside a chunk.
/// Chunk size must be a power of two: dividing by it is then a right shift by
/// chunkPower  log2(chunkSize)) and the remainder is a bitwise AND with
/// chunkSize - 1. Unlike / and %, both stay correct for negative
/// coordinates (-1 maps to the last cell of chunk -1, not to chunk 0)
/// </summary>
internal static class ChunkMath
{
  public static bool IsPowerOfTwo(int value)
    => value > 0 && (value & (value - 1)) == 0;

  public static int GetChunkPower(int chunkSize)
    => BitOperations.Log2((uint)chunkSize);

  /// <summary>Chunk coordinate containing a world coordinate (floor division by chunk size)</summary>
  public static int ToChunkCoordinate(int worldCoordinate, int chunkPower)
    => worldCoordinate >> chunkPower;

  /// <summary>Coordinate inside the chunk, in [0, chunkSize).</summary>
  public static int ToLocalCoordinate(int worldCoordinate, int chunkPower)
    => worldCoordinate & ((1 << chunkPower) - 1);

  /// <summary>World coordinate of the first cell of a chunk.</summary>
  public static int ToChunkOrigin(int chunkCoordinate, int chunkPower)
    => chunkCoordinate << chunkPower;

  public static long PackChunkKey(int chunkX, int chunkY)
    => ((long)(uint)chunkY << 32) | (uint)chunkX;

  public static (int ChunkX, int ChunkY) UnpackChunkKey(long chunkKey)
    => ((int)chunkKey, (int)(chunkKey >> 32));

  public static long GetChunkKey(Vector2 position, int chunkPower)
    => PackChunkKey(
      ToChunkCoordinate(position.X, chunkPower),
      ToChunkCoordinate(position.Y, chunkPower));

  /// <summary>Row-major index of a position inside its chunk: localY * chunkSize + localX.</summary>
  public static int GetLocalIndex(Vector2 position, int chunkPower)
    => (ToLocalCoordinate(position.Y, chunkPower) << chunkPower) + ToLocalCoordinate(position.X, chunkPower);

  /// <summary>Inverse of <see cref="GetChunkKey"/> + <see cref="GetLocalIndex"/>.</summary>
  public static Vector2 ToWorldPosition(long chunkKey, int localIndex, int chunkPower)
  {
    var (chunkX, chunkY) = UnpackChunkKey(chunkKey);
    int localX = ToLocalCoordinate(localIndex, chunkPower);
    int localY = localIndex >> chunkPower;
    return new(ToChunkOrigin(chunkX, chunkPower) + localX, ToChunkOrigin(chunkY, chunkPower) + localY);
  }
}
