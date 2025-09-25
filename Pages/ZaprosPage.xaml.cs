using praktica.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

namespace praktica.Pages
{
    /// <summary>
    /// Логика взаимодействия для ZaprosPage.xaml
    /// </summary>
    public partial class ZaprosPage : Page
    {
        public ZaprosPage()
        {
            InitializeComponent();
            var f = Connect.context.Jornalinc.ToList();
            f.Insert(0, new Jornalinc() { StepT = "Все" });
            FiltrCmb.ItemsSource = f;
            FiltrCmb.SelectedIndex = 0;
        }

        void Update()
        {
            var lgc = Connect.context.ListDuty.ToList();   
            if (FiltrCmb.SelectedIndex > 0)
                lgc = lgc.Where(sale => sale.IDduty).ToList();
        }
        private void FiltrCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
