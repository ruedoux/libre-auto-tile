using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using LibreAutoTile.Configuration;
using LibreAutoTile.Configuration.Models;

namespace LibreAutoTile.Tiling;

[method: JsonConstructor]
public class AutoTilerState(ImmutableArray<ImmutableDictionary<Vector2, int>> layers)
{
  public ImmutableArray<ImmutableDictionary<Vector2, int>> Layers { get; private set; } = layers;

  public static AutoTilerState Construct(List<Dictionary<Vector2, int>> layers)
    => new([.. layers.Select(layer => layer.ToImmutableDictionary())]);

  public string ToJsonString()
    => JsonSerializer.Serialize(this, AutoTileJsonContext.Default.AutoTilerState);

  public static AutoTilerState? FromJsonString(string jsonString)
  {
    var deserialized = JsonSerializer.Deserialize(jsonString, AutoTileJsonContext.Default.AutoTilerState)
      ?? throw new ArgumentException($"Deserialization results in null for string: {jsonString}");
    return deserialized;
  }

  public void SaveToFile(string filePath)
    => File.WriteAllText(filePath, ToJsonString());

  public static AutoTilerState LoadFromFile(string filePath)
  {
    var jsonString = File.ReadAllText(filePath);
    var autoTilerState = FromJsonString(jsonString)
      ?? throw new ArgumentException("Invalid state file.");
    return autoTilerState;
  }

  public override string ToString()
    => ToJsonString();
}
