// UI of FoundedResultUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Ellipse = System.Windows.Shapes.Ellipse;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextAlignment = System.Windows.TextAlignment;
using TextBlock = System.Windows.Controls.TextBlock;
using Thickness = System.Windows.Thickness;
using Viewbox = System.Windows.Controls.Viewbox;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Result;

partial class FoundedResultUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Ellipse ellipseSerie;
    internal TextBlock tbSerie;
    public TextBlock tbFileName;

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
        ellipseSerie ??= new();
        tbSerie ??= new();
        tbFileName ??= new();
        UiXaml.Detach(ellipseSerie, tbSerie, tbFileName);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(40);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(1, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = new GridLength(40);
        grid1.RowDefinitions.Add(rowDefinition1);
        var viewbox1 = new Viewbox();
        viewbox1.Width = 30.0;
        viewbox1.Height = 30.0;
        var grid2 = new Grid();
        grid2.Width = 20.0;
        grid2.Height = 20.0;
        UiXaml.Register(this, "ellipseSerie", ellipseSerie);
        grid2.Children.Add(ellipseSerie);
        UiXaml.Register(this, "tbSerie", tbSerie);
        UiXaml.Set(tbSerie, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        UiXaml.Set(tbSerie, TextBlock.TextProperty, "12");
        UiXaml.Set(tbSerie, TextBlock.TextAlignmentProperty, TextAlignment.Center);
        UiXaml.Set(tbSerie, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        grid2.Children.Add(tbSerie);
        viewbox1.Child = grid2;
        grid1.Children.Add(viewbox1);
        UiXaml.Register(this, "tbFileName", tbFileName);
        UiXaml.Set(tbFileName, TextBlock.MarginProperty, new Thickness(10));
        Grid.SetColumn(tbFileName, 1);
        grid1.Children.Add(tbFileName);
        this.Content = grid1;
    }
}
