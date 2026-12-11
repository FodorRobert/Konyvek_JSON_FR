using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Text.Json;

namespace Konyvek_JSON_FR
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void betolt(object sender, RoutedEventArgs e)
        {
            string fajl = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(fajl);
            dataGrid.ItemsSource = konyvek;
        }

        private void torol(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem != null)
            {
                konyvek.Remove((Konyv)dataGrid.SelectedItem);
                dataGrid.ItemsSource = null;
                dataGrid.ItemsSource = konyvek;
            }
        }

    }
}
