using models_library.Models.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page, INotifyPropertyChanged
    {
        private List<EquipmentReadDto> AllEquipment = new List<EquipmentReadDto>();

        private string _searchQuery = string.Empty;
        private EquipmentTypeReadDto? _selectedType;
        private string _selectedStatus = "ALL";
        private EquipmentReadDto? _selectedEquipment;

        public ObservableCollection<EquipmentReadDto> FilteredEquipment { get; set; } = new ObservableCollection<EquipmentReadDto>();
        public ObservableCollection<EquipmentTypeReadDto> EquipmentTypes { get; set; } = new ObservableCollection<EquipmentTypeReadDto>();

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (_searchQuery != value)
                {
                    _searchQuery = value ?? string.Empty;
                    OnPropertyChanged();
                    ApplyFilter();
                }
            }
        }

        public EquipmentTypeReadDto? SelectedType
        {
            get => _selectedType;
            set
            {
                if (_selectedType != value)
                {
                    _selectedType = value;
                    OnPropertyChanged();
                    ApplyFilter();
                }
            }
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                var nextValue = string.IsNullOrWhiteSpace(value) ? "ALL" : value;
                if (_selectedStatus != nextValue)
                {
                    _selectedStatus = nextValue;
                    OnPropertyChanged();
                    ApplyFilter();
                }
            }
        }

        public EquipmentReadDto? SelectedEquipment
        {
            get => _selectedEquipment;
            set
            {
                if (_selectedEquipment != value)
                {
                    _selectedEquipment = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public EquipmentPage()
        {
            InitializeComponent();

            bool isAdmin = SessionContext.IsAdmin;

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

                await LookupDataService.ApplyLookupsAsync(AllEquipment, forceRefresh: true);

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки оборудования", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            var query = (SearchQuery ?? string.Empty).Trim().ToLower();
            var status = SelectedStatus ?? "ALL";
            var type = SelectedType;

            bool isAdmin = SessionContext.IsAdmin;
            int? molId = SessionContext.CurrentMolId;

            var filtered = AllEquipment.Where(e =>
            {
                if (!isAdmin)
                {
                    if (!molId.HasValue || e.CurrentMolId != molId.Value)
                        return false;
                }

                string name = (e.Name ?? string.Empty).ToLower();
                string inv = (e.InventoryNumber ?? string.Empty).ToLower();
                string itemStatus = e.Status ?? string.Empty;

                bool matchesQuery = string.IsNullOrEmpty(query)
                    || name.Contains(query)
                    || inv.Contains(query);

                bool matchesStatus = status == "ALL"
                    || string.Equals(itemStatus, status, StringComparison.OrdinalIgnoreCase);

                bool matchesType = type == null
                    || string.Equals(e.EquipmentTypeName, type.Name, StringComparison.OrdinalIgnoreCase);

                return matchesQuery && matchesStatus && matchesType;
            }).ToList();

            FilteredEquipment.Clear();
            foreach (var item in filtered)
                FilteredEquipment.Add(item);

            if (SelectedEquipment != null && !FilteredEquipment.Contains(SelectedEquipment))
            {
                SelectedEquipment = FilteredEquipment.FirstOrDefault();
            }
            else if (SelectedEquipment == null && FilteredEquipment.Count > 0)
            {
                SelectedEquipment = FilteredEquipment.FirstOrDefault();
            }
        }

        private void ExportExcel(object sender, RoutedEventArgs e)
        {
        }

        private void ResetFilters(object sender, RoutedEventArgs e)
        {
            SearchQuery = string.Empty;
            SelectedType = null;
            SelectedStatus = "ALL";
            if (StatusCombo != null)
                StatusCombo.SelectedIndex = 0;
            ApplyFilter();
        }

        private void MoveEquipment(object sender, RoutedEventArgs e)
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование из таблицы!");
                return;
            }

            if (!SessionContext.IsAdmin
                && (!SessionContext.CurrentMolId.HasValue || SelectedEquipment.CurrentMolId != SessionContext.CurrentMolId.Value))
            {
                MessageBox.Show(
                    "Вы можете перемещать только оборудование, закрепленное за вами.",
                    "Доступ запрещен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            NavigationService?.Navigate(new MovementsPage(SelectedEquipment));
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
                await EquipmentContext.Delete(SelectedEquipment.Id, SessionContext.CurrentUserId);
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
            NavigationService?.Navigate(new EquipmentAddEditPage());
        }

        private void EditEquipment(object sender, RoutedEventArgs e)
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование из таблицы!");
                return;
            }

            NavigationService?.Navigate(new EquipmentAddEditPage(SelectedEquipment));
        }

        private void ShowQr(object sender, RoutedEventArgs e)
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование из таблицы!");
                return;
            }

            NavigationService?.Navigate(new QrCodePage(SelectedEquipment));
        }
    }
}
