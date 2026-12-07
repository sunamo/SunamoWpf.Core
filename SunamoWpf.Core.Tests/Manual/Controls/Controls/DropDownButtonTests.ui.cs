// UI of DropDownButtonTests is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Binding = System.Windows.Data.Binding;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using ContentControl = System.Windows.Controls.ContentControl;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using RowDefinition = System.Windows.Controls.RowDefinition;
using Thickness = System.Windows.Thickness;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace Wpf.Tests.Controls.Controls;

partial class DropDownButtonTests : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Grid grid;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        grid ??= new();
        UiXaml.Detach(grid);
        UiXaml.Register(this, "grid", grid);
        grid.ColumnDefinitions.Clear();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = GridLength.Auto;
        grid.ColumnDefinitions.Add(columnDefinition1);
        grid.RowDefinitions.Clear();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid.RowDefinitions.Add(rowDefinition1);
        grid.Children.Clear();
        var grid1 = new Grid();
        grid1.HorizontalAlignment = global::System.Windows.HorizontalAlignment.Stretch;
        grid1.VerticalAlignment = global::System.Windows.VerticalAlignment.Stretch;
        var dropDownButton1 = new global::SunamoWpf.Controls.Controls.DropDownButton();
        dropDownButton1.Margin = new Thickness(0, 4, 0, 4);
        dropDownButton1.HorizontalAlignment = global::System.Windows.HorizontalAlignment.Center;
        dropDownButton1.VerticalAlignment = global::System.Windows.VerticalAlignment.Center;
        dropDownButton1.SetResourceReference(global::SunamoWpf.Controls.Controls.DropDownButton.StyleProperty, "EllipseToggleButtonStyle");
        var contentControl1 = new ContentControl();
        contentControl1.SetResourceReference(ContentControl.ContentTemplateProperty, "PlusIcon");
        dropDownButton1.Content = contentControl1;
        var contextMenu1 = new global::System.Windows.Controls.ContextMenu();
        var suMenuItem1 = new global::SunamoWpf.Controls.Menu.SuMenuItem();
        suMenuItem1.SetBinding(global::SunamoWpf.Controls.Menu.SuMenuItem.CommandProperty, new Binding("AddCommand"));
        suMenuItem1.SetBinding(global::SunamoWpf.Controls.Menu.SuMenuItem.CommandParameterProperty, new Binding());
        suMenuItem1.Header = "Add";
        contextMenu1.Items.Add(suMenuItem1);
        var suMenuItem2 = new global::SunamoWpf.Controls.Menu.SuMenuItem();
        suMenuItem2.SetBinding(global::SunamoWpf.Controls.Menu.SuMenuItem.CommandProperty, new Binding("DeleteCommand"));
        suMenuItem2.SetBinding(global::SunamoWpf.Controls.Menu.SuMenuItem.CommandParameterProperty, new Binding());
        suMenuItem2.Header = "Delete";
        contextMenu1.Items.Add(suMenuItem2);
        var suMenuItem3 = new global::SunamoWpf.Controls.Menu.SuMenuItem();
        suMenuItem3.SetBinding(global::SunamoWpf.Controls.Menu.SuMenuItem.CommandProperty, new Binding("MoveCommand"));
        suMenuItem3.SetBinding(global::SunamoWpf.Controls.Menu.SuMenuItem.CommandParameterProperty, new Binding());
        suMenuItem3.Header = "Move";
        contextMenu1.Items.Add(suMenuItem3);
        dropDownButton1.Menu = contextMenu1;
        grid1.Children.Add(dropDownButton1);
        grid.Children.Add(grid1);
        this.Content = grid;
    }
}
