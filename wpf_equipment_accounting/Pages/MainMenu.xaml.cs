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
using System.Windows.Shapes;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainMenu.xaml
    /// </summary>
    public partial class MainMenu : Window
    {
        public MainMenu()
        {
            InitializeComponent();

            bool isAdmin = Application.Current.Properties["CurrentUserRole"]?.ToString() == "Admin";

            NavTypesBtn.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            NavAuditBtn.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            frame.Navigate(new EquipmentPage());

            DataContext = new
            {
                CurrentUserName = Application.Current.Properties["CurrentUserName"]?.ToString() ?? "Пользователь",
                CurrentUserRole = Application.Current.Properties["CurrentUserRole"]?.ToString() ?? "MOL"
            };
        }

        private void NavEquipment(object sender, RoutedEventArgs e)
        {
            frame.Navigate(new EquipmentPage());
        }

        private void NavMovements(object sender, RoutedEventArgs e)
        {
            frame.Navigate(new MovementsPage());
        }

        private void NavTypes(object sender, RoutedEventArgs e)
        {
            frame.Navigate(new EquipmentTypesPage());
        }

        private void NavAudit(object sender, RoutedEventArgs e)
        {
            frame.Navigate(new AuditLogsPage());
        }

        private void Logout(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
