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

namespace Nevek_Kiss_Csaba
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        List<string> nevLista = new List<string>();
        private void btn_szavakraBontas_Click(object sender, RoutedEventArgs e)
        {
            string[] tomb = (tbx_nevekElvalasztva.Text.Split(','));
            lbx_nevekListaja.ItemsSource = tomb;
        }

        private void btn_rendez_Click(object sender, RoutedEventArgs e)
        {
            string[] tomb = (tbx_nevekElvalasztva.Text.Split(','));
            lbx_nevsorbanRendezve.ItemsSource = tomb;
            Array.Sort(tomb);
            

        }
    }
}
