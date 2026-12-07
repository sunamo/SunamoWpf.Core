// UI of SearchInUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Border = System.Windows.Controls.Border;
using Brushes = System.Windows.Media.Brushes;
using CheckBox = System.Windows.Controls.CheckBox;
using Colors = System.Windows.Media.Colors;
using CornerRadius = System.Windows.CornerRadius;
using GradientStop = System.Windows.Media.GradientStop;
using Grid = System.Windows.Controls.Grid;
using LinearGradientBrush = System.Windows.Media.LinearGradientBrush;
using Orientation = System.Windows.Controls.Orientation;
using Point = System.Windows.Point;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Text;

partial class SearchInUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Border b;
    internal Border mask;
    internal StackPanel spSearchInContent;
    public CheckBox chbSearchInContent;
    public TextBlock tb;
    public global::SunamoWpf.Controls.Collections.SunamoComboBox cbSearchInContentUC;
    public StackPanel spCustom;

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
        b ??= new();
        mask ??= new();
        spSearchInContent ??= new();
        chbSearchInContent ??= new();
        tb ??= new();
        cbSearchInContentUC ??= new();
        spCustom ??= new();
        UiXaml.Detach(b, mask, spSearchInContent, chbSearchInContent, tb, cbSearchInContentUC, spCustom);
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Horizontal;
        UiXaml.Register(this, "b", b);
        UiXaml.Set(b, Border.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Top);
        UiXaml.Set(b, Border.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Left);
        UiXaml.Set(b, Border.BorderBrushProperty, Brushes.Red);
        UiXaml.Set(b, Border.BorderThicknessProperty, new Thickness(1));
        UiXaml.Set(b, Border.CornerRadiusProperty, new CornerRadius(8));
        var grid1 = new Grid();
        grid1.Margin = new Thickness(0, 0, 10, 0);
        UiXaml.Register(this, "mask", mask);
        UiXaml.Set(mask, Border.CornerRadiusProperty, new CornerRadius(7));
        var linearGradientBrush1 = new LinearGradientBrush();
        linearGradientBrush1.StartPoint = UiXaml.Convert<Point>("0,0.5");
        linearGradientBrush1.EndPoint = UiXaml.Convert<Point>("1,0.5");
        var gradientStop1 = new GradientStop();
        gradientStop1.Color = Colors.Gray;
        gradientStop1.Offset = 0.0;
        linearGradientBrush1.GradientStops.Add(gradientStop1);
        var gradientStop2 = new GradientStop();
        gradientStop2.Color = Colors.Transparent;
        gradientStop2.Offset = 1.0;
        linearGradientBrush1.GradientStops.Add(gradientStop2);
        mask.Background = linearGradientBrush1;
        grid1.Children.Add(mask);
        UiXaml.Register(this, "spSearchInContent", spSearchInContent);
        UiXaml.Set(spSearchInContent, StackPanel.OrientationProperty, Orientation.Horizontal);
        spSearchInContent.Children.Clear();
        UiXaml.Register(this, "chbSearchInContent", chbSearchInContent);
        UiXaml.Set(chbSearchInContent, CheckBox.IsThreeStateProperty, false);
        UiXaml.Set(chbSearchInContent, CheckBox.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        spSearchInContent.Children.Add(chbSearchInContent);
        UiXaml.Register(this, "tb", tb);
        UiXaml.Set(tb, TextBlock.TextProperty, "Content");
        UiXaml.Set(tb, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        spSearchInContent.Children.Add(tb);
        UiXaml.Register(this, "cbSearchInContentUC", cbSearchInContentUC);
        UiXaml.Set(cbSearchInContentUC, global::SunamoWpf.Controls.Collections.SunamoComboBox.WidthProperty, 150.0);
        spSearchInContent.Children.Add(cbSearchInContentUC);
        grid1.Children.Add(spSearchInContent);
        b.Child = grid1;
        stackPanel1.Children.Add(b);
        UiXaml.Register(this, "spCustom", spCustom);
        UiXaml.Set(spCustom, StackPanel.OrientationProperty, Orientation.Horizontal);
        stackPanel1.Children.Add(spCustom);
        this.Content = stackPanel1;
    }
}
