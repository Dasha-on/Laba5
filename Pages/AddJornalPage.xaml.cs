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
    /// Логика взаимодействия для AddJornalPage.xaml
    /// </summary>
    public partial class AddJornalPage : Page
    {
       Jornalinc jornalinc;
        bool chekNew;
        public AddJornalPage( Jornalinc c)
        {
            InitializeComponent();
            changCmb.ItemsSource = Connect.context.Change.ToList();
                dutyCmb.ItemsSource = Connect.context.ListDuty.ToList();
            raionCmb.ItemsSource = Connect.context.Region.ToList();
            incnCmb.ItemsSource = Connect.context.TypeIncident.ToList();

            if (c == null)
            {
                c = new Jornalinc() { DateInc = DateTime.Now.Date, StepT = "Средняя",
                                     TypeIncident = Connect.context.TypeIncident.FirstOrDefault(), IDchang = 1,
                                      Region = Connect.context.Region.FirstOrDefault(), IDregion = 1,
                                      ListDuty = Connect.context.ListDuty.FirstOrDefault(), IDduty = 1,
                                      Change = Connect.context.Change.FirstOrDefault(), IDinc = 1};
                chekNew = true;
            }

            else
                chekNew = false;
            DataContext = jornalinc = c;
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            if (chekNew)
            {
                Connect.context.Jornalinc.Add(jornalinc);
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
