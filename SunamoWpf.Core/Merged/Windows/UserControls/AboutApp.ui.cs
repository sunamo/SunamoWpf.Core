// UI of AboutApp is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Binding = System.Windows.Data.Binding;
using BindingMode = System.Windows.Data.BindingMode;
using Border = System.Windows.Controls.Border;
using Brushes = System.Windows.Media.Brushes;
using Button = System.Windows.Controls.Button;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using FontWeights = System.Windows.FontWeights;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBlock = System.Windows.Controls.TextBlock;
using TextWrapping = System.Windows.TextWrapping;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class AboutApp : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Border border;
    public Grid grid;
    internal TextBlock tbTitle;
    public TextBlock tbAboutApp;
    internal Button btnCheckNewVersion;
    internal TextBlock tbAnyFeedbackIsWelcome;

    internal AboutApp uc;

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
        uc = this;
        UiXaml.Register(this, "uc", this);
        border ??= new();
        grid ??= new();
        tbTitle ??= new();
        tbAboutApp ??= new();
        btnCheckNewVersion ??= new();
        tbAnyFeedbackIsWelcome ??= new();
        UiXaml.Detach(border, grid, tbTitle, tbAboutApp, btnCheckNewVersion, tbAnyFeedbackIsWelcome);
        UiXaml.Register(this, "border", border);
        UiXaml.Set(border, Border.BackgroundProperty, Brushes.LightBlue);
        UiXaml.Set(border, Border.BorderThicknessProperty, new Thickness(2));
        UiXaml.Register(this, "grid", grid);
        UiXaml.Set(grid, Grid.BackgroundProperty, Brushes.LightBlue);
        grid.RowDefinitions.Clear();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition2);
        var rowDefinition3 = new RowDefinition();
        rowDefinition3.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition3);
        var rowDefinition4 = new RowDefinition();
        rowDefinition4.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition4);
        var rowDefinition5 = new RowDefinition();
        rowDefinition5.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition5);
        grid.ColumnDefinitions.Clear();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = GridLength.Auto;
        columnDefinition1.SetBinding(ColumnDefinition.MaxWidthProperty, new Binding("MaxWidth") { ElementName = "uc", Mode = BindingMode.TwoWay });
        grid.ColumnDefinitions.Add(columnDefinition1);
        grid.Children.Clear();
        UiXaml.Register(this, "tbTitle", tbTitle);
        UiXaml.Set(tbTitle, TextBlock.MarginProperty, new Thickness(10, 0, 10, 10));
        Grid.SetRow(tbTitle, 0);
        UiXaml.Set(tbTitle, TextBlock.FontSizeProperty, 28.0);
        UiXaml.Set(tbTitle, TextBlock.FontWeightProperty, FontWeights.Light);
        UiXaml.Set(tbTitle, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tbTitle, TextBlock.TextProperty, "About app");
        grid.Children.Add(tbTitle);
        UiXaml.Register(this, "tbAboutApp", tbAboutApp);
        tbAboutApp.Uid = "tbAboutApp";
        UiXaml.Set(tbAboutApp, TextBlock.MarginProperty, new Thickness(10, 0, 10, 10));
        Grid.SetRow(tbAboutApp, 1);
        UiXaml.Set(tbAboutApp, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        tbAboutApp.SetBinding(TextBlock.MaxWidthProperty, new Binding("Tag") { ElementName = "uc", Mode = BindingMode.TwoWay });
        grid.Children.Add(tbAboutApp);
        UiXaml.Register(this, "btnCheckNewVersion", btnCheckNewVersion);
        Grid.SetRow(btnCheckNewVersion, 2);
        btnCheckNewVersion.Click -= btnCheckNewVersion_Click;
        btnCheckNewVersion.Click += btnCheckNewVersion_Click;
        grid.Children.Add(btnCheckNewVersion);
        UiXaml.Register(this, "tbAnyFeedbackIsWelcome", tbAnyFeedbackIsWelcome);
        tbAnyFeedbackIsWelcome.Uid = "tbAnyFeedbackIsWelcome";
        UiXaml.Set(tbAnyFeedbackIsWelcome, TextBlock.MarginProperty, new Thickness(10, 0, 10, 10));
        Grid.SetRow(tbAnyFeedbackIsWelcome, 3);
        UiXaml.Set(tbAnyFeedbackIsWelcome, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        tbAnyFeedbackIsWelcome.SetBinding(TextBlock.MaxWidthProperty, new Binding("Tag") { ElementName = "uc", Mode = BindingMode.TwoWay });
        grid.Children.Add(tbAnyFeedbackIsWelcome);
        border.Child = grid;
        this.Content = border;
    }
}
