// UI of SelectManyFiles is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Orientation = System.Windows.Controls.Orientation;
using RowDefinition = System.Windows.Controls.RowDefinition;
using StackPanel = System.Windows.Controls.StackPanel;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Input;

partial class SelectManyFiles : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel spFiles;
    internal Button btnAddFile;
    public Button btnAddAsTemplate;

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
        spFiles ??= new();
        btnAddFile ??= new();
        btnAddAsTemplate ??= new();
        UiXaml.Detach(spFiles, btnAddFile, btnAddAsTemplate);
        var grid1 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = new GridLength(1, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition2);
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Vertical;
        UiXaml.Register(this, "spFiles", spFiles);
        UiXaml.Set(spFiles, StackPanel.OrientationProperty, Orientation.Vertical);
        stackPanel1.Children.Add(spFiles);
        var stackPanel2 = new StackPanel();
        stackPanel2.Orientation = Orientation.Horizontal;
        Grid.SetRow(stackPanel2, 1);
        UiXaml.Register(this, "btnAddFile", btnAddFile);
        btnAddFile.Click -= BtnAddFile_Click;
        btnAddFile.Click += BtnAddFile_Click;
        stackPanel2.Children.Add(btnAddFile);
        UiXaml.Register(this, "btnAddAsTemplate", btnAddAsTemplate);
        btnAddAsTemplate.Click -= BtnAddAsTemplate_Click;
        btnAddAsTemplate.Click += BtnAddAsTemplate_Click;
        stackPanel2.Children.Add(btnAddAsTemplate);
        stackPanel1.Children.Add(stackPanel2);
        grid1.Children.Add(stackPanel1);
        this.Content = grid1;
    }
}
