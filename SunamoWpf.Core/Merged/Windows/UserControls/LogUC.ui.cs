// UI of LogUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridSplitter = System.Windows.Controls.GridSplitter;
using GridUnitType = System.Windows.GridUnitType;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.UserControls;

partial class LogUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public global::SunamoWpf.Controls.Collections.LoggerUC lbLogsErrors;
    public global::SunamoWpf.Controls.Collections.LoggerUC lbLogsOthers;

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
        lbLogsErrors ??= new();
        lbLogsOthers ??= new();
        UiXaml.Detach(lbLogsErrors, lbLogsOthers);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(50, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = new GridLength(50, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition3);
        UiXaml.Register(this, "lbLogsErrors", lbLogsErrors);
        grid1.Children.Add(lbLogsErrors);
        var gridSplitter1 = new GridSplitter();
        Grid.SetColumn(gridSplitter1, 1);
        gridSplitter1.Width = 6.0;
        Grid.SetRow(gridSplitter1, 0);
        gridSplitter1.HorizontalAlignment = global::System.Windows.HorizontalAlignment.Center;
        gridSplitter1.VerticalAlignment = global::System.Windows.VerticalAlignment.Stretch;
        grid1.Children.Add(gridSplitter1);
        UiXaml.Register(this, "lbLogsOthers", lbLogsOthers);
        Grid.SetColumn(lbLogsOthers, 2);
        grid1.Children.Add(lbLogsOthers);
        this.Content = grid1;
    }
}
