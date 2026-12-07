using FrameworkElement = System.Windows.FrameworkElement;
// UI of CheckBoxListUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Binding = System.Windows.Data.Binding;
using CheckBox = System.Windows.Controls.CheckBox;
using DataTemplate = System.Windows.DataTemplate;
using DataTrigger = System.Windows.DataTrigger;
using FrameworkElementFactory = System.Windows.FrameworkElementFactory;
using ListBox = System.Windows.Controls.ListBox;
using ListBoxItem = System.Windows.Controls.ListBoxItem;
using Orientation = System.Windows.Controls.Orientation;
using RoutedEventHandler = System.Windows.RoutedEventHandler;
using ScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Setter = System.Windows.Setter;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBox = System.Windows.Controls.TextBox;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Collections;

partial class CheckBoxListUC : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public StackPanel sp;
    internal TextBox searchTextBox;
    internal ListBox lb2;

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
        sp ??= new();
        searchTextBox ??= new();
        lb2 ??= new();
        UiXaml.Detach(sp, searchTextBox, lb2);
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.OrientationProperty, Orientation.Vertical);
        sp.Children.Clear();
        UiXaml.Register(this, "searchTextBox", searchTextBox);
        sp.Children.Add(searchTextBox);
        UiXaml.Register(this, "lb2", lb2);
        ScrollViewer.SetVerticalScrollBarVisibility(lb2, ScrollBarVisibility.Visible);
        ScrollViewer.SetCanContentScroll(lb2, true);
        var style1 = new global::System.Windows.Style(typeof(ListBoxItem));
        var setter1 = new Setter(ListBoxItem.VerticalContentAlignmentProperty, global::System.Windows.VerticalAlignment.Stretch);
        style1.Setters.Add(setter1);
        var dataTrigger1 = new DataTrigger { Binding = new Binding("IsActive"), Value = false };
        var setter2 = new Setter(ListBoxItem.VisibilityProperty, global::System.Windows.Visibility.Collapsed);
        dataTrigger1.Setters.Add(setter2);
        style1.Triggers.Add(dataTrigger1);
        lb2.ItemContainerStyle = style1;
        var dataTemplate1 = new DataTemplate();
        var factory1 = new FrameworkElementFactory(typeof(CheckBox));
        factory1.SetBinding(CheckBox.IsCheckedProperty, new Binding("IsChecked"));
        factory1.SetBinding(CheckBox.TagProperty, new Binding("Tag"));
        factory1.SetBinding(CheckBox.ContentProperty, new Binding("Content"));
        factory1.SetBinding(CheckBox.VisibilityProperty, new Binding("Visibility"));
        factory1.SetBinding(CheckBox.HeightProperty, new Binding("Height"));
        factory1.AddHandler(FrameworkElement.LoadedEvent, new RoutedEventHandler(OnItemCheckBoxLoaded));
        dataTemplate1.VisualTree = factory1;
        lb2.ItemTemplate = dataTemplate1;
        sp.Children.Add(lb2);
        this.Content = sp;
    }

    /// <summary>Hooks the check events once the item is loaded, so applying the initial binding does not raise them.</summary>
    private void OnItemCheckBoxLoaded(object sender, RoutedEventArgs eventArgs)
    {
        var checkBox = (CheckBox)sender;
        checkBox.Checked -= CheckBox_Checked;
        checkBox.Checked += CheckBox_Checked;
        checkBox.Unchecked -= CheckBox_Unchecked;
        checkBox.Unchecked += CheckBox_Unchecked;
    }
}
