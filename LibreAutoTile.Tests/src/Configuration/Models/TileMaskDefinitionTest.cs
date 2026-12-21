using LibreAutoTile.Configuration.Models;
using SimpleTest;

namespace LibreAutoTile.Tests.Configuration;

[TestClass]
public class TileMaskDefinitionTest
{
  [ModuleInitializer] internal static void Register() => SimpleTestRegistry.Add<TileMaskDefinitionTest>();

  private static readonly int[][] DEFAULT_TILEMASKS = [[0, 0, 0, 0, 0, 0, 0, 0]];

  [TestMethod]
  public void VerifyEquality()
  {
    SimpleEqualsVerifier.Verify(
      TileMaskDefinition.Construct(new()
      {
      { Vector3.Zero, [TileMaskData.Construct(DEFAULT_TILEMASKS[0], 0)] }
      }),
      TileMaskDefinition.Construct(new()
      {
      { Vector3.Zero, [TileMaskData.Construct(DEFAULT_TILEMASKS[0], 0)] }
      }),
      TileMaskDefinition.Construct(new()
      {
      { Vector3.One, [TileMaskData.Construct(DEFAULT_TILEMASKS[0], 0)] }
      }));

    SimpleEqualsVerifier.Verify(
      TileMaskDefinition.Construct(new()
      {
      { Vector3.Zero, [TileMaskData.Construct(DEFAULT_TILEMASKS[0], 0)] }
      }),
      TileMaskDefinition.Construct(new()
      {
      { Vector3.Zero, [TileMaskData.Construct(DEFAULT_TILEMASKS[0], 0)] }
      }),
      TileMaskDefinition.Construct(new()
      {
      { Vector3.Zero, [TileMaskData.Construct([0, 0, 0, 0, 0, 0, 0, 1], 0)] }
      }));
  }

  [TestMethod]
  public void Serialize_ShouldKeepData_WhenDeserialized()
  {
    // Given
    TileMaskDefinition tileMaskDefinition = TileMaskDefinition.Construct(
      new()
      {
      { Vector3.Zero, [TileMaskData.Construct(DEFAULT_TILEMASKS[0], 0)] }
      });

    // When
    var jsonString = tileMaskDefinition.ToJsonString();
    var deserialized = TileMaskDefinition.FromJsonString(jsonString);

    // Then
    Assertions.AssertEqual(tileMaskDefinition, deserialized);
  }
}