// UI of AwesomeFontTests is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Button = System.Windows.Controls.Button;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace Wpf.Tests;

partial class AwesomeFontTests : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal TextBlock tbAwesome;
    internal Button btn;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        tbAwesome ??= new();
        btn ??= new();
        UiXaml.Detach(tbAwesome, btn);
        var stackPanel1 = new StackPanel();
        UiXaml.Register(this, "tbAwesome", tbAwesome);
        stackPanel1.Children.Add(tbAwesome);
        UiXaml.Register(this, "btn", btn);
        stackPanel1.Children.Add(btn);
        this.Content = stackPanel1;
    }
}
