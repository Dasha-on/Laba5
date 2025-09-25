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
    /// Логика взаимодействия для DutyPage.xaml
    /// </summary>
    public partial class DutyPage : Page
    {
        public DutyPage()
        {
            InitializeComponent();
            DutyDG.ItemsSource = Connect.context.ListDuty.ToList();
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddDutyPage(null));
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var del = DutyDG.SelectedItems.Cast<ListDuty>().ToList();
            foreach (var deltype in del)
            {
                var c = Connect.context.Jornalinc.Where(x => x.IDduty == deltype.IDduty).ToList();
                if (Connect.context.Jornalinc.Any(x => x.IDduty == deltype.IDduty))
                {
                    MessageBox.Show("Данные используются в таблице продаж", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            if (MessageBox.Show($"Удалить {del.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Connect.context.ListDuty.RemoveRange(del);
            try
            {
                Connect.context.SaveChanges();
                DutyDG.ItemsSource = Connect.context.ListDuty.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Obnovlenia_Click(object sender, RoutedEventArgs e)
        {
            DutyDG.ItemsSource = Connect.context.ListDuty.ToList();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {

            Nav.MainFrame.Navigate(new AddDutyPage((sender as Button).DataContext as ListDuty));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            DutyDG.ItemsSource = Connect.context.ListDuty.ToList();
        }
    }
}
