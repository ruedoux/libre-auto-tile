using SimpleTest;
using LibreAutoTile.Tiling.Search;
using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Tests.Tiling.Search;

[TestClass]
public class TileMaskCacheTest
{
  [ModuleInitializer] internal static void Register() => SimpleTestRegistry.Add<TileMaskCacheTest>();

  [TestMethod]
  public void Constructor_ShouldThrow_WhenCapacityIsZeroOrLess()
  {
    // Then
    Assertions.AssertThrows<ArgumentOutOfRangeException>(() => new TileMaskCache<int>(0));
    Assertions.AssertThrows<ArgumentOutOfRangeException>(() => new TileMaskCache<int>(-1));
  }

  [TestMethod]
  public void TryGet_ShouldMiss_WhenKeyWasNeverSet()
  {
    // Given
    TileMaskCache<int> cache = new(capacity: 16);

    // When
    bool found = cache.TryGet(new(top: 1), out int value);

    // Then
    Assertions.AssertFalse(found);
    Assertions.AssertEqual(0, value);
  }

  [TestMethod]
  public void TryGet_ShouldReturnValue_WhenKeyWasSet()
  {
    // Given
    TileMaskCache<int> cache = new(capacity: 16);
    TileMask key = new(top: 1);

    // When
    cache.Set(key, 42);
    bool found = cache.TryGet(key, out int value);

    // Then
    Assertions.AssertTrue(found);
    Assertions.AssertEqual(42, value);
  }

  [TestMethod]
  public void Set_ShouldOverwriteValue_WhenSameKeyIsSetTwice()
  {
    // Given
    TileMaskCache<int> cache = new(capacity: 16);
    TileMask key = new(top: 1);

    // When
    cache.Set(key, 1);
    cache.Set(key, 2);
    bool found = cache.TryGet(key, out int value);

    // Then
    Assertions.AssertTrue(found);
    Assertions.AssertEqual(2, value);
  }

  [TestMethod]
  public void Set_ShouldEvictPreviousKey_WhenKeysShareSlot()
  {
    // Given: capacity 1 has a single slot, so all keys share it
    TileMaskCache<int> cache = new(capacity: 1);
    TileMask key1 = new(top: 1);
    TileMask key2 = new(top: 2);

    // When
    cache.Set(key1, 1);
    cache.Set(key2, 2);
    bool foundKey1 = cache.TryGet(key1, out _);
    bool foundKey2 = cache.TryGet(key2, out int value2);

    // Then
    Assertions.AssertFalse(foundKey1);
    Assertions.AssertTrue(foundKey2);
    Assertions.AssertEqual(2, value2);
  }
}
