using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using wpf_equipment_accounting.Pages;

namespace wpf_equipment_accounting
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            frame.Navigate(new EquipmentPage());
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
    }
}