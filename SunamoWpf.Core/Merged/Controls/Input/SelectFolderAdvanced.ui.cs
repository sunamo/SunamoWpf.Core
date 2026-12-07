// UI of SelectFolderAdvanced is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using CheckBox = System.Windows.Controls.CheckBox;
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Orientation = System.Windows.Controls.Orientation;
using RowDefinition = System.Windows.Controls.RowDefinition;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class SelectFolderAdvanced : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal global::SunamoWpf.Controls.Input.SelectFolder selectFolder;
    internal global::SunamoWpf.Controls.DialogButtons cDialogButtons;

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
        selectFolder ??= new();
        cDialogButtons ??= new();
        UiXaml.Detach(selectFolder, cDialogButtons);
        var grid1 = new Grid();
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = GridLength.Auto;
        grid1.RowDefinitions.Add(rowDefinition2);
        UiXaml.Register(this, "selectFolder", selectFolder);
        selectFolder.FolderChanged -= OnSelectFolderChanged;
        selectFolder.FolderChanged += OnSelectFolderChanged;
        grid1.Children.Add(selectFolder);
        UiXaml.Register(this, "cDialogButtons", cDialogButtons);
        Grid.SetRow(cDialogButtons, 1);
        cDialogButtons.ChangeDialogResult -= cDialogButtons_ChangeDialogResult;
        cDialogButtons.ChangeDialogResult += cDialogButtons_ChangeDialogResult;
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Vertical;
        var checkBox1 = new CheckBox();
        checkBox1.Content = "Don't ask again";
        checkBox1.Tag = "chbDontAskAgain";
        stackPanel1.Children.Add(checkBox1);
        var checkBox2 = new CheckBox();
        checkBox2.Content = "Files from subfolders";
        checkBox2.Tag = "chbFilesFromSubfolders";
        stackPanel1.Children.Add(checkBox2);
        var grid2 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = GridLength.Auto;
        grid2.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(1, GridUnitType.Star);
        grid2.ColumnDefinitions.Add(columnDefinition2);
        var textBlock1 = new TextBlock();
        textBlock1.Text = " Masc: ";
        grid2.Children.Add(textBlock1);
        var textBox1 = new TextBox();
        Grid.SetColumn(textBox1, 1);
        textBox1.Tag = "txtMasc";
        grid2.Children.Add(textBox1);
        stackPanel1.Children.Add(grid2);
        cDialogButtons.CustomControl = stackPanel1;
        grid1.Children.Add(cDialogButtons);
        this.Content = grid1;
    }

    /// <summary>Adapts the two-argument folder event to the handler that takes only the folder.</summary>
    private void OnSelectFolderChanged(object sender, string folder)
    {
        selectFolder_FolderChanged(folder);
    }
}
