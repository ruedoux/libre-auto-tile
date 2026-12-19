namespace LibreAutoTile.Tiling.Search.Models;

/// <summary>Static mapping between image file names and ids (id 0 is null)</summary>
internal static class ImageFileNames
{
  private static readonly object SYNC = new();
  private static readonly Dictionary<string, int> ID_BY_NAME = new(StringComparer.Ordinal);
  private static string?[] names = [null];

  /// <summary>Id of the file name is registered on first use</summary>
  public static int GetId(string? name)
  {
    if (name is null)
      return 0;

    lock (SYNC)
    {
      if (ID_BY_NAME.TryGetValue(name, out int id))
        return id;

      id = names.Length;
      names = [.. names, name];
      ID_BY_NAME.Add(name, id);
      return id;
    }
  }

  public static string? GetName(int id)
    => Volatile.Read(ref names)[id];
}
