// UI of NoResultsFound is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBlock = System.Windows.Controls.TextBlock;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Result;

partial class NoResultsFound : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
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
        tbNoResultsFound ??= new();
        UiXaml.Detach(tbNoResultsFound);
        var grid1 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = new GridLength(1, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition1);
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(1, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var grid2 = new Grid();
        grid2.MinHeight = 200.0;
        UiXaml.Register(this, "tbNoResultsFound", tbNoResultsFound);
        UiXaml.Set(tbNoResultsFound, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        UiXaml.Set(tbNoResultsFound, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(tbNoResultsFound, TextBlock.FontSizeProperty, 20.0);
        grid2.Children.Add(tbNoResultsFound);
        grid1.Children.Add(grid2);
        this.Content = grid1;
    }
}
