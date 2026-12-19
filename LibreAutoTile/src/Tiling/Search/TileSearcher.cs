using LibreAutoTile.Tiling.Search.Models;

namespace LibreAutoTile.Tiling.Search;

/// <summary>
/// Finds best fitting mask and atlas. Thread safe.
/// </summary>
public class TileSearcher
{
  private readonly TileMaskSearcher tileMaskSearcher;
  private readonly TileAtlasResolver tileAtlasResolver;
  private readonly AtlasRange[] atlasRangeByItemIndex;

  public TileSearcher(TileMaskSearcher tileMaskSearcher, TileAtlasResolver tileAtlasResolver)
  {
    this.tileMaskSearcher = tileMaskSearcher;
    this.tileAtlasResolver = tileAtlasResolver;

    // Resolved once so a match needs no second mask lookup; masks without atlases get an empty range.
    atlasRangeByItemIndex = new AtlasRange[tileMaskSearcher.ItemCount];
    for (int i = 0; i < atlasRangeByItemIndex.Length; i++)
      tileAtlasResolver.TryGetRange(tileMaskSearcher.GetItem(i), out atlasRangeByItemIndex[i]);
  }

  public (TileMask TileMask, TileAtlas TileAtlas) FindBestMatch(TileMask target)
  {
    int index = tileMaskSearcher.FindBestMatchIndex(target);
    if (index < 0)
    {
      TileMask empty = new();
      return (empty, tileAtlasResolver.GetTileAtlas(empty));
    }

    return (tileMaskSearcher.GetItem(index), tileAtlasResolver.PickTileAtlas(atlasRangeByItemIndex[index]));
  }
}
