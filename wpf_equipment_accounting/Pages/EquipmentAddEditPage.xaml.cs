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
    /// Логика взаимодействия для EquipmentAddEditPage.xaml
    /// </summary>
    public partial class EquipmentAddEditPage : Page
    {
        public EquipmentAddEditPage()
        {
            InitializeComponent();
        }

        private void GenerateAiPhoto(object sender, RoutedEventArgs e)
        {

        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Save(object sender, RoutedEventArgs e)
        {

        }
    }
}
