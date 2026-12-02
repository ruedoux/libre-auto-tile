using Godot;
using LibreAutoTile.Configuration;
using LibreAutoTile.GodotBindings;

namespace LibreAutoTile.GodotExample.Scenes;


public partial class TileSetExample : Node2D
{
  private enum TILES { WALLS = 2 }

  private const string CONFIG_PATH = "../resources/configurations/ExampleConfiguration.json";
  private const string SAVED_TILESET_PATH = "res://Scenes/Examples/TileSetExample/TileSetSaved.tres";
  private const string PLAYER_SCENE_PATH = "res://Scenes/Examples/TileSetExample/Player.tscn";
  private const int LAYER = 0;
  private const int CAGE_SIZE = 8;

  public override void _Ready()
  {
    var autoTileConfiguration = AutoTileConfiguration.LoadFromFile(CONFIG_PATH);

    // Create and save TileSet if it doesnt exist, so we can edit it
    if (!ResourceLoader.Exists(SAVED_TILESET_PATH))
      ResourceSaver.Save(AutoTileMap.GenerateTileSet(autoTileConfiguration), SAVED_TILESET_PATH);

    // Needs to be edited by hand after generating
    // In this case I added basic collision physics layer for walls
    // You can add any godot native logic to the tilset and it will work
    var loadedTileSet = ResourceLoader.Load<TileSet>(SAVED_TILESET_PATH);
    AutoTileMap.UpdateTileSet(loadedTileSet, autoTileConfiguration);

    // Create AutoTileMap from previously loaded TileSet
    var autoTileMap = new AutoTileMap(1, loadedTileSet, autoTileConfiguration) { Scale = new(4, 4) };
    AddChild(autoTileMap);

    // Create a cage form the loaded TileSet (with applied collisions)
    CreateCage(autoTileMap);

    // Aaand add a Player to the scene so you can test it out
    AddChild(GetPlayer(autoTileMap));
  }

  public void CreateCage(AutoTileMap autoTileMap)
  {
    Dictionary<Vector2I, int> positionToTileId = [];
    for (int x = 0; x < CAGE_SIZE; x++)
      for (int y = 0; y < CAGE_SIZE; y++)
        if (IsCageWall(x, y))
          positionToTileId[new(x, y)] = (int)TILES.WALLS;

    autoTileMap.DrawTiles(
      LAYER, [.. positionToTileId.Select(kv => (Position: kv.Key, TileId: kv.Value))]);
  }

  private Node2D GetPlayer(AutoTileMap autoTileMap)
  {
    var playerScene = ResourceLoader.Load<PackedScene>(PLAYER_SCENE_PATH);
    var player = playerScene.Instantiate<CharacterBody2D>();
    TileMapLayer tileMapLayer = autoTileMap.GetTileMapLayer(LAYER);
    Vector2 center = tileMapLayer.MapToLocal(new(CAGE_SIZE / 2, CAGE_SIZE / 2));
    player.GlobalPosition = tileMapLayer.ToGlobal(center);
    player.AddChild(new Camera2D());

    return player;
  }

  private static bool IsCageWall(int x, int y)
    => x == 0 || y == 0 || x == CAGE_SIZE - 1 || y == CAGE_SIZE - 1;
}
