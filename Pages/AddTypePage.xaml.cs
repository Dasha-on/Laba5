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
    /// Логика взаимодействия для AddTypePage.xaml
    /// </summary>
    public partial class AddTypePage : Page
    {
        TypeIncident type;
        bool chekNew;
        
        public AddTypePage(TypeIncident c)
        {
            InitializeComponent();
            if (c == null)
            {
                c = new TypeIncident();
                chekNew = true;
            }

            else
                chekNew = false;
            DataContext = type = c;

        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            if (chekNew)
            {
                Connect.context.TypeIncident.Add(type);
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

      
    }
}
