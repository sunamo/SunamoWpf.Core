// UI of CompareInCheckBoxListUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBlock = System.Windows.Controls.TextBlock;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Collections;

partial class CompareInCheckBoxListUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal RowDefinition r0;
    internal RowDefinition r1;
    public global::SunamoWpf.Controls.Collections.CheckBoxListUC chblAutoYes;
    internal global::SunamoWpf.Controls.Collections.CheckBoxListUC chblManuallyYes;
    internal global::SunamoWpf.Controls.Collections.CheckBoxListUC chblManuallyNo;
    internal global::SunamoWpf.Controls.Collections.CheckBoxListUC chblAutoNo;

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
        r0 ??= new();
        r1 ??= new();
        chblAutoYes ??= new();
        chblManuallyYes ??= new();
        chblManuallyNo ??= new();
        chblAutoNo ??= new();
        UiXaml.Detach(r0, r1, chblAutoYes, chblManuallyYes, chblManuallyNo, chblAutoNo);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(25, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(25, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = new GridLength(25, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition3);
        var columnDefinition4 = new ColumnDefinition();
        columnDefinition4.Width = new GridLength(25, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition4);
        UiXaml.Register(this, "r0", r0);
        UiXaml.Set(r0, RowDefinition.HeightProperty, GridLength.Auto);
        grid1.RowDefinitions.Add(r0);
        UiXaml.Register(this, "r1", r1);
        UiXaml.Set(r1, RowDefinition.HeightProperty, new GridLength(1, GridUnitType.Star));
        grid1.RowDefinitions.Add(r1);
        var textBlock1 = new TextBlock();
        textBlock1.Inlines.Add("Auto yes");
        grid1.Children.Add(textBlock1);
        var textBlock2 = new TextBlock();
        Grid.SetColumn(textBlock2, 1);
        textBlock2.Inlines.Add("Manually yes");
        grid1.Children.Add(textBlock2);
        var textBlock3 = new TextBlock();
        Grid.SetColumn(textBlock3, 2);
        textBlock3.Inlines.Add("Manually no");
        grid1.Children.Add(textBlock3);
        var textBlock4 = new TextBlock();
        Grid.SetColumn(textBlock4, 3);
        textBlock4.Inlines.Add("Auto no");
        grid1.Children.Add(textBlock4);
        UiXaml.Register(this, "chblAutoYes", chblAutoYes);
        Grid.SetColumn(chblAutoYes, 0);
        Grid.SetRow(chblAutoYes, 1);
        UiXaml.Set(chblAutoYes, global::SunamoWpf.Controls.Collections.CheckBoxListUC.HorizontalContentAlignmentProperty, global::System.Windows.HorizontalAlignment.Stretch);
        UiXaml.Set(chblAutoYes, global::SunamoWpf.Controls.Collections.CheckBoxListUC.VerticalContentAlignmentProperty, global::System.Windows.VerticalAlignment.Stretch);
        grid1.Children.Add(chblAutoYes);
        UiXaml.Register(this, "chblManuallyYes", chblManuallyYes);
        Grid.SetColumn(chblManuallyYes, 1);
        Grid.SetRow(chblManuallyYes, 1);
        grid1.Children.Add(chblManuallyYes);
        UiXaml.Register(this, "chblManuallyNo", chblManuallyNo);
        Grid.SetColumn(chblManuallyNo, 2);
        Grid.SetRow(chblManuallyNo, 1);
        grid1.Children.Add(chblManuallyNo);
        UiXaml.Register(this, "chblAutoNo", chblAutoNo);
        Grid.SetColumn(chblAutoNo, 3);
        Grid.SetRow(chblAutoNo, 1);
        grid1.Children.Add(chblAutoNo);
        this.Content = grid1;
    }
}
