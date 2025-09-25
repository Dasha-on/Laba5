using praktica.AppData;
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

namespace praktica.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddRaionPage.xaml
    /// </summary>
    public partial class AddRaionPage : Page
    {
        Region region;
        bool chekNew;
        public AddRaionPage(Region c)
        {
            InitializeComponent();
            if (c == null)
            {
                c = new Region();
                chekNew = true;
            }

            else
                chekNew = false;
            DataContext = region = c;
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            if (chekNew)
            {
                Connect.context.Region.Add(region);
            }
            try
            {
                Connect.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Nav.MainFrame.GoBack();
        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
