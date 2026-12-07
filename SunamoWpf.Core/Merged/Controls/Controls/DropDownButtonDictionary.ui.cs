// UI of DropDownButtonDictionary is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using Binding = System.Windows.Data.Binding;
using ButtonBase = System.Windows.Controls.Primitives.ButtonBase;
using Canvas = System.Windows.Controls.Canvas;
using ContentControl = System.Windows.Controls.ContentControl;
using ContentPresenter = System.Windows.Controls.ContentPresenter;
using ControlTemplate = System.Windows.Controls.ControlTemplate;
using DataTemplate = System.Windows.DataTemplate;
using DynamicResourceExtension = System.Windows.DynamicResourceExtension;
using Ellipse = System.Windows.Shapes.Ellipse;
using FrameworkElementFactory = System.Windows.FrameworkElementFactory;
using Grid = System.Windows.Controls.Grid;
using RelativeSource = System.Windows.Data.RelativeSource;
using RelativeSourceMode = System.Windows.Data.RelativeSourceMode;
using ResourceDictionary = System.Windows.ResourceDictionary;
using Setter = System.Windows.Setter;
using TemplateBindingExtension = System.Windows.TemplateBindingExtension;
using Thickness = System.Windows.Thickness;
using ToggleButton = System.Windows.Controls.Primitives.ToggleButton;
using Trigger = System.Windows.Trigger;
using Viewbox = System.Windows.Controls.Viewbox;
using UiXaml = global::SunamoWpf.UiXaml;
using UiHotReload = global::SunamoWpf.UiHotReload;

namespace SunamoWpf.Merged.Controls.Controls;

