using Godot;
using LibreAutoTile.GUI.Editor.View.Widgets;
using LibreAutoTile.GUI.Settings;

namespace LibreAutoTile.GUI.Editor.View.Tools;

public partial class TilesPanel : MarginContainer
{
  public readonly ImageSelectorRow Images;
  public readonly TileListView Tiles;
  public readonly Button AddTileButton;
  public readonly LineEdit WildcardLineEdit;
  public readonly LineEdit ImageRootPathLineEdit;

  public event Action? AddTileRequested;
  public event Action<string>? WildcardIdChanged;
  public event Action<string>? ImageRootPathChanged;

  public TilesPanel(AppSettings settings)
  {
    this.ExpandFill();

    var vbox = this.AppendVBox().ExpandFill();

    var imageRootPathRow = vbox.AppendHBox().ExpandHorizontal();
    imageRootPathRow.AppendLabel("Image directory").FitContent().ExpandHorizontal();
    ImageRootPathLineEdit = imageRootPathRow.AppendLineEdit().ExpandHorizontal();

    Images = vbox.AppendChild(new ImageSelectorRow(settings));

    var wildcardRow = vbox.AppendHBox().ExpandHorizontal();
    wildcardRow.AppendLabel("Wildcard Id").FitContent().ExpandHorizontal();
    WildcardLineEdit = wildcardRow.AppendLineEdit().ExpandHorizontal();
    AddTileButton = vbox.AppendButton("Add new tile").ExpandHorizontal();
    Tiles = vbox.AppendScroll().ExpandFill()
      .AppendChild(new TileListView(settings));

    WildcardLineEdit.TextChanged += text => WildcardIdChanged?.Invoke(text);
    ImageRootPathLineEdit.TextChanged += text => ImageRootPathChanged?.Invoke(text);

    AddTileButton.Pressed += () => AddTileRequested?.Invoke();
  }

  public void SetWildcardIdText(string text) => WildcardLineEdit.Text = text;

  public void SetImageRootPathText(string text) => ImageRootPathLineEdit.Text = text;
}
