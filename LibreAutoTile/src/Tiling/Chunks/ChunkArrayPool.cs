namespace LibreAutoTile.Tiling.Chunks;

internal sealed class ChunkArrayPool<T>
{
  private readonly Stack<T[]> arrays = new();
  private readonly int arrayLength;
  private readonly int capacity;
  private readonly T emptyValue;

  public ChunkArrayPool(int arrayLength, int capacity, T emptyValue)
  {
    if (capacity < 0)
      throw new ArgumentOutOfRangeException(nameof(capacity), "Pool capacity cannot be negative.");

    this.arrayLength = arrayLength;
    this.capacity = capacity;
    this.emptyValue = emptyValue;
  }

  /// <summary>Takes an array from the pool, or creates a new one if the pool is empty.</summary>
  public T[] Rent()
  {
    if (arrays.Count > 0)
      return arrays.Pop();

    var array = new T[arrayLength];
    Array.Fill(array, emptyValue);
    return array;
  }

  /// <summary>
  /// Gives an array back for reuse, filling it with the empty value unless <paramref name="alreadyCleared"/>.
  /// Dropped if the pool is full.
  /// </summary>
  public void Return(T[] array, bool alreadyCleared = false)
  {
    if (arrays.Count >= capacity)
      return;

    if (!alreadyCleared)
      Array.Fill(array, emptyValue);
    arrays.Push(array);
  }
}