public sealed partial class DropDownButtonDictionary : ResourceDictionary, global::SunamoWpf.IRebuildableUi
{
    public DropDownButtonDictionary()
    {
        BuildUi();
        UiHotReload.Register(this);
    }

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        Clear();
        MergedDictionaries.Clear();
        var style1 = new global::System.Windows.Style(typeof(ToggleButton));
        var setter1 = new Setter(ToggleButton.BackgroundProperty, new DynamicResourceExtension("ButtonBackground"));
        style1.Setters.Add(setter1);
        var setter2 = new Setter(ToggleButton.BorderBrushProperty, new DynamicResourceExtension("ButtonBorder"));
        style1.Setters.Add(setter2);
        var setter3 = new Setter(ToggleButton.BorderThicknessProperty, new Thickness(1));
        style1.Setters.Add(setter3);
        var setter4 = new Setter(ToggleButton.FocusVisualStyleProperty, null);
        style1.Setters.Add(setter4);
        var setter5 = new Setter(ToggleButton.ForegroundProperty, new DynamicResourceExtension("ButtonText"));
        style1.Setters.Add(setter5);
        var setter6 = new Setter(ToggleButton.HeightProperty, 20.0);
        style1.Setters.Add(setter6);
        var setter7 = new Setter(ToggleButton.HorizontalContentAlignmentProperty, global::System.Windows.HorizontalAlignment.Center);
        style1.Setters.Add(setter7);
        var setter8 = new Setter(ToggleButton.PaddingProperty, new Thickness(3));
        style1.Setters.Add(setter8);
        var controlTemplate1 = new ControlTemplate(typeof(ButtonBase));
        var factory1 = new FrameworkElementFactory(typeof(Grid));
        var factory2 = new FrameworkElementFactory(typeof(Ellipse));
        factory2.Name = "Chrome";
        factory2.SetValue(global::System.Windows.FrameworkElement.NameProperty, "Chrome");
        factory2.SetValue(Ellipse.WidthProperty, new TemplateBindingExtension(ButtonBase.WidthProperty));
        factory2.SetValue(Ellipse.HeightProperty, new TemplateBindingExtension(ButtonBase.HeightProperty));
        factory2.SetValue(Ellipse.FillProperty, new TemplateBindingExtension(ButtonBase.BackgroundProperty));
        factory2.SetValue(Ellipse.StrokeProperty, new TemplateBindingExtension(ButtonBase.BorderBrushProperty));
        factory2.SetValue(Ellipse.StrokeThicknessProperty, new TemplateBindingExtension(ButtonBase.BorderThicknessProperty));
        factory1.AppendChild(factory2);
        var factory3 = new FrameworkElementFactory(typeof(ContentPresenter));
        factory3.Name = "Presenter";
        factory3.SetValue(global::System.Windows.FrameworkElement.NameProperty, "Presenter");
        factory3.SetValue(ContentPresenter.MarginProperty, new TemplateBindingExtension(ButtonBase.PaddingProperty));
        factory3.SetValue(ContentPresenter.HorizontalAlignmentProperty, new TemplateBindingExtension(ButtonBase.HorizontalContentAlignmentProperty));
        factory3.SetValue(ContentPresenter.VerticalAlignmentProperty, new TemplateBindingExtension(ButtonBase.VerticalContentAlignmentProperty));
        factory3.SetValue(ContentPresenter.RecognizesAccessKeyProperty, true);
        factory3.SetValue(ContentPresenter.SnapsToDevicePixelsProperty, new TemplateBindingExtension(ButtonBase.SnapsToDevicePixelsProperty));
        factory1.AppendChild(factory3);
        controlTemplate1.VisualTree = factory1;
        var trigger1 = new Trigger { Property = ButtonBase.IsEnabledProperty, Value = false };
        var setter9 = new Setter(ButtonBase.ForegroundProperty, new DynamicResourceExtension("ButtonTextDisabled"));
        trigger1.Setters.Add(setter9);
        controlTemplate1.Triggers.Add(trigger1);
        var trigger2 = new Trigger { Property = ButtonBase.IsMouseOverProperty, Value = true };
        var setter10 = new Setter(ButtonBase.BackgroundProperty, new DynamicResourceExtension("ButtonBackgroundHover"));
        trigger2.Setters.Add(setter10);
        var setter11 = new Setter(ButtonBase.BorderBrushProperty, new DynamicResourceExtension("ButtonBorderHover"));
        trigger2.Setters.Add(setter11);
        var setter12 = new Setter(ButtonBase.ForegroundProperty, new DynamicResourceExtension("ButtonTextHover"));
        trigger2.Setters.Add(setter12);
        controlTemplate1.Triggers.Add(trigger2);
        var trigger3 = new Trigger { Property = ButtonBase.IsPressedProperty, Value = true };
        var setter13 = new Setter(ButtonBase.BackgroundProperty, new DynamicResourceExtension("ButtonBackgroundPressed"));
        trigger3.Setters.Add(setter13);
        var setter14 = new Setter(ButtonBase.BorderBrushProperty, new DynamicResourceExtension("ButtonBackgroundPressed"));
        trigger3.Setters.Add(setter14);
        var setter15 = new Setter(ButtonBase.ForegroundProperty, new DynamicResourceExtension("ButtonBackgroundPressed"));
        trigger3.Setters.Add(setter15);
        controlTemplate1.Triggers.Add(trigger3);
        var trigger4 = new Trigger { Property = ToggleButton.IsCheckedProperty, Value = UiXaml.Convert<bool?>("True") };
        var setter16 = new Setter(ButtonBase.BackgroundProperty, new DynamicResourceExtension("ButtonText"));
        trigger4.Setters.Add(setter16);
        var setter17 = new Setter(ButtonBase.BorderBrushProperty, new DynamicResourceExtension("ButtonBorderPressed"));
        trigger4.Setters.Add(setter17);
        var setter18 = new Setter(ButtonBase.ForegroundProperty, new DynamicResourceExtension("ButtonBackground"));
        trigger4.Setters.Add(setter18);
        controlTemplate1.Triggers.Add(trigger4);
        var trigger5 = new Trigger { Property = ButtonBase.IsFocusedProperty, Value = true };
        var setter19 = new Setter(Ellipse.StrokeProperty, new DynamicResourceExtension("Accent"), "Chrome");
        trigger5.Setters.Add(setter19);
        controlTemplate1.Triggers.Add(trigger5);
        var setter20 = new Setter(ToggleButton.TemplateProperty, controlTemplate1);
        style1.Setters.Add(setter20);
        var setter21 = new Setter(ToggleButton.VerticalContentAlignmentProperty, global::System.Windows.VerticalAlignment.Center);
        style1.Setters.Add(setter21);
        var setter22 = new Setter(ToggleButton.WidthProperty, 20.0);
        style1.Setters.Add(setter22);
        this["EllipseToggleButtonStyle"] = style1;
        var dataTemplate1 = new DataTemplate();
        var factory4 = new FrameworkElementFactory(typeof(Viewbox));
        factory4.SetValue(Viewbox.HorizontalAlignmentProperty, global::System.Windows.HorizontalAlignment.Stretch);
        factory4.SetValue(Viewbox.VerticalAlignmentProperty, global::System.Windows.VerticalAlignment.Stretch);
        var factory5 = new FrameworkElementFactory(typeof(Canvas));
        factory5.SetValue(Canvas.WidthProperty, 100.0);
        factory5.SetValue(Canvas.HeightProperty, 100.0);
        var factory6 = new FrameworkElementFactory(typeof(Ellipse));
        factory6.SetValue(Canvas.TopProperty, 15.0);
        factory6.SetValue(Canvas.LeftProperty, 40.0);
        factory6.SetValue(Ellipse.WidthProperty, 20.0);
        factory6.SetValue(Ellipse.HeightProperty, 20.0);
        factory6.SetBinding(Ellipse.FillProperty, new Binding("Foreground") { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor) { AncestorType = typeof(ContentControl) } });
        factory5.AppendChild(factory6);
        var factory7 = new FrameworkElementFactory(typeof(Ellipse));
        factory7.SetValue(Canvas.TopProperty, 40.0);
        factory7.SetValue(Canvas.LeftProperty, 40.0);
        factory7.SetValue(Ellipse.WidthProperty, 20.0);
        factory7.SetValue(Ellipse.HeightProperty, 20.0);
        factory7.SetBinding(Ellipse.FillProperty, new Binding("Foreground") { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor) { AncestorType = typeof(ContentControl) } });
        factory5.AppendChild(factory7);
        var factory8 = new FrameworkElementFactory(typeof(Ellipse));
        factory8.SetValue(Canvas.TopProperty, 65.0);
        factory8.SetValue(Canvas.LeftProperty, 40.0);
        factory8.SetValue(Ellipse.WidthProperty, 20.0);
        factory8.SetValue(Ellipse.HeightProperty, 20.0);
        factory8.SetBinding(Ellipse.FillProperty, new Binding("Foreground") { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor) { AncestorType = typeof(ContentControl) } });
        factory5.AppendChild(factory8);
        factory4.AppendChild(factory5);
        dataTemplate1.VisualTree = factory4;
        this["HamburgerIcon"] = dataTemplate1;
    }
}
