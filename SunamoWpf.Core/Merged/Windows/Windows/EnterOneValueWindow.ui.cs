// UI of EnterOneValueWindow is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Window = System.Windows.Window;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf;

partial class EnterOneValueWindow : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public global::SunamoWpf.Controls.Input.EnterOneValueUC enterOneValueUC;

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
        enterOneValueUC ??= new();
        UiXaml.Detach(enterOneValueUC);
        UiXaml.Set(this, Window.SizeToContentProperty, global::System.Windows.SizeToContent.WidthAndHeight);
        UiXaml.Set(this, Window.WidthProperty, 400.0);
        UiXaml.Set(this, Window.HeightProperty, 150.0);
        UiXaml.Register(this, "enterOneValueUC", enterOneValueUC);
        this.Content = enterOneValueUC;
    }
}
