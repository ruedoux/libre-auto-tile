using Godot;
using LibreAutoTile.Configuration;
using LibreAutoTile.Tiling;

namespace LibreAutoTile.GodotBindings;

/// <summary>
/// Constructs the tile map. Must be called on the main thread: this creates Godot
/// Resources and Nodes (image loading, TileSet/atlas sources, CreateTile, AddChild)
/// that are not safe to build from a background thread.
/// Throws <see cref="InvalidOperationException"/> when not called on the main thread.
/// </summary>
public partial class AutoTileMap : Node2D
{
  private readonly TileMapLayer[] tileMapLayers;
  private readonly AutoTileDrawer autoTileDrawer;
  private readonly AutoTileMapDrawer tileMapDrawer;

  public readonly TileSet TileSet;

  /// <summary>
  /// Creates AutoTileMap from just AutoTileConfiguarion.
  /// Useful for instanciating TileSet or drawing pure graphics on the screen.
  /// Doesnt have any godot native TileMap functionalities like collisions or animations,
  /// these need to be configured in exported TileSet.
  /// </summary>
  public AutoTileMap(int layerCount, AutoTileConfiguration autoTileConfiguration)
  : this(layerCount, new AutoTileMapResource(autoTileConfiguration)) { }

  /// <summary>
  /// Creates AutoTileMap from TileSet and AutoTileConfiguarion.
  /// </summary>
  public AutoTileMap(int layerCount, TileSet tileSet, AutoTileConfiguration autoTileConfiguration)
    : this(layerCount, new AutoTileMapResource(tileSet, autoTileConfiguration)) { }

  private AutoTileMap(int layerCount, AutoTileMapResource autoTileMapResource)
  {
    if (OS.GetThreadCallerId() != OS.GetMainThreadId())
      throw new InvalidOperationException("AutoTileMap must be constructed on the main thread.");

    tileMapLayers = new TileMapLayer[layerCount];
    for (int layer = 0; layer < layerCount; layer++)
    {
      TileMapLayer tileMapLayer = new()
      {
        TileSet = autoTileMapResource.TileSet,
        TextureFilter = TextureFilterEnum.Nearest
      };

      tileMapLayers[layer] = tileMapLayer;
      AddChild(tileMapLayer);
    }

    tileMapDrawer = new AutoTileMapDrawer(tileMapLayers, autoTileMapResource);
    autoTileDrawer = new(
      tileMapDrawer, new AutoTiler(
        layerCount,
        AutoTileConfigurationExtractor.BuildTileIdToTileMaskSearcher(autoTileMapResource.AutoTileConfiguration)));

    TileSet = autoTileMapResource.TileSet;
  }

  /// <summary>
  /// Creates TileSet based on AutoTileConfiguarion.
  /// </summary>
  public static TileSet GenerateTileSet(AutoTileConfiguration autoTileConfiguration)
    => new AutoTileMapResource(autoTileConfiguration).TileSet;

  /// <summary>
  /// Creates a new TileSet based on AutoTileConfiguarion.
  /// Incremental - persists previous configurations of the TileSet,
  /// adds new tiles and images. Call it every time you want to
  /// pull changes that were made in AutoTileConfiguration.
  /// </summary>
  public static TileSet UpdateTileSet(TileSet tileSet, AutoTileConfiguration autoTileConfiguration)
    => new AutoTileMapResource(tileSet, autoTileConfiguration).TileSet;

  public Vector2I WorldToMap(Vector2 localPosition)
    => tileMapLayers[0].LocalToMap(localPosition);

  public int GetSourceId(string imageFileName)
    => tileMapDrawer.GetSourceId(imageFileName);

  public Tiling.TileData GetTile(int layer, Vector2I position)
    => autoTileDrawer.GetTile(layer, GodotTypeMapper.Map(position));

  public void Clear()
    => autoTileDrawer.Clear();

  public int GetLayerCount()
    => tileMapLayers.Length;

  public TileMapLayer GetTileMapLayer(int layer)
  {
    if (tileMapLayers.Length <= layer)
      throw new IndexOutOfRangeException($"Layer does not exist: {layer}");
    return tileMapLayers[layer];
  }

  public async Task DrawTilesAsync(int layer, IEnumerable<(Vector2I Position, int TileId)> positionToTileIds)
    => await autoTileDrawer.DrawTilesAsync(layer, ConvertPositions(positionToTileIds));

  public void DrawTiles(int layer, IEnumerable<(Vector2I Position, int TileId)> positionToTileIds)
    => autoTileDrawer.DrawTiles(layer, ConvertPositions(positionToTileIds));

  private static (Configuration.Models.Vector2 Position, int TileId)[] ConvertPositions(
    IEnumerable<(Vector2I Position, int TileId)> positionToTileIds)
    => [.. positionToTileIds.Select(positionToTileId => (GodotTypeMapper.Map(positionToTileId.Position), positionToTileId.TileId))];

  public new void QueueFree()
  {
    if (OS.GetThreadCallerId() != OS.GetMainThreadId())
    {
      Callable.From(QueueFree).CallDeferred();
      return;
    }

    foreach (var tileMapLayer in tileMapLayers)
      tileMapLayer.QueueFree();
    base.QueueFree();
  }
}
