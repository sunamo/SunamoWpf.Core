// UI of SettingsWindow is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using Thickness = System.Windows.Thickness;
using Window = System.Windows.Window;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace WpfState.Tests;

partial class SettingsWindow : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel sp;
    internal Button button2;
    internal TextBlock tb;

    internal SettingsWindow mw;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        mw = this;
        UiXaml.Register(this, "mw", this);
        sp ??= new();
        button2 ??= new();
        tb ??= new();
        UiXaml.Detach(sp, button2, tb);
        UiXaml.Set(this, Window.TitleProperty, "MainWindow");
        UiXaml.Set(this, Window.HeightProperty, 450.0);
        UiXaml.Set(this, Window.WidthProperty, 800.0);
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.OrientationProperty, Orientation.Vertical);
        sp.Children.Clear();
        UiXaml.Register(this, "button2", button2);
        UiXaml.Set(button2, Button.ContentProperty, "Set Title");
        button2.Click -= button2_Click;
        button2.Click += button2_Click;
        UiXaml.Set(button2, Button.MarginProperty, new Thickness(108, 40, 96, 114));
        sp.Children.Add(button2);
        UiXaml.Register(this, "tb", tb);
        UiXaml.Set(tb, TextBlock.HeightProperty, 23.0);
        UiXaml.Set(tb, TextBlock.TextProperty, "TextBlock");
        UiXaml.Set(tb, TextBlock.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Bottom);
        UiXaml.Set(tb, TextBlock.WidthProperty, 377.0);
        sp.Children.Add(tb);
        this.Content = sp;
    }
}
