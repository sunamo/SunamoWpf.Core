// UI of SelectFile is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class SelectFile : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public Button btnRemoveFile;
    internal TextBlock tbSelectedFile;
    internal Button btnSelectFile;

    private bool _isContentLoaded;

    /// <summary>Builds the layout once; replaces the method XAML used to generate.</summary>
    public void InitializeComponent()
    {
        if (_isContentLoaded)
        {
            return;
        }

        _isContentLoaded = true;
        BuildUi();
        UiHotReload.Register(this);
    }

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        btnRemoveFile ??= new();
        tbSelectedFile ??= new();
        btnSelectFile ??= new();
        UiXaml.Detach(btnRemoveFile, tbSelectedFile, btnSelectFile);
        var grid1 = new Grid();
        grid1.Margin = new Thickness(5);
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(1, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        UiXaml.Register(this, "btnRemoveFile", btnRemoveFile);
        UiXaml.Set(btnRemoveFile, Button.VisibilityProperty, global::System.Windows.Visibility.Collapsed);
        btnRemoveFile.Click -= BtnRemoveFile_Click;
        btnRemoveFile.Click += BtnRemoveFile_Click;
        grid1.Children.Add(btnRemoveFile);
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Vertical;
        Grid.SetColumn(stackPanel1, 1);
        UiXaml.Register(this, "tbSelectedFile", tbSelectedFile);
        stackPanel1.Children.Add(tbSelectedFile);
        UiXaml.Register(this, "btnSelectFile", btnSelectFile);
        btnSelectFile.Click -= btnSelectFile_Click;
        btnSelectFile.Click += btnSelectFile_Click;
        stackPanel1.Children.Add(btnSelectFile);
        grid1.Children.Add(stackPanel1);
        this.Content = grid1;
    }
}
