// UI of TwoWayTable is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using ScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Visualization;

partial class TwoWayTable : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public global::SunamoWpf.Controls.Panels.SunamoGrid grid;

    internal TwoWayTable mw;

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
        mw = this;
        UiXaml.Register(this, "mw", this);
        grid ??= new();
        UiXaml.Detach(grid);
        var grid1 = new Grid();
        grid1.HorizontalAlignment = global::System.Windows.HorizontalAlignment.Stretch;
        grid1.VerticalAlignment = global::System.Windows.VerticalAlignment.Stretch;
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(1, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = new GridLength(1, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition1);
        var scrollViewer1 = new ScrollViewer();
        Grid.SetColumn(scrollViewer1, 1);
        scrollViewer1.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
        scrollViewer1.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
        UiXaml.Register(this, "grid", grid);
        scrollViewer1.Content = grid;
        grid1.Children.Add(scrollViewer1);
        this.Content = grid1;
    }
}
