// UI of ErrorListing is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Border = System.Windows.Controls.Border;
using Brushes = System.Windows.Media.Brushes;
using Button = System.Windows.Controls.Button;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using FontWeights = System.Windows.FontWeights;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using Orientation = System.Windows.Controls.Orientation;
using RowDefinition = System.Windows.Controls.RowDefinition;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using TextWrapping = System.Windows.TextWrapping;
using Thickness = System.Windows.Thickness;
using ToolTipService = System.Windows.Controls.ToolTipService;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf;

partial class ErrorListing : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Border border;
    internal TextBlock tbTitle;
    internal TextBlock tbChybovaZprava;
    internal TextBlock tbCollapse;
    internal global::System.Windows.Controls.ToolTip ttCollapse;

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
        border ??= new();
        tbTitle ??= new();
        tbChybovaZprava ??= new();
        tbCollapse ??= new();
        ttCollapse ??= new();
        UiXaml.Detach(border, tbTitle, tbChybovaZprava, tbCollapse, ttCollapse);
        UiXaml.Register(this, "border", border);
        UiXaml.Set(border, Border.BorderThicknessProperty, new Thickness(2));
        UiXaml.Set(border, Border.BackgroundProperty, Brushes.White);
        var grid1 = new Grid();
        var grid2 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid2.RowDefinitions.Add(rowDefinition1);
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.MaxWidth = 512.0;
        columnDefinition1.Width = GridLength.Auto;
        grid2.ColumnDefinitions.Add(columnDefinition1);
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Vertical;
        Grid.SetColumn(stackPanel1, 0);
        Grid.SetRow(stackPanel1, 0);
        UiXaml.Register(this, "tbTitle", tbTitle);
        UiXaml.Set(tbTitle, TextBlock.MarginProperty, new Thickness(10));
        UiXaml.Set(tbTitle, TextBlock.FontSizeProperty, 28.0);
        UiXaml.Set(tbTitle, TextBlock.FontWeightProperty, FontWeights.Light);
        UiXaml.Set(tbTitle, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tbTitle, TextBlock.TextProperty, "");
        stackPanel1.Children.Add(tbTitle);
        UiXaml.Register(this, "tbChybovaZprava", tbChybovaZprava);
        UiXaml.Set(tbChybovaZprava, TextBlock.MarginProperty, new Thickness(10, 0, 10, 0));
        UiXaml.Set(tbChybovaZprava, TextBlock.FontSizeProperty, 15.0);
        UiXaml.Set(tbChybovaZprava, TextBlock.FontWeightProperty, FontWeights.Light);
        UiXaml.Set(tbChybovaZprava, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tbChybovaZprava, TextBlock.TextProperty, "");
        stackPanel1.Children.Add(tbChybovaZprava);
        UiXaml.Register(this, "tbCollapse", tbCollapse);
        UiXaml.Set(tbCollapse, TextBlock.MarginProperty, new Thickness(10, 10, 10, 0));
        UiXaml.Set(tbCollapse, TextBlock.TextProperty, "...");
        UiXaml.Set(tbCollapse, TextBlock.FontSizeProperty, 15.0);
        UiXaml.Set(tbCollapse, TextBlock.FontWeightProperty, FontWeights.Light);
        UiXaml.Register(this, "ttCollapse", ttCollapse);
        UiXaml.Set(ttCollapse, global::System.Windows.Controls.ToolTip.FontSizeProperty, 10.0);
        ToolTipService.SetToolTip(tbCollapse, ttCollapse);
        stackPanel1.Children.Add(tbCollapse);
        var stackPanel2 = new StackPanel();
        stackPanel2.Margin = new Thickness(0);
        stackPanel2.HorizontalAlignment = global::System.Windows.HorizontalAlignment.Left;
        stackPanel2.Orientation = Orientation.Horizontal;
        var button1 = new Button();
        button1.Content = "OK";
        button1.Width = 90.0;
        button1.Margin = new Thickness(10);
        button1.Click -= OnClickOK;
        button1.Click += OnClickOK;
        stackPanel2.Children.Add(button1);
        stackPanel1.Children.Add(stackPanel2);
        grid2.Children.Add(stackPanel1);
        grid1.Children.Add(grid2);
        border.Child = grid1;
        this.Content = border;
    }
}
