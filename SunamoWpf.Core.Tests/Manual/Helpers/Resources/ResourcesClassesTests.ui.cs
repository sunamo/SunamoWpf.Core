// UI of ResourcesClasses is built in code (BuildUi) so `dotnet watch` hot reload can refresh it live.
using ColumnDefinition = System.Windows.Controls.ColumnDefinition;
using Grid = System.Windows.Controls.Grid;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Image = System.Windows.Controls.Image;
using RowDefinition = System.Windows.Controls.RowDefinition;
using TextBox = System.Windows.Controls.TextBox;
using UiXaml = global::SunamoWpf.Core.Tests.UiXaml;
using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;

namespace Wpf.Tests;

partial class ResourcesClasses : global::SunamoWpf.Core.Tests.IRebuildableUi
{
    // Named elements are created once (lazily in BuildUi) so their state survives a hot-reload rebuild.
    internal Image imgResource;
    internal Image imgEmbeddedResources;
    internal Image imgContent;
    internal TextBox txtResource;
    internal TextBox txtEmbeddedResources;
    internal TextBox txtContent;

    /// <summary>Builds the whole layout in code and applies all properties; safe to call repeatedly.</summary>
    public void BuildUi()
    {
        imgResource ??= new();
        imgEmbeddedResources ??= new();
        imgContent ??= new();
        txtResource ??= new();
        txtEmbeddedResources ??= new();
        txtContent ??= new();
        UiXaml.Detach(imgResource, imgEmbeddedResources, imgContent, txtResource, txtEmbeddedResources, txtContent);
        var grid1 = new Grid();
        var columnDefinition1 = new ColumnDefinition();
        columnDefinition1.Width = new GridLength(33, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition1);
        var columnDefinition2 = new ColumnDefinition();
        columnDefinition2.Width = new GridLength(33, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition2);
        var columnDefinition3 = new ColumnDefinition();
        columnDefinition3.Width = new GridLength(33, GridUnitType.Star);
        grid1.ColumnDefinitions.Add(columnDefinition3);
        var rowDefinition1 = new RowDefinition();
        rowDefinition1.Height = new GridLength(50, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition1);
        var rowDefinition2 = new RowDefinition();
        rowDefinition2.Height = new GridLength(50, GridUnitType.Star);
        grid1.RowDefinitions.Add(rowDefinition2);
        UiXaml.Register(this, "imgResource", imgResource);
        grid1.Children.Add(imgResource);
        UiXaml.Register(this, "imgEmbeddedResources", imgEmbeddedResources);
        Grid.SetColumn(imgEmbeddedResources, 1);
        grid1.Children.Add(imgEmbeddedResources);
        UiXaml.Register(this, "imgContent", imgContent);
        Grid.SetColumn(imgContent, 2);
        grid1.Children.Add(imgContent);
        UiXaml.Register(this, "txtResource", txtResource);
        Grid.SetRow(txtResource, 1);
        grid1.Children.Add(txtResource);
        UiXaml.Register(this, "txtEmbeddedResources", txtEmbeddedResources);
        Grid.SetRow(txtEmbeddedResources, 1);
        Grid.SetColumn(txtEmbeddedResources, 1);
        grid1.Children.Add(txtEmbeddedResources);
        UiXaml.Register(this, "txtContent", txtContent);
        Grid.SetRow(txtContent, 1);
        Grid.SetColumn(txtContent, 2);
        grid1.Children.Add(txtContent);
        this.Content = grid1;
    }
}
