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

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page
    {
        public EquipmentPage()
        {
            InitializeComponent();
        }

        private void ExportExcel(object sender, RoutedEventArgs e)
        {

        }

        private void ResetFilters(object sender, RoutedEventArgs e)
        {

        }

        private void MoveEquipment(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteEquipment(object sender, RoutedEventArgs e)
        {

        }

        private void AddEquipment(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EquipmentAddEditPage());
        }

        private void EditEquipment(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EquipmentAddEditPage());
        }

        private void ShowQr(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new QrCodePage());
        }
    }
}
