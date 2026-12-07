// UI of LoggerUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Border = System.Windows.Controls.Border;
using Brushes = System.Windows.Media.Brushes;
using Button = System.Windows.Controls.Button;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Orientation = System.Windows.Controls.Orientation;
using RowDefinition = System.Windows.Controls.RowDefinition;
using ScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Setter = System.Windows.Setter;
using StackPanel = System.Windows.Controls.StackPanel;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Collections;

partial class LoggerUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel spButtons;
    internal Button BtnCopyToClipboard;
    internal Button BtnClear;
    internal ScrollViewer lbLogsSV;
    public StackPanel lbLogs;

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
        spButtons ??= new();
        BtnCopyToClipboard ??= new();
        BtnClear ??= new();
        lbLogsSV ??= new();
        lbLogs ??= new();
        UiXaml.Detach(spButtons, BtnCopyToClipboard, BtnClear, lbLogsSV, lbLogs);
        var style1 = new global::System.Windows.Style(typeof(Button));
        var setter1 = new Setter(Button.WidthProperty, 25.0);
        style1.Setters.Add(setter1);
        var setter2 = new Setter(Button.HeightProperty, 25.0);
        style1.Setters.Add(setter2);
        this.Resources[typeof(Button)] = style1;
        var border1 = new Border();
        border1.BorderBrush = Brushes.Red;
        border1.BorderThickness = new Thickness(5);
        var grid1 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = new GridLength(1, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition2);
        UiXaml.Register(this, "spButtons", spButtons);
        UiXaml.Set(spButtons, StackPanel.OrientationProperty, Orientation.Horizontal);
        spButtons.Children.Clear();
        UiXaml.Register(this, "BtnCopyToClipboard", BtnCopyToClipboard);
        BtnCopyToClipboard.Click -= BtnCopyToClipboard_Click;
        BtnCopyToClipboard.Click += BtnCopyToClipboard_Click;
        spButtons.Children.Add(BtnCopyToClipboard);
        UiXaml.Register(this, "BtnClear", BtnClear);
        BtnClear.Click -= BtnClear_Click;
        BtnClear.Click += BtnClear_Click;
        spButtons.Children.Add(BtnClear);
        grid1.Children.Add(spButtons);
        UiXaml.Register(this, "lbLogsSV", lbLogsSV);
        Grid.SetRow(lbLogsSV, 1);
        UiXaml.Set(lbLogsSV, ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Visible);
        UiXaml.Register(this, "lbLogs", lbLogs);
        lbLogsSV.Content = lbLogs;
        grid1.Children.Add(lbLogsSV);
        border1.Child = grid1;
        this.Content = border1;
    }
}
