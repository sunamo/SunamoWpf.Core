// UI of ImageButtons is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using Orientation = System.Windows.Controls.Orientation;
using Setter = System.Windows.Setter;
using StackPanel = System.Windows.Controls.StackPanel;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Buttons;

partial class ImageButtons : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel sp;
    public Button btnCopyToClipboard;
    public Button btnClear;
    public Button btnAdd;
    public Button btnSelectAll;
    public Button btnUnselectAll;
    internal StackPanel btnCustom;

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
        btnCopyToClipboard ??= new();
        btnClear ??= new();
        btnAdd ??= new();
        btnSelectAll ??= new();
        btnUnselectAll ??= new();
        btnCustom ??= new();
        UiXaml.Detach(sp, btnCopyToClipboard, btnClear, btnAdd, btnSelectAll, btnUnselectAll, btnCustom);
        var style1 = new global::System.Windows.Style(typeof(Button));
        var setter1 = new Setter(Button.MinHeightProperty, 16.0);
        style1.Setters.Add(setter1);
        var setter2 = new Setter(Button.MinWidthProperty, 16.0);
        style1.Setters.Add(setter2);
        this.Resources[typeof(Button)] = style1;
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.OrientationProperty, Orientation.Horizontal);
        sp.Children.Clear();
        UiXaml.Register(this, "btnCopyToClipboard", btnCopyToClipboard);
        btnCopyToClipboard.Click -= BtnCopyToClipboard_Click;
        btnCopyToClipboard.Click += BtnCopyToClipboard_Click;
        UiXaml.Set(btnCopyToClipboard, Button.MarginProperty, new Thickness(5));
        sp.Children.Add(btnCopyToClipboard);
        UiXaml.Register(this, "btnClear", btnClear);
        btnClear.Click -= BtnClear_Click;
        btnClear.Click += BtnClear_Click;
        UiXaml.Set(btnClear, Button.MarginProperty, new Thickness(5));
        sp.Children.Add(btnClear);
        UiXaml.Register(this, "btnAdd", btnAdd);
        btnAdd.Click -= BtnAdd_Click;
        btnAdd.Click += BtnAdd_Click;
        sp.Children.Add(btnAdd);
        UiXaml.Register(this, "btnSelectAll", btnSelectAll);
        btnSelectAll.Click -= BtnSelectAll_Click;
        btnSelectAll.Click += BtnSelectAll_Click;
        sp.Children.Add(btnSelectAll);
        UiXaml.Register(this, "btnUnselectAll", btnUnselectAll);
        btnUnselectAll.Click -= BtnUnselectAll_Click;
        btnUnselectAll.Click += BtnUnselectAll_Click;
        sp.Children.Add(btnUnselectAll);
        UiXaml.Register(this, "btnCustom", btnCustom);
        sp.Children.Add(btnCustom);
        this.Content = sp;
    }
}
