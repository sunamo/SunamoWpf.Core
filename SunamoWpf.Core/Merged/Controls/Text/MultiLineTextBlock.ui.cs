// UI of MultiLineTextBlock is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls;

partial class MultiLineTextBlock : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal StackPanel spLines;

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
        spLines ??= new();
        UiXaml.Detach(spLines);
        UiXaml.Register(this, "spLines", spLines);
        UiXaml.Set(spLines, StackPanel.OrientationProperty, Orientation.Vertical);
        this.Content = spLines;
    }
}
