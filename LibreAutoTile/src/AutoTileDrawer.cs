using LibreAutoTile.Configuration.Models;
using LibreAutoTile.Tiling;

namespace LibreAutoTile;

/// <summary>
/// Use this interface to implement bindings for drawing tiles. Must be thread safe!
/// </summary>
public interface ITileMapDrawer
{
  void Clear();
  void DrawTiles(int tileLayer, IEnumerable<(Vector2 Position, TileData TileData)> positionsToTileData);
}

/// <summary>
/// Class that manages drawing tiles on high level. Thread safe.
/// </summary>
public class AutoTileDrawer(ITileMapDrawer tileMapDrawer, AutoTiler autoTiler)
{
  public void Clear()
  {
    tileMapDrawer.Clear();
    autoTiler.Clear();
  }

  public TileData GetTile(int layer, Vector2 position)
    => autoTiler.GetTile(layer, position);

  public AutoTilerState SaveState()
    => autoTiler.SaveState();

  public void LoadState(AutoTilerState state)
  {
    tileMapDrawer.Clear();
    autoTiler.LoadState(state);
    for (int layer = 0; layer < autoTiler.GetLayerCount(); layer++)
      tileMapDrawer.DrawTiles(layer, autoTiler.GetTiles(layer, autoTiler.GetAllPositions(layer)));
  }

  public async Task DrawTilesAsync(int layer, IEnumerable<(Vector2 Position, int TileId)> positionToTileIds)
    => await Task.Run(() => DrawTiles(layer, positionToTileIds));

  public void DrawTiles(int layer, IEnumerable<(Vector2 Position, int TileId)> positionToTileIds)
  {
    var affectedPositions = autoTiler.PlaceTiles(layer, positionToTileIds);
    tileMapDrawer.DrawTiles(layer, autoTiler.GetTiles(layer, affectedPositions));
  }
}
