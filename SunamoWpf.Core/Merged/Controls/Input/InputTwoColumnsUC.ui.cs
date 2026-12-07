// UI of InputTwoColumnsUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using UserControl = System.Windows.Controls.UserControl;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class InputTwoColumnsUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public TextBlock tb1;
    public TextBlock tb2;
    public TextBox txt1;
    public TextBox txt2;
    internal global::SunamoWpf.Controls.DialogButtons dialogButtons;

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
        tb1 ??= new();
        tb2 ??= new();
        txt1 ??= new();
        txt2 ??= new();
        dialogButtons ??= new();
        UiXaml.Detach(tb1, tb2, txt1, txt2, dialogButtons);
        UiXaml.Set(this, UserControl.MinHeightProperty, 400.0);
        UiXaml.Set(this, UserControl.MinWidthProperty, 800.0);
        var grid1 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = new GridLength(1, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition2);
        var rowDefinition3 = new RowDefinition();
        rowDefinition3.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition3);
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(50, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(50, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        UiXaml.Register(this, "tb1", tb1);
        Grid.SetRow(tb1, 0);
        Grid.SetColumn(tb1, 0);
        UiXaml.Set(tb1, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(tb1, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        grid1.Children.Add(tb1);
        UiXaml.Register(this, "tb2", tb2);
        Grid.SetRow(tb2, 0);
        Grid.SetColumn(tb2, 1);
        UiXaml.Set(tb2, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(tb2, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        grid1.Children.Add(tb2);
        UiXaml.Register(this, "txt1", txt1);
        Grid.SetRow(txt1, 1);
        Grid.SetColumn(txt1, 0);
        UiXaml.Set(txt1, TextBox.AcceptsReturnProperty, true);
        grid1.Children.Add(txt1);
        UiXaml.Register(this, "txt2", txt2);
        Grid.SetRow(txt2, 1);
        Grid.SetColumn(txt2, 2);
        UiXaml.Set(txt2, TextBox.AcceptsReturnProperty, true);
        grid1.Children.Add(txt2);
        UiXaml.Register(this, "dialogButtons", dialogButtons);
        Grid.SetRow(dialogButtons, 2);
        Grid.SetColumnSpan(dialogButtons, 2);
        dialogButtons.IsEnabledBtnOk = true;
        grid1.Children.Add(dialogButtons);
        this.Content = grid1;
    }
}
