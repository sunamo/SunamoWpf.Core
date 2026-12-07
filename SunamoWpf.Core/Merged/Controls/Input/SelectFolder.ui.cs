// UI of SelectFolder is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using TextBox = System.Windows.Controls.TextBox;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Input;

partial class SelectFolder : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public Button btnRemoveFolder;
    internal TextBox txtFolder;
    internal Button btnSelectFolder;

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
        btnRemoveFolder ??= new();
        txtFolder ??= new();
        btnSelectFolder ??= new();
        UiXaml.Detach(btnRemoveFolder, txtFolder, btnSelectFolder);
        var grid1 = new Grid();
        grid1.Margin = new Thickness(5);
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(1, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = new GridLength(5);
        grid1.ColumnDefinitions.Add(columnDefinition3);
        var columnDefinition4 = new ColumnDefinition();
        columnDefinition4.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition4);
        UiXaml.Register(this, "btnRemoveFolder", btnRemoveFolder);
        UiXaml.Set(btnRemoveFolder, Button.VisibilityProperty, global::System.Windows.Visibility.Collapsed);
        btnRemoveFolder.Click -= BtnRemoveFolder_Click;
        btnRemoveFolder.Click += BtnRemoveFolder_Click;
        grid1.Children.Add(btnRemoveFolder);
        UiXaml.Register(this, "txtFolder", txtFolder);
        Grid.SetColumn(txtFolder, 1);
        UiXaml.Set(txtFolder, TextBox.MarginProperty, new Thickness(5));
        UiXaml.Set(txtFolder, TextBox.IsReadOnlyProperty, true);
        UiXaml.Set(txtFolder, TextBox.TextProperty, "");
        txtFolder.MouseDoubleClick -= txtFolder_MouseDoubleClick;
        txtFolder.MouseDoubleClick += txtFolder_MouseDoubleClick;
        grid1.Children.Add(txtFolder);
        UiXaml.Register(this, "btnSelectFolder", btnSelectFolder);
        Grid.SetColumn(btnSelectFolder, 3);
        UiXaml.Set(btnSelectFolder, Button.MarginProperty, new Thickness(5));
        btnSelectFolder.Click -= btnSelectFolder_Click;
        btnSelectFolder.Click += btnSelectFolder_Click;
        grid1.Children.Add(btnSelectFolder);
        this.Content = grid1;
    }
}
