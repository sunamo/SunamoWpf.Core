// UI of ColorPicker is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Brushes = System.Windows.Media.Brushes;
using Grid = System.Windows.Controls.Grid;
using Orientation = System.Windows.Controls.Orientation;
using Rectangle = System.Windows.Shapes.Rectangle;
using Slider = System.Windows.Controls.Slider;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf;

partial class ColorPicker : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal TextBlock RTextBlock;
    internal Slider RSlider;
    internal TextBlock GTextBlock;
    internal Slider GSlider;
    internal TextBlock BTextBlock;
    internal Slider BSlider;
    internal TextBlock ATextBlock;
    internal Slider ASlider;
    internal Rectangle rectColor;
    internal TextBox htmlColor;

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
        RTextBlock ??= new();
        RSlider ??= new();
        GTextBlock ??= new();
        GSlider ??= new();
        BTextBlock ??= new();
        BSlider ??= new();
        ATextBlock ??= new();
        ASlider ??= new();
        rectColor ??= new();
        htmlColor ??= new();
        UiXaml.Detach(RTextBlock, RSlider, GTextBlock, GSlider, BTextBlock, BSlider, ATextBlock, ASlider, rectColor, htmlColor);
        var grid1 = new Grid();
        grid1.Margin = new Thickness(0);
        var stackPanel1 = new StackPanel();
        stackPanel1.Width = 345.0;
        stackPanel1.Margin = new Thickness(10, 5, 5, 5);
        var stackPanel2 = new StackPanel();
        stackPanel2.Orientation = Orientation.Vertical;
        UiXaml.Register(this, "RTextBlock", RTextBlock);
        UiXaml.Set(RTextBlock, TextBlock.FontSizeProperty, 20.0);
        UiXaml.Set(RTextBlock, TextBlock.ForegroundProperty, Brushes.Black);
        stackPanel2.Children.Add(RTextBlock);
        UiXaml.Register(this, "RSlider", RSlider);
        UiXaml.Set(RSlider, Slider.LargeChangeProperty, 5.0);
        UiXaml.Set(RSlider, Slider.MinimumProperty, 0.0);
        UiXaml.Set(RSlider, Slider.BorderBrushProperty, Brushes.Black);
        UiXaml.Set(RSlider, Slider.BorderThicknessProperty, new Thickness(1));
        UiXaml.Set(RSlider, Slider.MaximumProperty, 255.0);
        RSlider.ValueChanged -= Slider_ValueChanged;
        RSlider.ValueChanged += Slider_ValueChanged;
        UiXaml.Set(RSlider, Slider.WidthProperty, 325.0);
        UiXaml.Set(RSlider, Slider.MaxWidthProperty, 325.0);
        stackPanel2.Children.Add(RSlider);
        stackPanel1.Children.Add(stackPanel2);
        var stackPanel3 = new StackPanel();
        stackPanel3.Orientation = Orientation.Vertical;
        UiXaml.Register(this, "GTextBlock", GTextBlock);
        UiXaml.Set(GTextBlock, TextBlock.FontSizeProperty, 20.0);
        UiXaml.Set(GTextBlock, TextBlock.ForegroundProperty, Brushes.Black);
        stackPanel3.Children.Add(GTextBlock);
        UiXaml.Register(this, "GSlider", GSlider);
        UiXaml.Set(GSlider, Slider.MinimumProperty, 0.0);
        UiXaml.Set(GSlider, Slider.BorderThicknessProperty, new Thickness(1));
        UiXaml.Set(GSlider, Slider.LargeChangeProperty, 5.0);
        UiXaml.Set(GSlider, Slider.MaximumProperty, 255.0);
        GSlider.ValueChanged -= Slider_ValueChanged;
        GSlider.ValueChanged += Slider_ValueChanged;
        UiXaml.Set(GSlider, Slider.WidthProperty, 325.0);
        UiXaml.Set(GSlider, Slider.MaxWidthProperty, 325.0);
        stackPanel3.Children.Add(GSlider);
        stackPanel1.Children.Add(stackPanel3);
        var stackPanel4 = new StackPanel();
        stackPanel4.Orientation = Orientation.Vertical;
        UiXaml.Register(this, "BTextBlock", BTextBlock);
        UiXaml.Set(BTextBlock, TextBlock.FontSizeProperty, 20.0);
        UiXaml.Set(BTextBlock, TextBlock.ForegroundProperty, Brushes.Black);
        stackPanel4.Children.Add(BTextBlock);
        UiXaml.Register(this, "BSlider", BSlider);
        UiXaml.Set(BSlider, Slider.MinimumProperty, 0.0);
        UiXaml.Set(BSlider, Slider.BorderThicknessProperty, new Thickness(1));
        UiXaml.Set(BSlider, Slider.LargeChangeProperty, 1.0);
        UiXaml.Set(BSlider, Slider.MaximumProperty, 255.0);
        BSlider.ValueChanged -= Slider_ValueChanged;
        BSlider.ValueChanged += Slider_ValueChanged;
        UiXaml.Set(BSlider, Slider.WidthProperty, 325.0);
        UiXaml.Set(BSlider, Slider.MaxWidthProperty, 325.0);
        stackPanel4.Children.Add(BSlider);
        stackPanel1.Children.Add(stackPanel4);
        var stackPanel5 = new StackPanel();
        stackPanel5.Orientation = Orientation.Vertical;
        UiXaml.Register(this, "ATextBlock", ATextBlock);
        UiXaml.Set(ATextBlock, TextBlock.FontSizeProperty, 20.0);
        UiXaml.Set(ATextBlock, TextBlock.ForegroundProperty, Brushes.Black);
        stackPanel5.Children.Add(ATextBlock);
        UiXaml.Register(this, "ASlider", ASlider);
        UiXaml.Set(ASlider, Slider.MinimumProperty, 0.0);
        UiXaml.Set(ASlider, Slider.BorderThicknessProperty, new Thickness(1));
        UiXaml.Set(ASlider, Slider.LargeChangeProperty, 5.0);
        UiXaml.Set(ASlider, Slider.MaximumProperty, 255.0);
        ASlider.ValueChanged -= Slider_ValueChanged;
        ASlider.ValueChanged += Slider_ValueChanged;
        UiXaml.Set(ASlider, Slider.WidthProperty, 325.0);
        UiXaml.Set(ASlider, Slider.MaxWidthProperty, 325.0);
        stackPanel5.Children.Add(ASlider);
        stackPanel1.Children.Add(stackPanel5);
        var stackPanel6 = new StackPanel();
        stackPanel6.Orientation = Orientation.Horizontal;
        UiXaml.Register(this, "rectColor", rectColor);
        UiXaml.Set(rectColor, Rectangle.WidthProperty, 100.0);
        UiXaml.Set(rectColor, Rectangle.HeightProperty, 100.0);
        UiXaml.Set(rectColor, Rectangle.MarginProperty, new Thickness(0, 0, 0, 0));
        UiXaml.Set(rectColor, Rectangle.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Left);
        stackPanel6.Children.Add(rectColor);
        UiXaml.Register(this, "htmlColor", htmlColor);
        UiXaml.Set(htmlColor, TextBox.FontSizeProperty, 20.0);
        UiXaml.Set(htmlColor, TextBox.WidthProperty, 200.0);
        UiXaml.Set(htmlColor, TextBox.HeightProperty, 50.0);
        UiXaml.Set(htmlColor, TextBox.MarginProperty, new Thickness(5));
        htmlColor.KeyUp -= htmlColor_KeyUp;
        htmlColor.KeyUp += htmlColor_KeyUp;
        stackPanel6.Children.Add(htmlColor);
        stackPanel1.Children.Add(stackPanel6);
        grid1.Children.Add(stackPanel1);
        this.Content = grid1;
    }
}
