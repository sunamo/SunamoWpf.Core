// UI of ShowTextResult is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using RowDefinition = System.Windows.Controls.RowDefinition;
using ScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class ShowTextResult : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal RowDefinition rowGrowing;
    public TextBlock tbTitle;
    public TextBox txtResult;
    public global::SunamoWpf.Controls.ResultButtons resultButtons;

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
        rowGrowing ??= new();
        tbTitle ??= new();
        txtResult ??= new();
        resultButtons ??= new();
        UiXaml.Detach(rowGrowing, tbTitle, txtResult, resultButtons);
        var grid1 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition1);
        UiXaml.Register(this, "rowGrowing", rowGrowing);
        UiXaml.Set(rowGrowing, RowDefinition.HeightProperty, new GridLength(1, GridUnitType.Star));
        grid1.RowDefinitions.Add(rowGrowing);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = new GridLength(50);
        grid1.RowDefinitions.Add(rowDefinition2);
        UiXaml.Register(this, "tbTitle", tbTitle);
        grid1.Children.Add(tbTitle);
        UiXaml.Register(this, "txtResult", txtResult);
        Grid.SetRow(txtResult, 1);
        UiXaml.Set(txtResult, TextBox.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Auto);
        UiXaml.Set(txtResult, TextBox.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Auto);
        UiXaml.Set(txtResult, TextBox.AcceptsReturnProperty, true);
        UiXaml.Set(txtResult, TextBox.AcceptsTabProperty, true);
        grid1.Children.Add(txtResult);
        UiXaml.Register(this, "resultButtons", resultButtons);
        Grid.SetRow(resultButtons, 2);
        resultButtons.AllRightClick -= resultButtons_AllRightClick;
        resultButtons.AllRightClick += resultButtons_AllRightClick;
        resultButtons.CopyToClipboard -= resultButtons_CopyToClipboard;
        resultButtons.CopyToClipboard += resultButtons_CopyToClipboard;
        grid1.Children.Add(resultButtons);
        this.Content = grid1;
    }
}
