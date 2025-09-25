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
    /// Логика взаимодействия для ChandePage.xaml
    /// </summary>
    public partial class ChandePage : Page
    {
        public ChandePage()
        {
            InitializeComponent();
            ChangDG.ItemsSource = Connect.context.Change.ToList();
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddChangePage(null));
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            var del = ChangDG.SelectedItems.Cast<Change>().ToList();
            foreach (var deltype in del)
            {
                var c = Connect.context.Jornalinc.Where(x => x.IDchang == deltype.IDjopchange).ToList();
                if (Connect.context.Jornalinc.Any(x => x.IDchang == deltype.IDjopchange))
                {
                    MessageBox.Show("Данные используются в таблице продаж", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            if (MessageBox.Show($"Удалить {del.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Connect.context.Change.RemoveRange(del);
            try
            {
                Connect.context.SaveChanges();
                ChangDG.ItemsSource = Connect.context.Change.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Obnovlenia_Click(object sender, RoutedEventArgs e)
        {
            ChangDG.ItemsSource = Connect.context.Change.ToList();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {

            Nav.MainFrame.Navigate(new AddChangePage((sender as Button).DataContext as Change));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ChangDG.ItemsSource = Connect.context.Change.ToList();
        }
    }
}
