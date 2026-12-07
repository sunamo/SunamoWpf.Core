// UI of ResultButtons is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using Grid = System.Windows.Controls.Grid;
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class ResultButtons : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel sp;
    public StackPanel spCustom;
    internal Button btnCopyToClipboard;
    internal Button btnAllRight;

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
        sp ??= new();
        spCustom ??= new();
        btnCopyToClipboard ??= new();
        btnAllRight ??= new();
        UiXaml.Detach(sp, spCustom, btnCopyToClipboard, btnAllRight);
        var grid1 = new Grid();
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(sp, StackPanel.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        UiXaml.Set(sp, StackPanel.OrientationProperty, Orientation.Horizontal);
        sp.Children.Clear();
        UiXaml.Register(this, "spCustom", spCustom);
        sp.Children.Add(spCustom);
        UiXaml.Register(this, "btnCopyToClipboard", btnCopyToClipboard);
        UiXaml.Set(btnCopyToClipboard, Button.MarginProperty, new Thickness(10));
        btnCopyToClipboard.Click -= btnCopyToClipboard_Click;
        btnCopyToClipboard.Click += btnCopyToClipboard_Click;
        sp.Children.Add(btnCopyToClipboard);
        UiXaml.Register(this, "btnAllRight", btnAllRight);
        UiXaml.Set(btnAllRight, Button.MarginProperty, new Thickness(10));
        btnAllRight.Click -= btnAllRight_Click;
        btnAllRight.Click += btnAllRight_Click;
        sp.Children.Add(btnAllRight);
        grid1.Children.Add(sp);
        this.Content = grid1;
    }
}
