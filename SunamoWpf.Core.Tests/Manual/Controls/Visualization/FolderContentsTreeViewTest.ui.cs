// UI of FolderContentsTreeViewTest is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Grid = System.Windows.Controls.Grid;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace Wpf.Tests.Controls.Visualization;

partial class FolderContentsTreeViewTest : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Grid host;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        host ??= new();
        UiXaml.Detach(host);
        var grid1 = new Grid();
        UiXaml.Register(this, "host", host);
        grid1.Children.Add(host);
        this.Content = grid1;
    }
}
