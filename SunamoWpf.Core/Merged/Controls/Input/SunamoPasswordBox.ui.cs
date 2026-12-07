// UI of SunamoPasswordBox is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using Orientation = System.Windows.Controls.Orientation;
using PasswordBox = System.Windows.Controls.PasswordBox;
using RowDefinition = System.Windows.Controls.RowDefinition;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Input;

partial class SunamoPasswordBox : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public PasswordBox txtPassword;
    internal StackPanel spShowPassword;
    internal Button btnShowPassword;
    internal TextBlock txtShowPassword;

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
        txtPassword ??= new();
        spShowPassword ??= new();
        btnShowPassword ??= new();
        txtShowPassword ??= new();
        UiXaml.Detach(txtPassword, spShowPassword, btnShowPassword, txtShowPassword);
        var grid1 = new Grid();
        grid1.HorizontalAlignment = global::System.Windows.HorizontalAlignment.Stretch;
        grid1.VerticalAlignment = global::System.Windows.VerticalAlignment.Stretch;
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition2);
        UiXaml.Register(this, "txtPassword", txtPassword);
        UiXaml.Set(txtPassword, PasswordBox.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Stretch);
        txtPassword.PasswordChanged -= PasswordBox_PasswordChanged;
        txtPassword.PasswordChanged += PasswordBox_PasswordChanged;
        UiXaml.Set(txtPassword, PasswordBox.HeightProperty, 22.0);
        grid1.Children.Add(txtPassword);
        UiXaml.Register(this, "spShowPassword", spShowPassword);
        UiXaml.Set(spShowPassword, StackPanel.OrientationProperty, Orientation.Horizontal);
        Grid.SetRow(spShowPassword, 1);
        UiXaml.Set(spShowPassword, StackPanel.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Stretch);
        spShowPassword.Children.Clear();
        UiXaml.Register(this, "btnShowPassword", btnShowPassword);
        UiXaml.Set(btnShowPassword, Button.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        btnShowPassword.Click -= Button_Click;
        btnShowPassword.Click += Button_Click;
        spShowPassword.Children.Add(btnShowPassword);
        UiXaml.Register(this, "txtShowPassword", txtShowPassword);
        UiXaml.Set(txtShowPassword, TextBlock.MarginProperty, new Thickness(5));
        spShowPassword.Children.Add(txtShowPassword);
        grid1.Children.Add(spShowPassword);
        this.Content = grid1;
    }
}
