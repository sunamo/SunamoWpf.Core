// UI of NotificationUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using TextBox = System.Windows.Controls.TextBox;
using UserControl = System.Windows.Controls.UserControl;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace WpfApp2;

partial class NotificationUC : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal TextBox grid;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        grid ??= new();
        UiXaml.Detach(grid);
        UiXaml.Set(this, UserControl.HeightProperty, 450.0);
        UiXaml.Set(this, UserControl.WidthProperty, 800.0);
        UiXaml.Register(this, "grid", grid);
        this.Content = grid;
    }
}
