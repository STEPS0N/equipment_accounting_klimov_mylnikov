using models_library.Models.ModelsDTO;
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
using wpf_equipment_accounting.Classes;
using wpf_equipment_accounting.Classes.Context;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для EquipmentTypesPage.xaml
    /// </summary>
    public partial class EquipmentTypesPage : Page
    {
        private List<EquipmentTypeReadDto> AllTypes = new List<EquipmentTypeReadDto>();

        public ObservableCollection<EquipmentTypeReadDto> FilterTypes { get; set; } = new ObservableCollection<EquipmentTypeReadDto>();
        public EquipmentTypeReadDto? SelectedType { get; set; }

        public EquipmentTypesPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += async (s, e) =>
            {
                LoadingOverlay.Visibility = Visibility.Visible;
                try
                {
                    await LoadTypesAsync();
                    ApplyFilter("");
                }
                finally
                {
                    LoadingOverlay.Visibility = Visibility.Collapsed;
                }
            };
        }

        private async Task LoadTypesAsync()
        {
            try
            {
                var types = await EquipmentTypeContext.Get();
                AllTypes = types ?? new List<EquipmentTypeReadDto>();
                ApplyFilter(search.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки типов", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter(string query)
        {
            FilterTypes.Clear();
            string normalized = (query ?? string.Empty).Trim();

            var filtered = string.IsNullOrWhiteSpace(normalized)
                ? AllTypes
                : AllTypes.Where(t => t.Name.Contains(normalized, StringComparison.OrdinalIgnoreCase));

            foreach (var type in filtered)
                FilterTypes.Add(type);
        }

        private void Search(object sender, TextChangedEventArgs e)
        {
            ApplyFilter(search.Text);
        }

        private void ResetSearch(object sender, RoutedEventArgs e)
        {
            search.Text = "";
        }

        private async void DeleteType(object sender, RoutedEventArgs e)
        {
            var type = SelectedType;

            if (type == null)
            {
                MessageBox.Show("Выберите тип из таблицы!");
                return;
            }

            var result = MessageBox.Show($"Удалить тип '{type.Name}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await EquipmentTypeContext.Delete(type.Id, SessionContext.CurrentUserId);
                MessageBox.Show("Тип удален!");
                await LoadTypesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditType(object sender, RoutedEventArgs e)
        {
            if (SelectedType == null)
            {
                MessageBox.Show("Выберите тип из таблицы!");
                return;
            }
            NavigationService.Navigate(new EquipmentTypeAddEditPage(SelectedType.Id, SelectedType.Name));
        }

        private void AddType(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EquipmentTypeAddEditPage());
        }

        private async void RefreshTypes(object sender, RoutedEventArgs e)
        {
            LoadingOverlay.Visibility = Visibility.Visible;
            try
            {
                await LoadTypesAsync();
            }
            finally
            {
                LoadingOverlay.Visibility = Visibility.Collapsed;
            }
        }
    }
}
