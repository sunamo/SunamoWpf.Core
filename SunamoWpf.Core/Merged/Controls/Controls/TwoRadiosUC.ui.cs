// UI of TwoRadiosUC is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Orientation = System.Windows.Controls.Orientation;
using RadioButton = System.Windows.Controls.RadioButton;
using StackPanel = System.Windows.Controls.StackPanel;
using UserControl = System.Windows.Controls.UserControl;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Controls.Controls;

partial class TwoRadiosUC : UserControl, global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal RadioButton rb1;
    internal RadioButton rb2;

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
        rb1 ??= new();
        rb2 ??= new();
        UiXaml.Detach(rb1, rb2);
        var stackPanel1 = new StackPanel();
        stackPanel1.Orientation = Orientation.Horizontal;
        UiXaml.Register(this, "rb1", rb1);
        UiXaml.Set(rb1, RadioButton.GroupNameProperty, "TwoRadiosUC");
        stackPanel1.Children.Add(rb1);
        UiXaml.Register(this, "rb2", rb2);
        UiXaml.Set(rb2, RadioButton.GroupNameProperty, "TwoRadiosUC");
        stackPanel1.Children.Add(rb2);
        this.Content = stackPanel1;
    }
}
