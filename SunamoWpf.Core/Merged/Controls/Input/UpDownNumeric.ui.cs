// UI of UpDownNumeric is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using FontWeights = System.Windows.FontWeights;
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf;

partial class UpDownNumeric : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Button btnDecrement;
    internal TextBox txtValue;
    internal Button btnIncrement;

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
        btnDecrement ??= new();
        txtValue ??= new();
        btnIncrement ??= new();
        UiXaml.Detach(btnDecrement, txtValue, btnIncrement);
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Horizontal;
        UiXaml.Register(this, "btnDecrement", btnDecrement);
        btnDecrement.Click -= btnDecrement_Click_1;
        btnDecrement.Click += btnDecrement_Click_1;
        var textBlock1 = new TextBlock();
        textBlock1.FontWeight = FontWeights.Bold;
        textBlock1.Text = "-";
        btnDecrement.Content = textBlock1;
        stackPanel1.Children.Add(btnDecrement);
        UiXaml.Register(this, "txtValue", txtValue);
        txtValue.TextChanged -= txtValue_TextChanged_1;
        txtValue.TextChanged += txtValue_TextChanged_1;
        UiXaml.Set(txtValue, TextBox.HorizontalContentAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        stackPanel1.Children.Add(txtValue);
        UiXaml.Register(this, "btnIncrement", btnIncrement);
        btnIncrement.Click -= btnIncrement_Click_1;
        btnIncrement.Click += btnIncrement_Click_1;
        var textBlock2 = new TextBlock();
        textBlock2.FontWeight = FontWeights.Bold;
        textBlock2.Text = "+";
        btnIncrement.Content = textBlock2;
        stackPanel1.Children.Add(btnIncrement);
        this.Content = stackPanel1;
    }
}
