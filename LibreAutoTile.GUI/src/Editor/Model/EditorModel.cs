using Godot;
using LibreAutoTile.Configuration.Models;

namespace LibreAutoTile.GUI.Editor.Model;

public class EditorModel
{
  public string ImagePath { get; set; } = "";
  public Vector2I ImageSize { get; set; } = Vector2I.Zero;
  public int TileSize { get; set; } = 16;
  public TileShape TileShape { get; set; } = TileShape.Square;
  public int CurrentLayer { get; set; } = 0;
  public int? WildcardId { get; set; } = null;
  public string ProjectRoot { get; set; } = "";
  public string ImageRootPath { get; set; } = "";
  public readonly BitmaskDatabase BitmaskDatabase = new();
  public readonly TileCollection Tiles = new();
}
