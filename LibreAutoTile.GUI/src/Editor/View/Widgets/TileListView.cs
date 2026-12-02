using Godot;
using LibreAutoTile.GUI.Editor.Model;
using LibreAutoTile.GUI.Settings;

namespace LibreAutoTile.GUI.Editor.View.Widgets;

public partial class TileListView : VBoxContainer
{
  private readonly AppSettings settings;
  private readonly Dictionary<TileModel, GuiTile> rows = [];

  public event Action<TileModel>? RemoveRequested;
  public event Action<TileModel, string>? NameSubmitted;
  public event Action<TileModel, string>? IdSubmitted;
  public event Action<TileModel, string>? ConnectionGroupSubmitted;
  public event Action<TileModel>? SelectRequested;
  public event Action<TileModel>? MoveUpRequested;
  public event Action<TileModel>? MoveDownRequested;
  public event Action<TileModel, Color>? ColorChanged;

  public TileListView(AppSettings settings)
  {
    this.settings = settings;
    this.ExpandHorizontal();
  }

  public void Render(IReadOnlyList<TileModel> tiles, TileModel? activeTile)
  {
    var newKeys = tiles.ToHashSet();
    foreach (var key in rows.Keys.Where(key => !newKeys.Contains(key)).ToList())
      RemoveRow(key);

    int index = 0;
    foreach (var tile in tiles)
    {
      if (!rows.TryGetValue(tile, out var row))
      {
        row = new GuiTile(tile, settings);
        rows[tile] = row;
        WireRow(row, tile);
        AddChild(row);
      }

      MoveChild(row, index);
      row.SetActive(tile == activeTile);
      row.Refresh(tile);
      index++;
    }
  }

  private void WireRow(GuiTile row, TileModel tile)
  {
    row.RemoveRequested += () => RemoveRequested?.Invoke(tile);
    row.NameSubmitted += name => NameSubmitted?.Invoke(tile, name);
    row.IdSubmitted += id => IdSubmitted?.Invoke(tile, id);
    row.ConnectionGroupSubmitted += group => ConnectionGroupSubmitted?.Invoke(tile, group);
    row.SelectRequested += () => SelectRequested?.Invoke(tile);
    row.MoveUpRequested += () => MoveUpRequested?.Invoke(tile);
    row.MoveDownRequested += () => MoveDownRequested?.Invoke(tile);
    row.ColorChanged += color => ColorChanged?.Invoke(tile, color);
  }

  private void RemoveRow(TileModel key)
  {
    if (!rows.Remove(key, out var row))
      return;
    RemoveChild(row);
    row.QueueFree();
  }
}
