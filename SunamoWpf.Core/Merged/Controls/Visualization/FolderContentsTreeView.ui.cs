// UI of FolderContentsTreeView is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Binding = System.Windows.Data.Binding;
using DataTemplate = System.Windows.DataTemplate;
using FrameworkElementFactory = System.Windows.FrameworkElementFactory;
using Grid = System.Windows.Controls.Grid;
using Image = System.Windows.Controls.Image;
using Orientation = System.Windows.Controls.Orientation;
using RelativeSource = System.Windows.Data.RelativeSource;
using RelativeSourceMode = System.Windows.Data.RelativeSourceMode;
using Setter = System.Windows.Setter;
using StackPanel = System.Windows.Controls.StackPanel;
using Stretch = System.Windows.Media.Stretch;
using TextBlock = System.Windows.Controls.TextBlock;
using Thickness = System.Windows.Thickness;
using TreeView = System.Windows.Controls.TreeView;
using TreeViewItem = System.Windows.Controls.TreeViewItem;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class FolderContentsTreeView : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public TreeView tv;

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
        tv ??= new();
        UiXaml.Detach(tv);
        var grid1 = new Grid();
        UiXaml.Register(this, "tv", tv);
        var style1 = new global::System.Windows.Style(typeof(TreeViewItem));
        var dataTemplate1 = new DataTemplate();
        var factory1 = new FrameworkElementFactory(typeof(StackPanel));
        factory1.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
        var factory2 = new FrameworkElementFactory(typeof(Image));
        factory2.Name = "img";
        factory2.SetValue(global::System.Windows.FrameworkElement.NameProperty, "img");
        factory2.SetValue(Image.WidthProperty, 20.0);
        factory2.SetValue(Image.HeightProperty, 20.0);
        factory2.SetValue(Image.StretchProperty, Stretch.Fill);
        factory2.SetBinding(Image.SourceProperty, new Binding("Tag") { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor) { AncestorType = typeof(TreeViewItem) }, Converter = global::SunamoWpf.Core._sunamo.HeaderToImageConverter.Instance });
        factory1.AppendChild(factory2);
        var factory3 = new FrameworkElementFactory(typeof(TextBlock));
        factory3.SetBinding(TextBlock.TextProperty, new Binding());
        factory3.SetValue(TextBlock.MarginProperty, new Thickness(5, 0, 5, 0));
        factory1.AppendChild(factory3);
        dataTemplate1.VisualTree = factory1;
        var setter1 = new Setter(TreeViewItem.HeaderTemplateProperty, dataTemplate1);
        style1.Setters.Add(setter1);
        tv.Resources[typeof(TreeViewItem)] = style1;
        grid1.Children.Add(tv);
        this.Content = grid1;
    }
}
