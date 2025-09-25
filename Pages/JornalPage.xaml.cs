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
    /// Логика взаимодействия для JornalPage.xaml
    /// </summary>
    public partial class JornalPage : Page
    {
        public JornalPage()
        {
            InitializeComponent();
            JornalDG.ItemsSource = Connect.context.Jornalinc.ToList();
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddJornalPage(null));
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var del = JornalDG.SelectedItems.Cast<Jornalinc>().ToList();

            if (MessageBox.Show($"Удалить {del.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Connect.context.Jornalinc.RemoveRange(del);
            try
            {
                Connect.context.SaveChanges();
                JornalDG.ItemsSource = Connect.context.Jornalinc.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Obnovlenia_Click(object sender, RoutedEventArgs e)
        {
 Nav.MainFrame.Navigate(new AddJornalPage((sender as Button).DataContext as Jornalinc));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Edit_Click (object sender, RoutedEventArgs e)
        {
          
        }

        private void JornalDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
 
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            JornalDG.ItemsSource = Connect.context.Jornalinc.ToList();
        }
    }
}
