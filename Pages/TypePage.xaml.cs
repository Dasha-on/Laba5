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
    /// Логика взаимодействия для TypePage.xaml
    /// </summary>
    public partial class TypePage : Page
    {
        public TypePage()
        {
            InitializeComponent();
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddTypePage(null));
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var del = TypeIncidentDG.SelectedItems.Cast<TypeIncident>().ToList();
            foreach (var deltype in del)
            {
                var c = Connect.context.Jornalinc.Where(x => x.IDinc == deltype.IDinc).ToList();
                if (Connect.context.Jornalinc.Any(x => x.IDinc == deltype.IDinc))
                {
                    MessageBox.Show("Данные используются в таблице продаж", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            if (MessageBox.Show($"Удалить {del.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Connect.context.TypeIncident.RemoveRange(del);
            try
            {
                Connect.context.SaveChanges();
                TypeIncidentDG.ItemsSource = Connect.context.TypeIncident.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Obnovlenia_Click(object sender, RoutedEventArgs e)
        {
            TypeIncidentDG.ItemsSource = Connect.context.TypeIncident.ToList();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Edit_Click (object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddTypePage((sender as Button).DataContext as TypeIncident));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            TypeIncidentDG.ItemsSource = Connect.context.TypeIncident.ToList();
        }
    }
}
