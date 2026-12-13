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
    /// Логика взаимодействия для EquipmentTypesPage.xaml
    /// </summary>
    public partial class EquipmentTypesPage : Page
    {
        public EquipmentTypesPage()
        {
            InitializeComponent();
        }

        private void ResetSearch(object sender, RoutedEventArgs e)
        {

        }

        private void SaveType(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteType(object sender, RoutedEventArgs e)
        {

        }

        private void EditType(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EquipmentTypeAddEditPage());
        }

        private void AddType(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EquipmentTypeAddEditPage());
        }
    }
}
