namespace LibreAutoTile.Tiling.Search.Models;

public readonly struct TileMask : IEquatable<TileMask>
{
  public enum SurroundingDirection { TopLeft = 0, Top = 1, TopRight = 2, Right = 3, BottomRight = 4, Bottom = 5, BottomLeft = 6, Left = 7 }

  public readonly int TopLeft { get; init; } = -1;
  public readonly int Top { get; init; } = -1;
  public readonly int TopRight { get; init; } = -1;
  public readonly int Right { get; init; } = -1;
  public readonly int BottomRight { get; init; } = -1;
  public readonly int Bottom { get; init; } = -1;
  public readonly int BottomLeft { get; init; } = -1;
  public readonly int Left { get; init; } = -1;

  public TileMask() { }

  public TileMask(
    int topLeft = -1,
    int top = -1,
    int topRight = -1,
    int right = -1,
    int bottomRight = -1,
    int bottom = -1,
    int bottomLeft = -1,
    int left = -1) : this()
  {
    TopLeft = topLeft;
    Top = top;
    TopRight = topRight;
    Right = right;
    BottomRight = bottomRight;
    Bottom = bottom;
    BottomLeft = bottomLeft;
    Left = left;
  }

  public bool IsTopLeftConnected()
    => TopLeft == Top && TopLeft == Left;
  public bool IsTopRightConnected()
    => TopRight == Top && TopRight == Right;
  public bool IsBottomLeftConnected()
    => BottomLeft == Bottom && BottomLeft == Left;
  public bool IsBottomRightConnected()
    => BottomRight == Bottom && BottomRight == Right;

  public int GetTileIdByIndex(int fieldIndex)
  {
    int tileId = fieldIndex switch
    {
      0 => TopLeft,
      1 => Top,
      2 => TopRight,
      3 => Right,
      4 => BottomRight,
      5 => Bottom,
      6 => BottomLeft,
      7 => Left,
      _ => -2
    };
    return tileId;
  }

  public static TileMask StripCorners(TileMask target)
  {
    int topLeft = target.TopLeft;
    int topRight = target.TopRight;
    int bottomRight = target.BottomRight;
    int bottomLeft = target.BottomLeft;

    if (target.Top == -1 || target.Left == -1) topLeft = -1;
    if (target.Top == -1 || target.Right == -1) topRight = -1;
    if (target.Bottom == -1 || target.Left == -1) bottomLeft = -1;
    if (target.Bottom == -1 || target.Right == -1) bottomRight = -1;

    return new(
      topLeft: topLeft,
      top: target.Top,
      topRight: topRight,
      right: target.Right,
      bottomRight: bottomRight,
      bottom: target.Bottom,
      bottomLeft: bottomLeft,
      left: target.Left);
  }

  public static TileMask GetZero()
    => new(0, 0, 0, 0, 0, 0, 0, 0);

  public static TileMask GetMinusOne()
    => new(-1, -1, -1, -1, -1, -1, -1, -1);

  public static TileMask FromArray(Span<int> arr)
  {
    if (arr.Length != 8)
      throw new ArgumentException($"TileMask array should be of size 8 but is: '{arr.Length}'");

    return new TileMask(
      topLeft: arr[0],
      top: arr[1],
      topRight: arr[2],
      right: arr[3],
      bottomRight: arr[4],
      bottom: arr[5],
      bottomLeft: arr[6],
      left: arr[7]);
  }

  public static TileMask ConstructModified(
    TileMask tileMask,
    SurroundingDirection surroundingDirection,
    int tileId)
  {
    int topLeft = tileMask.TopLeft;
    int top = tileMask.Top;
    int topRight = tileMask.TopRight;
    int right = tileMask.Right;
    int bottomRight = tileMask.BottomRight;
    int bottom = tileMask.Bottom;
    int bottomLeft = tileMask.BottomLeft;
    int left = tileMask.Left;

    switch ((int)surroundingDirection)
    {
      case 0: topLeft = tileId; break;
      case 1: top = tileId; break;
      case 2: topRight = tileId; break;
      case 3: right = tileId; break;
      case 4: bottomRight = tileId; break;
      case 5: bottom = tileId; break;
      case 6: bottomLeft = tileId; break;
      case 7: left = tileId; break;
    }

    return new(
      topLeft: topLeft,
      top: top,
      topRight: topRight,
      right: right,
      bottomRight: bottomRight,
      bottom: bottom,
      bottomLeft: bottomLeft,
      left: left);
  }

  public readonly int[] ToArray()
    => [TopLeft, Top, TopRight, Right, BottomRight, Bottom, BottomLeft, Left];

  // Multiply xor over the fields packed into 4 longs, much cheaper than HashCode.Combine.
  public override readonly int GetHashCode()
  {
    const ulong MULTIPLIER = 0x9E3779B97F4A7C15UL;
    ulong hash = Pack(TopLeft, Top) * MULTIPLIER;
    hash = (hash ^ Pack(TopRight, Right)) * MULTIPLIER;
    hash = (hash ^ Pack(BottomRight, Bottom)) * MULTIPLIER;
    hash = (hash ^ Pack(BottomLeft, Left)) * MULTIPLIER;
    return (int)(hash ^ (hash >> 32));
  }

  private static ulong Pack(int high, int low)
    => ((ulong)(uint)high << 32) | (uint)low;

  public readonly bool Equals(TileMask other)
    => TopLeft == other.TopLeft &&
       Top == other.Top &&
       TopRight == other.TopRight &&
       Right == other.Right &&
       BottomRight == other.BottomRight &&
       Bottom == other.Bottom &&
       BottomLeft == other.BottomLeft &&
       Left == other.Left;

  public override readonly bool Equals(object? obj)
    => obj is TileMask other && Equals(other);

  public static bool operator ==(TileMask left, TileMask right)
    => left.Equals(right);

  public static bool operator !=(TileMask left, TileMask right)
    => !(left == right);

  public override readonly string ToString()
    => $"[{TopLeft},{Top},{TopRight},{Right},{BottomRight},{Bottom},{BottomLeft},{Left}]";
}
