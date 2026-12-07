// UI of EnterOneValueUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using TextWrapping = System.Windows.TextWrapping;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Input;

partial class EnterOneValueUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal TextBlock tbWhatEnter;
    internal Grid gridGrowable;
    public TextBox txtEnteredText;
    public TextBlock tbHint;
    internal Grid grid2;
    public Button btnEnter;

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
        tbWhatEnter ??= new();
        gridGrowable ??= new();
        txtEnteredText ??= new();
        tbHint ??= new();
        grid2 ??= new();
        btnEnter ??= new();
        UiXaml.Detach(tbWhatEnter, gridGrowable, txtEnteredText, tbHint, grid2, btnEnter);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(1, GridUnitType.Star);
        columnDefinition1.MinWidth = 300.0;
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = new GridLength(35);
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = new GridLength(1, GridUnitType.Star);
        rowDefinition2.MinHeight = 55.0;
        grid1.RowDefinitions.Add(rowDefinition2);
        var rowDefinition3 = new RowDefinition();
        rowDefinition3.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition3);
        var rowDefinition4 = new RowDefinition();
        rowDefinition4.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition4);
        UiXaml.Register(this, "tbWhatEnter", tbWhatEnter);
        UiXaml.Set(tbWhatEnter, TextBlock.TextProperty, "Lorem ipsum");
        Grid.SetRow(tbWhatEnter, 0);
        Grid.SetColumn(tbWhatEnter, 0);
        Grid.SetColumnSpan(tbWhatEnter, 2);
        UiXaml.Set(tbWhatEnter, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tbWhatEnter, TextBlock.MarginProperty, new Thickness(10, 5, 10, 0));
        grid1.Children.Add(tbWhatEnter);
        UiXaml.Register(this, "gridGrowable", gridGrowable);
        Grid.SetRow(gridGrowable, 1);
        gridGrowable.ColumnDefinitions.Clear();
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = GridLength.Auto;
        gridGrowable.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = new GridLength(1, GridUnitType.Star);
        gridGrowable.ColumnDefinitions.Add(columnDefinition3);
        gridGrowable.Children.Clear();
        UiXaml.Register(this, "txtEnteredText", txtEnteredText);
        UiXaml.Set(txtEnteredText, TextBox.TagProperty, "txtEnteredText");
        txtEnteredText.KeyDown -= txtEnteredText_KeyDown_1;
        txtEnteredText.KeyDown += txtEnteredText_KeyDown_1;
        Grid.SetColumn(txtEnteredText, 1);
        UiXaml.Set(txtEnteredText, TextBox.FontSizeProperty, 20.0);
        UiXaml.Set(txtEnteredText, TextBox.MarginProperty, new Thickness(10, 5, 10, 17));
        gridGrowable.Children.Add(txtEnteredText);
        grid1.Children.Add(gridGrowable);
        UiXaml.Register(this, "tbHint", tbHint);
        Grid.SetRow(tbHint, 2);
        grid1.Children.Add(tbHint);
        UiXaml.Register(this, "grid2", grid2);
        Grid.SetRow(grid2, 2);
        grid2.RowDefinitions.Clear();
        var rowDefinition5 = new RowDefinition();
        rowDefinition5.Height = new GridLength(2);
        grid2.RowDefinitions.Add(rowDefinition5);
        var rowDefinition6 = new RowDefinition();
        rowDefinition6.Height = new GridLength(2);
        grid2.RowDefinitions.Add(rowDefinition6);
        grid1.Children.Add(grid2);
        UiXaml.Register(this, "btnEnter", btnEnter);
        Grid.SetColumn(btnEnter, 1);
        Grid.SetRow(btnEnter, 3);
        UiXaml.Set(btnEnter, Button.FontSizeProperty, 20.0);
        UiXaml.Set(btnEnter, Button.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Top);
        UiXaml.Set(btnEnter, Button.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Stretch);
        UiXaml.Set(btnEnter, Button.MarginProperty, new Thickness(10, 5, 10, 17));
        UiXaml.Set(btnEnter, Button.ContentProperty, "Enter");
        btnEnter.Click -= btnEnter_Click_1;
        btnEnter.Click += btnEnter_Click_1;
        grid1.Children.Add(btnEnter);
        this.Content = grid1;
    }
}
