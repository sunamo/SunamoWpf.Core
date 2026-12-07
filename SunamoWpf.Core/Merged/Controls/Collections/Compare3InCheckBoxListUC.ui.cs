// UI of Compare3InCheckBoxListUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBlock = System.Windows.Controls.TextBlock;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Collections;

partial class Compare3InCheckBoxListUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal RowDefinition r0;
    internal RowDefinition r1;
    internal TextBlock tblAutoYes;
    internal TextBlock tblManuallyYes;
    internal TextBlock tblManuallyNo;
    public global::SunamoWpf.Controls.Collections.CheckBoxListUC chblAutoYes;
    internal global::SunamoWpf.Controls.Collections.CheckBoxListUC chblManuallyYes;
    internal global::SunamoWpf.Controls.Collections.CheckBoxListUC chblManuallyNo;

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
        tblAutoYes ??= new();
        tblManuallyYes ??= new();
        tblManuallyNo ??= new();
        chblAutoYes ??= new();
        chblManuallyYes ??= new();
        chblManuallyNo ??= new();
        UiXaml.Detach(r0, r1, tblAutoYes, tblManuallyYes, tblManuallyNo, chblAutoYes, chblManuallyYes, chblManuallyNo);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(33, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(33, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = new GridLength(33, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition3);
        UiXaml.Register(this, "r0", r0);
        UiXaml.Set(r0, RowDefinition.HeightProperty, GridLength.Auto);
        grid1.RowDefinitions.Add(r0);
        UiXaml.Register(this, "r1", r1);
        UiXaml.Set(r1, RowDefinition.HeightProperty, new GridLength(1, GridUnitType.Star));
        grid1.RowDefinitions.Add(r1);
        UiXaml.Register(this, "tblAutoYes", tblAutoYes);
        tblAutoYes.Inlines.Add("Only in left");
        grid1.Children.Add(tblAutoYes);
        UiXaml.Register(this, "tblManuallyYes", tblManuallyYes);
        Grid.SetColumn(tblManuallyYes, 1);
        tblManuallyYes.Inlines.Add("Only in right");
        grid1.Children.Add(tblManuallyYes);
        UiXaml.Register(this, "tblManuallyNo", tblManuallyNo);
        Grid.SetColumn(tblManuallyNo, 2);
        tblManuallyNo.Inlines.Add("Both");
        grid1.Children.Add(tblManuallyNo);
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
        this.Content = grid1;
    }
}
