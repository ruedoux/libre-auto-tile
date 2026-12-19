using LibreAutoTile.Configuration.Models;

namespace LibreAutoTile.Tiling.Search.Models;

public readonly struct TileAtlas(Vector3 position, string imageFileName, uint chance = 0)
{
  public readonly Vector3 Position { get; init; } = position;

  /// <summary>Static id of <see cref="ImageFileName"/>; equal names share an id.</summary>
  public readonly int ImageFileId { get; private init; } = ImageFileNames.GetId(imageFileName);

  public readonly string ImageFileName
  {
    get => ImageFileNames.GetName(ImageFileId)!;
    init => ImageFileId = ImageFileNames.GetId(value);
  }

  /// <summary>
  /// Chance for this TileAtlas to appear if there are more than one.
  /// Should be caluculated as: 60% = int.MaxValue * 0.60
  /// </summary>
  public readonly uint Chance { get; init; } = chance;

  public bool Equals(TileAtlas other)
    => Position.Equals(other.Position)
      && ImageFileId == other.ImageFileId
      && Chance == other.Chance;

  public override bool Equals(object? obj)
      => obj is TileAtlas other && Equals(other);

  public override int GetHashCode()
      => HashCode.Combine(Position, ImageFileId, Chance);

  public override string ToString() => $"({Position}, {ImageFileName}, {Chance})";

  public static bool operator ==(TileAtlas left, TileAtlas right)
    => left.Equals(right);

  public static bool operator !=(TileAtlas left, TileAtlas right)
    => !(left == right);
}
