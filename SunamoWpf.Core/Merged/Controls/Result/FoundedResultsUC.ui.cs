// UI of FoundedResultsUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Orientation = System.Windows.Controls.Orientation;
using RowDefinition = System.Windows.Controls.RowDefinition;
using ScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Result;

partial class FoundedResultsUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public global::SunamoWpf.Controls.Text.SearchInUC txtFilter;
    internal ScrollViewer sv;
    public StackPanel sp;
    internal TextBlock tbNoResultsFound;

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
        txtFilter ??= new();
        sv ??= new();
        sp ??= new();
        tbNoResultsFound ??= new();
        UiXaml.Detach(txtFilter, sv, sp, tbNoResultsFound);
        var grid1 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = new GridLength(1, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition2);
        var grid2 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = GridLength.Auto;
        grid2.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(1, GridUnitType.Star);
        grid2.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = GridLength.Auto;
        grid2.ColumnDefinitions.Add(columnDefinition3);
        UiXaml.Register(this, "txtFilter", txtFilter);
        grid2.Children.Add(txtFilter);
        UiXaml.Register(this, "sv", sv);
        Grid.SetRow(sv, 1);
        UiXaml.Set(sv, ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Auto);
        UiXaml.Set(sv, ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled);
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.OrientationProperty, Orientation.Vertical);
        sv.Content = sp;
        grid2.Children.Add(sv);
        UiXaml.Register(this, "tbNoResultsFound", tbNoResultsFound);
        Grid.SetRow(tbNoResultsFound, 1);
        UiXaml.Set(tbNoResultsFound, TextBlock.FontSizeProperty, 20.0);
        UiXaml.Set(tbNoResultsFound, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        UiXaml.Set(tbNoResultsFound, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        grid2.Children.Add(tbNoResultsFound);
        grid1.Children.Add(grid2);
        this.Content = grid1;
    }
}
