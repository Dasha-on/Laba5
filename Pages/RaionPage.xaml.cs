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
    /// Логика взаимодействия для RaionPage.xaml
    /// </summary>
    public partial class RaionPage : Page
    {
        public RaionPage()
        {
            InitializeComponent();
            RaionDG.ItemsSource = Connect.context.Region.ToList();
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
           Nav.MainFrame.Navigate(new AddRaionPage(null));
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var del = RaionDG.SelectedItems.Cast<Region>().ToList();
            foreach (var deltype in del)
            {
                var c = Connect.context.Jornalinc.Where(x => x.IDregion == deltype.IDregion).ToList();
                if (Connect.context.Jornalinc.Any(x => x.IDregion == deltype.IDregion))
                {
                    MessageBox.Show("Данные используются в таблице продаж", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            if (MessageBox.Show($"Удалить {del.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Connect.context.Region.RemoveRange(del);
            try
            {
                Connect.context.SaveChanges();
                RaionDG.ItemsSource = Connect.context.Region.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Obnovlenia_Click(object sender, RoutedEventArgs e)
        {
            RaionDG.ItemsSource = Connect.context.Region.ToList();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        } 
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddTypePage((sender as Button).DataContext as TypeIncident));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RaionDG.ItemsSource = Connect.context.Region.ToList();
        }
    }
}
