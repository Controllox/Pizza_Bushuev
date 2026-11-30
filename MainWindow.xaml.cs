using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Pizza_Bushuev
{
    public partial class MainWindow : Window
    {
        public static string localPath = Directory.GetCurrentDirectory();
        public MainWindow()
        {
            InitializeComponent();
            OpenPages(new Layouts.Main());
        }
        public void OpenPages(Page openPage)
        {
            frame.Navigate(openPage);
        }
            
    }
}
