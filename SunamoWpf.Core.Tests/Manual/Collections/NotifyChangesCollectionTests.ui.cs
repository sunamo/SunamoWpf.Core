// UI of NotifyChangesCollectionTests is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Grid = System.Windows.Controls.Grid;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace Wpf.Tests.Collections;

partial class NotifyChangesCollectionTests : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal global::SunamoWpf.Controls.Collections.CheckBoxListUC chbl;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        chbl ??= new();
        UiXaml.Detach(chbl);
        var grid1 = new Grid();
        UiXaml.Register(this, "chbl", chbl);
        grid1.Children.Add(chbl);
        this.Content = grid1;
    }
}
