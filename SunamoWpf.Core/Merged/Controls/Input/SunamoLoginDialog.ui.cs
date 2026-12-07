// UI of LoginDialog is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Orientation = System.Windows.Controls.Orientation;
using RowDefinition = System.Windows.Controls.RowDefinition;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Input;

partial class LoginDialog : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public Grid grid;
    internal TextBlock tbLogin;
    internal TextBlock tbPw;
    internal CheckBox chbRememberLogin;
    internal TextBox txtLogin;
    public Grid gridSpb;
    internal global::SunamoWpf.Controls.Input.SunamoPasswordBox txtHeslo;
    internal CheckBox chbAutoLogin;
    internal Button btnLogin;
    internal Button btnForgetPassword;
    internal Button btnForgetLoginAndPassword;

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
        grid ??= new();
        tbLogin ??= new();
        tbPw ??= new();
        chbRememberLogin ??= new();
        txtLogin ??= new();
        gridSpb ??= new();
        txtHeslo ??= new();
        chbAutoLogin ??= new();
        btnLogin ??= new();
        btnForgetPassword ??= new();
        btnForgetLoginAndPassword ??= new();
        UiXaml.Detach(grid, tbLogin, tbPw, chbRememberLogin, txtLogin, gridSpb, txtHeslo, chbAutoLogin, btnLogin, btnForgetPassword, btnForgetLoginAndPassword);
        UiXaml.Register(this, "grid", grid);
        grid.RowDefinitions.Clear();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition2);
        grid.Children.Clear();
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Vertical;
        Grid.SetRow(stackPanel1, 0);
        var grid1 = new Grid();
        var rowDefinition3 = new RowDefinition();
        rowDefinition3.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition3);
        var rowDefinition4 = new RowDefinition();
        rowDefinition4.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition4);
        var rowDefinition5 = new RowDefinition();
        rowDefinition5.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition5);
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(50, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(50, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        UiXaml.Register(this, "tbLogin", tbLogin);
        UiXaml.Set(tbLogin, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Right);
        Grid.SetRow(tbLogin, 0);
        Grid.SetColumn(tbLogin, 0);
        UiXaml.Set(tbLogin, TextBlock.TextProperty, "Login:");
        UiXaml.Set(tbLogin, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        grid1.Children.Add(tbLogin);
        UiXaml.Register(this, "tbPw", tbPw);
        UiXaml.Set(tbPw, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Right);
        Grid.SetRow(tbPw, 1);
        Grid.SetColumn(tbPw, 0);
        UiXaml.Set(tbPw, TextBlock.TextProperty, "Password:");
        UiXaml.Set(tbPw, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        grid1.Children.Add(tbPw);
        UiXaml.Register(this, "chbRememberLogin", chbRememberLogin);
        UiXaml.Set(chbRememberLogin, CheckBox.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Right);
        Grid.SetRow(chbRememberLogin, 2);
        Grid.SetColumn(chbRememberLogin, 0);
        UiXaml.Set(chbRememberLogin, CheckBox.ContentProperty, "");
        UiXaml.Set(chbRememberLogin, CheckBox.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        grid1.Children.Add(chbRememberLogin);
        UiXaml.Register(this, "txtLogin", txtLogin);
        UiXaml.Set(txtLogin, TextBox.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Left);
        Grid.SetRow(txtLogin, 0);
        Grid.SetColumn(txtLogin, 1);
        UiXaml.Set(txtLogin, TextBox.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(txtLogin, TextBox.WidthProperty, 200.0);
        UiXaml.Set(txtLogin, TextBox.HeightProperty, 22.0);
        grid1.Children.Add(txtLogin);
        UiXaml.Register(this, "gridSpb", gridSpb);
        UiXaml.Set(gridSpb, Grid.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Left);
        Grid.SetRow(gridSpb, 1);
        Grid.SetColumn(gridSpb, 1);
        UiXaml.Set(gridSpb, Grid.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(gridSpb, Grid.WidthProperty, 200.0);
        gridSpb.Children.Clear();
        UiXaml.Register(this, "txtHeslo", txtHeslo);
        gridSpb.Children.Add(txtHeslo);
        grid1.Children.Add(gridSpb);
        UiXaml.Register(this, "chbAutoLogin", chbAutoLogin);
        UiXaml.Set(chbAutoLogin, CheckBox.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Left);
        Grid.SetRow(chbAutoLogin, 2);
        Grid.SetColumn(chbAutoLogin, 2);
        UiXaml.Set(chbAutoLogin, CheckBox.ContentProperty, "");
        UiXaml.Set(chbAutoLogin, CheckBox.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        grid1.Children.Add(chbAutoLogin);
        stackPanel1.Children.Add(grid1);
        grid.Children.Add(stackPanel1);
        var stackPanel2 = new StackPanel();
        stackPanel2.Orientation = Orientation.Horizontal;
        stackPanel2.HorizontalAlignment = global::System.Windows.HorizontalAlignment.Center;
        Grid.SetRow(stackPanel2, 1);
        UiXaml.Register(this, "btnLogin", btnLogin);
        UiXaml.Set(btnLogin, Button.ContentProperty, "Přihlásit");
        btnLogin.Click -= btnLogin_Click;
        btnLogin.Click += btnLogin_Click;
        stackPanel2.Children.Add(btnLogin);
        UiXaml.Register(this, "btnForgetPassword", btnForgetPassword);
        UiXaml.Set(btnForgetPassword, Button.ContentProperty, "Zapomenout heslo");
        btnForgetPassword.Click -= btnForgetPassword_Click;
        btnForgetPassword.Click += btnForgetPassword_Click;
        stackPanel2.Children.Add(btnForgetPassword);
        UiXaml.Register(this, "btnForgetLoginAndPassword", btnForgetLoginAndPassword);
        UiXaml.Set(btnForgetLoginAndPassword, Button.ContentProperty, "Zapomenout login i heslo");
        btnForgetLoginAndPassword.Click -= btnForgetLoginAndPassword_Click;
        btnForgetLoginAndPassword.Click += btnForgetLoginAndPassword_Click;
        stackPanel2.Children.Add(btnForgetLoginAndPassword);
        grid.Children.Add(stackPanel2);
        this.Content = grid;
    }
}
