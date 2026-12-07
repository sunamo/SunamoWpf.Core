// UI of CompareTwoIntegers is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using TextAlignment = System.Windows.TextAlignment;
using TextBlock = System.Windows.Controls.TextBlock;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class CompareTwoIntegers : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal TextBlock tbWhatComparing;
    internal TextBlock tbValue1;
    internal TextBlock tbCompare;
    internal TextBlock tbValue2;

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
        tbWhatComparing ??= new();
        tbValue1 ??= new();
        tbCompare ??= new();
        tbValue2 ??= new();
        UiXaml.Detach(tbWhatComparing, tbValue1, tbCompare, tbValue2);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition3);
        var columnDefinition4 = new ColumnDefinition();
        columnDefinition4.Width = GridLength.Auto;
        grid1.ColumnDefinitions.Add(columnDefinition4);
        UiXaml.Register(this, "tbWhatComparing", tbWhatComparing);
        Grid.SetColumn(tbWhatComparing, 0);
        UiXaml.Set(tbWhatComparing, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Left);
        UiXaml.Set(tbWhatComparing, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(tbWhatComparing, TextBlock.TextAlignmentProperty, TextAlignment.Left);
        grid1.Children.Add(tbWhatComparing);
        UiXaml.Register(this, "tbValue1", tbValue1);
        Grid.SetColumn(tbValue1, 1);
        UiXaml.Set(tbValue1, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        UiXaml.Set(tbValue1, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(tbValue1, TextBlock.TextAlignmentProperty, TextAlignment.Right);
        grid1.Children.Add(tbValue1);
        UiXaml.Register(this, "tbCompare", tbCompare);
        Grid.SetColumn(tbCompare, 2);
        UiXaml.Set(tbCompare, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        UiXaml.Set(tbCompare, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(tbCompare, TextBlock.TextAlignmentProperty, TextAlignment.Center);
        grid1.Children.Add(tbCompare);
        UiXaml.Register(this, "tbValue2", tbValue2);
        Grid.SetColumn(tbValue2, 3);
        UiXaml.Set(tbValue2, TextBlock.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        UiXaml.Set(tbValue2, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        UiXaml.Set(tbValue2, TextBlock.TextAlignmentProperty, TextAlignment.Left);
        grid1.Children.Add(tbValue2);
        this.Content = grid1;
    }
}
