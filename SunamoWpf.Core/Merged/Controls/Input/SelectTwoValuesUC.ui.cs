// UI of SelectTwoValues is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using ComboBox = System.Windows.Controls.ComboBox;
using Grid = System.Windows.Controls.Grid;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using TextWrapping = System.Windows.TextWrapping;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Input;

partial class SelectTwoValues : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public TextBlock tbWhatEnter1;
    public ComboBox cbEntered1;
    public TextBlock tbWhatEnter2;
    public ComboBox cbEntered2;
    internal Button btnEnter;
    public TextBlock tbHint;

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
        tbWhatEnter1 ??= new();
        cbEntered1 ??= new();
        tbWhatEnter2 ??= new();
        cbEntered2 ??= new();
        btnEnter ??= new();
        tbHint ??= new();
        UiXaml.Detach(tbWhatEnter1, cbEntered1, tbWhatEnter2, cbEntered2, btnEnter, tbHint);
        var stackPanel1 = new StackPanel();
        UiXaml.Register(this, "tbWhatEnter1", tbWhatEnter1);
        UiXaml.Set(tbWhatEnter1, TextBlock.TextProperty, "Lorem ipsum");
        Grid.SetRow(tbWhatEnter1, 0);
        UiXaml.Set(tbWhatEnter1, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tbWhatEnter1, TextBlock.MarginProperty, new Thickness(10, 5, 10, 0));
        stackPanel1.Children.Add(tbWhatEnter1);
        UiXaml.Register(this, "cbEntered1", cbEntered1);
        cbEntered1.KeyDown -= CbEntered1_KeyDown;
        cbEntered1.KeyDown += CbEntered1_KeyDown;
        Grid.SetRow(cbEntered1, 1);
        UiXaml.Set(cbEntered1, ComboBox.FontSizeProperty, 20.0);
        UiXaml.Set(cbEntered1, ComboBox.MarginProperty, new Thickness(10, 5, 10, 17));
        stackPanel1.Children.Add(cbEntered1);
        UiXaml.Register(this, "tbWhatEnter2", tbWhatEnter2);
        UiXaml.Set(tbWhatEnter2, TextBlock.TextProperty, "Lorem ipsum");
        Grid.SetRow(tbWhatEnter2, 1);
        UiXaml.Set(tbWhatEnter2, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tbWhatEnter2, TextBlock.MarginProperty, new Thickness(10, 5, 10, 0));
        stackPanel1.Children.Add(tbWhatEnter2);
        UiXaml.Register(this, "cbEntered2", cbEntered2);
        cbEntered2.KeyDown -= CbEntered2_KeyDown;
        cbEntered2.KeyDown += CbEntered2_KeyDown;
        Grid.SetRow(cbEntered2, 3);
        UiXaml.Set(cbEntered2, ComboBox.FontSizeProperty, 20.0);
        UiXaml.Set(cbEntered2, ComboBox.MarginProperty, new Thickness(10, 5, 10, 17));
        stackPanel1.Children.Add(cbEntered2);
        UiXaml.Register(this, "btnEnter", btnEnter);
        Grid.SetRow(btnEnter, 4);
        UiXaml.Set(btnEnter, Button.FontSizeProperty, 20.0);
        UiXaml.Set(btnEnter, Button.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(btnEnter, Button.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Right);
        UiXaml.Set(btnEnter, Button.MarginProperty, new Thickness(10, 5, 10, 17));
        UiXaml.Set(btnEnter, Button.ContentProperty, "Enter");
        btnEnter.Click -= BtnEnter_Click;
        btnEnter.Click += BtnEnter_Click;
        stackPanel1.Children.Add(btnEnter);
        UiXaml.Register(this, "tbHint", tbHint);
        Grid.SetRow(tbHint, 5);
        stackPanel1.Children.Add(tbHint);
        this.Content = stackPanel1;
    }
}
