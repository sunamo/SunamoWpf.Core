// UI of NotificationWindow is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Bold = System.Windows.Documents.Bold;
using Border = System.Windows.Controls.Border;
using Brushes = System.Windows.Media.Brushes;
using CornerRadius = System.Windows.CornerRadius;
using DoubleAnimationUsingKeyFrames = System.Windows.Media.Animation.DoubleAnimationUsingKeyFrames;
using EventTrigger = System.Windows.EventTrigger;
using Grid = System.Windows.Controls.Grid;
using KeyTime = System.Windows.Media.Animation.KeyTime;
using LineBreak = System.Windows.Documents.LineBreak;
using Point = System.Windows.Point;
using PropertyPath = System.Windows.PropertyPath;
using RoutedEvent = System.Windows.RoutedEvent;
using ScaleTransform = System.Windows.Media.ScaleTransform;
using SplineDoubleKeyFrame = System.Windows.Media.Animation.SplineDoubleKeyFrame;
using StackPanel = System.Windows.Controls.StackPanel;
using Storyboard = System.Windows.Media.Animation.Storyboard;
using TextBlock = System.Windows.Controls.TextBlock;
using TextWrapping = System.Windows.TextWrapping;
using Thickness = System.Windows.Thickness;
using Window = System.Windows.Window;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

partial class NotificationWindow : global::SunamoWpf.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    public StackPanel sp;
    public TextBlock tb;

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
        sp ??= new();
        tb ??= new();
        UiXaml.Detach(sp, tb);
        UiXaml.Set(this, Window.TitleProperty, "Notification Popup");
        UiXaml.Set(this, Window.WidthProperty, 300.0);
        UiXaml.Set(this, Window.SizeToContentProperty, global::System.Windows.SizeToContent.Height);
        UiXaml.Set(this, Window.WindowStyleProperty, global::System.Windows.WindowStyle.None);
        UiXaml.Set(this, Window.AllowsTransparencyProperty, true);
        UiXaml.Set(this, Window.BackgroundProperty, Brushes.Transparent);
        var grid1 = new Grid();
        grid1.RenderTransformOrigin = UiXaml.Convert<Point>("0,1");
        var border1 = new Border();
        border1.BorderThickness = new Thickness(1);
        border1.Background = Brushes.Beige;
        border1.BorderBrush = Brushes.Black;
        border1.CornerRadius = new CornerRadius(10);
        UiXaml.Register(this, "sp", sp);
        UiXaml.Set(sp, StackPanel.MarginProperty, new Thickness(20));
        sp.Children.Clear();
        UiXaml.Register(this, "tb", tb);
        UiXaml.Set(tb, TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        UiXaml.Set(tb, TextBlock.MarginProperty, new Thickness(5));
        tb.Inlines.Clear();
        var bold1 = new Bold();
        bold1.Inlines.Add("Notification data");
        tb.Inlines.Add(bold1);
        var lineBreak1 = new LineBreak();
        tb.Inlines.Add(lineBreak1);
        var lineBreak2 = new LineBreak();
        tb.Inlines.Add(lineBreak2);
        tb.Inlines.Add("Something just happened and you are being notified of it.");
        sp.Children.Add(tb);
        border1.Child = sp;
        grid1.Children.Add(border1);
        var eventTrigger1 = new EventTrigger();
        eventTrigger1.RoutedEvent = global::System.Windows.FrameworkElement.LoadedEvent;
        var beginStoryboard1 = new global::System.Windows.Media.Animation.BeginStoryboard();
        var storyboard1 = new Storyboard();
        var doubleAnimationUsingKeyFrames1 = new DoubleAnimationUsingKeyFrames();
        Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames1, new PropertyPath("(0).(1)", global::System.Windows.UIElement.RenderTransformProperty, ScaleTransform.ScaleYProperty));
        var splineDoubleKeyFrame1 = new SplineDoubleKeyFrame();
        splineDoubleKeyFrame1.KeyTime = UiXaml.Convert<KeyTime>("0:0:0");
        splineDoubleKeyFrame1.Value = 0.0;
        doubleAnimationUsingKeyFrames1.KeyFrames.Add(splineDoubleKeyFrame1);
        var splineDoubleKeyFrame2 = new SplineDoubleKeyFrame();
        splineDoubleKeyFrame2.KeyTime = UiXaml.Convert<KeyTime>("0:0:0.5");
        splineDoubleKeyFrame2.Value = 1.0;
        doubleAnimationUsingKeyFrames1.KeyFrames.Add(splineDoubleKeyFrame2);
        storyboard1.Children.Add(doubleAnimationUsingKeyFrames1);
        var doubleAnimationUsingKeyFrames2 = new DoubleAnimationUsingKeyFrames();
        Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames2, new PropertyPath("(0)", global::System.Windows.UIElement.OpacityProperty));
        var splineDoubleKeyFrame3 = new SplineDoubleKeyFrame();
        splineDoubleKeyFrame3.KeyTime = UiXaml.Convert<KeyTime>("0:0:2");
        splineDoubleKeyFrame3.Value = 1.0;
        doubleAnimationUsingKeyFrames2.KeyFrames.Add(splineDoubleKeyFrame3);
        var splineDoubleKeyFrame4 = new SplineDoubleKeyFrame();
        splineDoubleKeyFrame4.KeyTime = UiXaml.Convert<KeyTime>("0:0:4");
        splineDoubleKeyFrame4.Value = 0.0;
        doubleAnimationUsingKeyFrames2.KeyFrames.Add(splineDoubleKeyFrame4);
        storyboard1.Children.Add(doubleAnimationUsingKeyFrames2);
        beginStoryboard1.Storyboard = storyboard1;
        eventTrigger1.Actions.Add(beginStoryboard1);
        grid1.Triggers.Add(eventTrigger1);
        var scaleTransform1 = new ScaleTransform();
        scaleTransform1.ScaleY = 1.0;
        grid1.RenderTransform = scaleTransform1;
        this.Content = grid1;
    }
}
