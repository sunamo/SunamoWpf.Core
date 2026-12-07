// UI of DialogButtons is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class DialogButtons : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public Grid grid;
    public Button btnOk;
    public Button btnCancel;
    public Button btnApply;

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
        btnOk ??= new();
        btnCancel ??= new();
        btnApply ??= new();
        UiXaml.Detach(grid, btnOk, btnCancel, btnApply);
        UiXaml.Register(this, "grid", grid);
        grid.ColumnDefinitions.Clear();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(1, GridUnitType.Star);
        grid.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = GridLength.Auto;
        grid.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = GridLength.Auto;
        grid.ColumnDefinitions.Add(columnDefinition3);
        var columnDefinition4 = new ColumnDefinition();
        columnDefinition4.Width = GridLength.Auto;
        grid.ColumnDefinitions.Add(columnDefinition4);
        grid.Children.Clear();
        UiXaml.Register(this, "btnOk", btnOk);
        UiXaml.Set(btnOk, Button.ContentProperty, "OK");
        Grid.SetColumn(btnOk, 1);
        btnOk.Click -= btnOk_Click;
        btnOk.Click += btnOk_Click;
        UiXaml.Set(btnOk, Button.IsEnabledProperty, false);
        UiXaml.Set(btnOk, Button.MarginProperty, new Thickness(10));
        grid.Children.Add(btnOk);
        UiXaml.Register(this, "btnCancel", btnCancel);
        UiXaml.Set(btnCancel, Button.ContentProperty, "Cancel");
        Grid.SetColumn(btnCancel, 2);
        btnCancel.Click -= btnCancel_Click;
        btnCancel.Click += btnCancel_Click;
        UiXaml.Set(btnCancel, Button.MarginProperty, new Thickness(10));
        grid.Children.Add(btnCancel);
        UiXaml.Register(this, "btnApply", btnApply);
        UiXaml.Set(btnApply, Button.ContentProperty, "Apply");
        Grid.SetColumn(btnApply, 3);
        btnApply.Click -= btnApply_Click;
        btnApply.Click += btnApply_Click;
        UiXaml.Set(btnApply, Button.MarginProperty, new Thickness(10));
        UiXaml.Set(btnApply, Button.IsEnabledProperty, false);
        grid.Children.Add(btnApply);
        this.Content = grid;
    }
}
