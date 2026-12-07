// UI of XamlReaderWindow is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ComboBox = System.Windows.Controls.ComboBox;
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using Window = System.Windows.Window;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace WpfState.Tests;

partial class XamlReaderWindow : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel sp;
    internal ComboBox cb;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        sp ??= new();
        cb ??= new();
        UiXaml.Detach(sp, cb);
        UiXaml.Set(this, Window.TitleProperty, "XamlReaderWindow");
        UiXaml.Set(this, Window.HeightProperty, 450.0);
        UiXaml.Set(this, Window.WidthProperty, 800.0);
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.OrientationProperty, Orientation.Vertical);
        sp.Children.Clear();
        UiXaml.Register(this, "cb", cb);
        sp.Children.Add(cb);
        this.Content = sp;
    }
}
