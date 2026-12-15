using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using models_library.Models.ModelsDTO;
using wpf_equipment_accounting.Classes.Context;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page
    {
        private List<EquipmentReadDto> AllEquipment = new List<EquipmentReadDto>();

        public ObservableCollection<EquipmentReadDto> FilterEquipment { get; set; } = new ObservableCollection<EquipmentReadDto>();
        public ObservableCollection<EquipmentTypeReadDto> EquipmentTypes { get; set; } = new ObservableCollection<EquipmentTypeReadDto>();
        public EquipmentReadDto? SelectedEquipment { get; set; }
        public EquipmentTypeReadDto? SelectedType { get; set; }
        public string SelectedStatus { get; set; } = "ALL";

        public EquipmentPage()
        {
            InitializeComponent();

            bool isAdmin = Application.Current.Properties["CurrentUserRole"]?.ToString() == "Admin";

            BtnAdd.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnEdit.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnDelete.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            DataContext = this;
            Loaded += async (s, e) =>
            {
                await LoadTypesAsync();
                await LoadEquipmentAsync();
            };
        }

        private async Task LoadTypesAsync()
        {
            try
            {
                var types = await EquipmentTypeContext.Get();
                EquipmentTypes.Clear();
                if (types != null)
                {
                    foreach (var t in types)
                        EquipmentTypes.Add(t);
                }
            }
            catch
            {
            }
        }

        private async Task LoadEquipmentAsync()
        {
            try
            {
                var equipment = await EquipmentContext.Get();
                AllEquipment = equipment ?? new List<EquipmentReadDto>();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки оборудования", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            var query = search.Text.Trim().ToLower();
            var status = StatusCombo?.SelectedValue?.ToString() ?? "ALL";
            var type = TypeCombo?.SelectedItem as EquipmentTypeReadDto;

            var filtered = AllEquipment.Where(e =>
                (string.IsNullOrEmpty(query)
                    || e.Name.ToLower().Contains(query)
                    || e.InventoryNumber.ToLower().Contains(query))
                && (status == "ALL" || e.Status == status)
                && (type == null || e.EquipmentTypeName == type.Name)
            );

            FilterEquipment.Clear();
            foreach (var e in filtered)
                FilterEquipment.Add(e);
        }

        private void ExportExcel(object sender, RoutedEventArgs e)
        {

        }

        private void ResetFilters(object sender, RoutedEventArgs e)
        {
            search.Text = "";
            StatusCombo.SelectedIndex = 0;
            TypeCombo.SelectedItem = null;
            ApplyFilter();
        }

        private void MoveEquipment(object sender, RoutedEventArgs e)
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование из таблицы!");
                return;
            }

            NavigationService.Navigate(new MovementsPage(SelectedEquipment));
        }

        private async void DeleteEquipment(object sender, RoutedEventArgs e)
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование из таблицы!");
                return;
            }

            var result = MessageBox.Show($"Удалить оборудование '{SelectedEquipment.Name}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await EquipmentContext.Delete(SelectedEquipment.Id);
                MessageBox.Show("Оборудование удалено!");
                await LoadEquipmentAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddEquipment(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EquipmentAddEditPage());
        }

        private void EditEquipment(object sender, RoutedEventArgs e)
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование из таблицы!");
                return;
            }

            NavigationService.Navigate(new EquipmentAddEditPage(SelectedEquipment));
        }

        private void ShowQr(object sender, RoutedEventArgs e)
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование из таблицы!");
                return;
            }

            NavigationService.Navigate(new QrCodePage(SelectedEquipment));
        }
    }
}
