// UI of SelectOneValue is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using ComboBox = System.Windows.Controls.ComboBox;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBlock = System.Windows.Controls.TextBlock;
using TextWrapping = System.Windows.TextWrapping;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Input;

partial class SelectOneValue : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal TextBlock tbWhatEnter;
    public ComboBox cbEntered;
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
        tbWhatEnter ??= new();
        cbEntered ??= new();
        btnEnter ??= new();
        tbHint ??= new();
        UiXaml.Detach(tbWhatEnter, cbEntered, btnEnter, tbHint);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(1, GridUnitType.Star);
        columnDefinition1.MinWidth = 300.0;
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.MinWidth = 200.0;
        grid1.ColumnDefinitions.Add(columnDefinition2);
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
        UiXaml.Register(this, "tbWhatEnter", tbWhatEnter);
        UiXaml.Set(tbWhatEnter, TextBlock.TextProperty, "Lorem ipsum");
        Grid.SetRow(tbWhatEnter, 0);
        Grid.SetColumn(tbWhatEnter, 0);
        Grid.SetColumnSpan(tbWhatEnter, 2);
        UiXaml.Set(tbWhatEnter, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tbWhatEnter, TextBlock.MarginProperty, new Thickness(10, 5, 10, 0));
        grid1.Children.Add(tbWhatEnter);
        UiXaml.Register(this, "cbEntered", cbEntered);
        Grid.SetRow(cbEntered, 1);
        UiXaml.Set(cbEntered, ComboBox.FontSizeProperty, 20.0);
        UiXaml.Set(cbEntered, ComboBox.MarginProperty, new Thickness(10, 5, 10, 17));
        Grid.SetColumn(cbEntered, 0);
        grid1.Children.Add(cbEntered);
        UiXaml.Register(this, "btnEnter", btnEnter);
        Grid.SetColumn(btnEnter, 1);
        Grid.SetRow(btnEnter, 1);
        UiXaml.Set(btnEnter, Button.FontSizeProperty, 20.0);
        UiXaml.Set(btnEnter, Button.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Top);
        UiXaml.Set(btnEnter, Button.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Stretch);
        UiXaml.Set(btnEnter, Button.MarginProperty, new Thickness(10, 5, 10, 17));
        UiXaml.Set(btnEnter, Button.ContentProperty, "Enter");
        btnEnter.Click -= btnEnter_Click_1;
        btnEnter.Click += btnEnter_Click_1;
        grid1.Children.Add(btnEnter);
        UiXaml.Register(this, "tbHint", tbHint);
        Grid.SetRow(tbHint, 2);
        grid1.Children.Add(tbHint);
        this.Content = grid1;
    }
}
