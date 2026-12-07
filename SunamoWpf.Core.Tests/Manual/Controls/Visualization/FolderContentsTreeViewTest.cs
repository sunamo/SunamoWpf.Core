using UiHotReload = global::SunamoWpf.Core.Tests.UiHotReload;
// manual-usings
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Resources;
using System.Windows.Shapes;
using SunamoWpf;
using SunamoWpf.Args;
using SunamoWpf.Collections;
using SunamoWpf.Commands;
using SunamoWpf.Controls;
using SunamoWpf.Controls.Collections;
using SunamoWpf.Controls.Controls;
using SunamoWpf.Controls.Helpers;
using SunamoWpf.Controls.Input;
using SunamoWpf.Controls.Menu;
using SunamoWpf.Controls.Text;
using SunamoWpf.Controls.Visualization;
using SunamoWpf.Controls.Wrapper;
using SunamoWpf.Data;
using SunamoWpf.Helpers;
using SunamoWpf.Helpers.Content;
using SunamoWpf.Helpers.Controls;
using SunamoWpf.Helpers.ControlsWithGet;
using SunamoWpf.Windows;
using SunamoWpf._public;
using SunamoWpf._shared;
using SunamoWpf.Essential;
using SunamoWpf.Extensions;

using SunamoWpf.Controls;

namespace Wpf.Tests.Controls.Visualization
{
    /// <summary>
    /// Interaction logic for FolderContentsTreeViewTest.xaml
    /// </summary>
    public partial class FolderContentsTreeViewTest : UserControl
    {
        private readonly FolderContentsTreeView folderContentsTreeView;

        public FolderContentsTreeViewTest()
        {
            BuildUi();
            UiHotReload.Register(this);
            folderContentsTreeView = new FolderContentsTreeView(Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance);
            host.Children.Add(folderContentsTreeView);

            folderContentsTreeView.Initialize(@"D:\_Test\Wpf.Tests\Wpf.Tests\FolderContentsTreeViewTest\1");
            folderContentsTreeView.AddTviFolderTo(@"D:\_Test\Wpf.Tests\Wpf.Tests\FolderContentsTreeViewTest\2");

            folderContentsTreeView.Selected += FolderContentsTreeView_Selected;
        }

        private void FolderContentsTreeView_Selected(FileSystemEntryWpf entry)
        {
            System.Diagnostics.Debug.WriteLine(System.IO.Path.GetFileName(entry.path));
        }
    }
}
