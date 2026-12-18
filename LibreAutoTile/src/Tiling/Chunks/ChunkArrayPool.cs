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
  /// Gives an array back to the pool to be reused.
  /// Its filled with an empty value unless you pass <paramref name="alreadyCleared"/> = true
  /// when the caller knows every element is already empty, to skip that work.
  /// If the pool is full the array is not kept and is left to the garbage collector.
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
