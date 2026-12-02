using Godot;
using LibreAutoTile.GUI.Settings;

namespace LibreAutoTile.GUI.Editor.View.Widgets;

public partial class ImageSelectorRow : HBoxContainer
{
  public readonly OptionButton ImageSelector;
  public readonly Button RemoveImageButton;
  public readonly ConfirmationDialog RemoveImageDialog;
  public readonly FileDialog RelinkImageDialog;

  private readonly List<string> imagePaths = [];
  private string? pendingRelinkPath;

  public event Action<string>? ImageSelected;
  public event Action<string>? RemoveImageRequested;
  public event Action<string, string>? RelinkImageRequested;
  public event Action? RelinkCanceled;

  public ImageSelectorRow(AppSettings settings)
  {
    this.ExpandHorizontal().AsHidden();

    ImageSelector = this.AppendOptionButton().ExpandFill();
    RemoveImageButton = this.AppendButton("x").ExpandVertical()
      .Modulate(Colors.Red).WithTooltipText("Remove image");
    RemoveImageDialog = this.AppendConfirmationDialog("Remove Image");
    RelinkImageDialog = this.AppendFileDialog("Locate missing image")
      .WithFileMode(FileDialog.FileModeEnum.OpenFile)
      .WithFilters(["*.jpg", "*.png"]);

    ImageSelector.ItemSelected += idx =>
    {
      int i = (int)idx;
      if (i < 0 || i >= imagePaths.Count)
        return;

      var path = imagePaths[i];
      if (File.Exists(path))
      {
        ImageSelected?.Invoke(path);
        return;
      }

      pendingRelinkPath = path;
      RelinkImageDialog.Title = $"Locate missing image: {Path.GetFileName(path)}";
      string? dir = Path.GetDirectoryName(path);
      if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
        RelinkImageDialog.CurrentDir = dir;
      RelinkImageDialog.PopupCenteredRatio(settings.UiSettings.DialogScreenRatio);
    };
    RemoveImageButton.Pressed += () =>
    {
      var path = GetSelectedImagePath();
      if (path is null)
        return;
      RemoveImageDialog.DialogText = $"Remove image '{Path.GetFileName(path)}' and all its tiles?";
      RemoveImageDialog.PopupCentered();
    };
    RemoveImageDialog.Confirmed += () =>
    {
      var path = GetSelectedImagePath();
      if (path is not null)
        RemoveImageRequested?.Invoke(path);
    };
    RelinkImageDialog.FileSelected += newPath =>
    {
      if (pendingRelinkPath is not null)
        RelinkImageRequested?.Invoke(pendingRelinkPath, Path.GetFullPath(newPath));
    };
    RelinkImageDialog.Canceled += () => RelinkCanceled?.Invoke();
  }

  private string? GetSelectedImagePath()
  {
    int i = ImageSelector.Selected;
    return i >= 0 && i < imagePaths.Count ? imagePaths[i] : null;
  }

  public void RefreshImageOptions(IEnumerable<string> imageNames, string selectedImage)
  {
    imagePaths.Clear();
    ImageSelector.Clear();

    var names = imageNames.ToList();
    if (!string.IsNullOrEmpty(selectedImage) && !names.Contains(selectedImage))
      names.Add(selectedImage);

    int selectedIndex = -1;
    int index = 0;
    foreach (var imageName in names)
    {
      imagePaths.Add(imageName);
      ImageSelector.AddItem(DisplayName(imageName), index);
      if (imageName == selectedImage)
        selectedIndex = index;
      index++;
    }
    ImageSelector.Select(selectedIndex);

    string? selected = selectedIndex >= 0 ? imagePaths[selectedIndex] : null;
    RemoveImageButton.Disabled = selected is null;
    Visible = ImageSelector.ItemCount > 0;
  }

  private static string DisplayName(string imageName)
  {
    string name = Path.GetFileName(imageName);
    return File.Exists(imageName) ? name : "⚠ " + name + " (missing)";
  }
}
