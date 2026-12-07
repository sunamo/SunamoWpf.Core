// UI of KeyboardHelperTests is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Grid = System.Windows.Controls.Grid;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace Wpf.Tests.UC;

partial class KeyboardHelperTests : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        var grid1 = new Grid();
        this.Content = grid1;
    }
}
