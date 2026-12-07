// UI of ProgressBarHelperTests is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Grid = System.Windows.Controls.Grid;
using ProgressBar = System.Windows.Controls.ProgressBar;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace Wpf.Tests.Helpers.Controls;

partial class ProgressBarHelperTests : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal ProgressBar pb;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        pb ??= new();
        UiXaml.Detach(pb);
        var grid1 = new Grid();
        UiXaml.Register(this, "pb", pb);
        grid1.Children.Add(pb);
        this.Content = grid1;
    }
}
