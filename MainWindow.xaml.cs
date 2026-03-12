using System.Windows;
using System.Windows.Controls;
using Xbim.Common;
using Xbim.Ifc;
using Xbim.Ifc4.Kernel;

namespace SP3D.IFConvert.ObjectBrowser
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            var store = IfcStore.Create("qwe");

            foreach (IPersistEntity entity in store.Instances)
            {
                if (entity is IfcProject)
                {
                    // логика добавления проекта
                    tvIfcObjects.Items.Add(new TreeViewItem()
                    {
                        Header = "Added by code"
                    });
                }
            }


        }
    }
}