// UI of ApplicationDataSettingsTests is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using CheckBox = System.Windows.Controls.CheckBox;
using ComboBox = System.Windows.Controls.ComboBox;
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using Window = System.Windows.Window;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace WpfState.Tests;

partial class ApplicationDataSettingsTests : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel sp;
    internal ComboBox cb;
    internal CheckBox chb;
    internal global::SunamoWpf.Controls.Collections.CheckBoxListUC chbl;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        sp ??= new();
        cb ??= new();
        chb ??= new();
        chbl ??= new();
        UiXaml.Detach(sp, cb, chb, chbl);
        UiXaml.Set(this, Window.TitleProperty, "ApplicationDataSettingsTests");
        UiXaml.Set(this, Window.HeightProperty, 450.0);
        UiXaml.Set(this, Window.WidthProperty, 800.0);
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.OrientationProperty, Orientation.Vertical);
        sp.Children.Clear();
        UiXaml.Register(this, "cb", cb);
        UiXaml.Set(cb, ComboBox.IsEditableProperty, true);
        sp.Children.Add(cb);
        UiXaml.Register(this, "chb", chb);
        sp.Children.Add(chb);
        UiXaml.Register(this, "chbl", chbl);
        sp.Children.Add(chbl);
        this.Content = sp;
    }
}
