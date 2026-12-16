using models_library.Models.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для EquipmentAddEditPage.xaml
    /// </summary>
    public partial class EquipmentAddEditPage : Page
    {
        private readonly EquipmentReadDto? EditEquipment;

        public EquipmentCreateDto Form { get; set; } = new EquipmentCreateDto();

        public ObservableCollection<EquipmentTypeReadDto> EquipmentTypes { get; set; } = new ObservableCollection<EquipmentTypeReadDto>();
        //public ObservableCollection<RoomItem> Rooms { get; set; } = new ObservableCollection<RoomItem>();
        public ObservableCollection<RoomApiDto> Rooms { get; set; } = new ObservableCollection<RoomApiDto>();
        //public ObservableCollection<ResponsiblePersonItem> ResponsiblePersons { get; set; } = new ObservableCollection<ResponsiblePersonItem>();
        public ObservableCollection<EmployeeApiDto> ResponsiblePersons { get; set; } = new ObservableCollection<EmployeeApiDto>();

        public string FormTitle => EditEquipment == null ? "Карточка оборудования" : "Редактирование оборудования";
        public DateTime? CommissionedDate
        {
            get => Form.CommissionedAt.HasValue
                ? Form.CommissionedAt.Value.ToDateTime(TimeOnly.MinValue)
                : null;
            set => Form.CommissionedAt = value.HasValue
                ? DateOnly.FromDateTime(value.Value)
                : null;
        }

        public EquipmentAddEditPage()
        {
            InitializeComponent();
            DataContext = this;

            Form.CommissionedAt = DateOnly.FromDateTime(DateTime.Today);

            Loaded += async (s, e) =>
            {
                await LoadLookupsAsync();
                await LoadTypesAsync();
            };
        }

        private async Task LoadLookupsAsync()
        {
            try
            {
                var rooms = await LookupDataService.GetRoomsFromApiAsync();
                Rooms.Clear();
                foreach (var room in rooms)
                    Rooms.Add(room);

                var employees = await LookupDataService.GetEmployeesFromApiAsync();
                ResponsiblePersons.Clear();
                foreach (var person in employees)
                    ResponsiblePersons.Add(person);

                if (!Form.CurrentRoomId.HasValue && Rooms.Count > 0)
                    Form.CurrentRoomId = Rooms[0].Id;

                if (!Form.CurrentMolId.HasValue && ResponsiblePersons.Count > 0)
                    Form.CurrentMolId = ResponsiblePersons[0].Id;

                RefreshBindings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки аудиторий и МОЛ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public EquipmentAddEditPage(EquipmentReadDto equipment) : this()
        {
            EditEquipment = equipment;

            Form.Name = equipment.Name;
            Form.InventoryNumber = equipment.InventoryNumber;
            Form.Characteristics = equipment.Characteristics;
            Form.CurrentRoomId = equipment.CurrentRoomId;
            Form.CurrentMolId = equipment.CurrentMolId;
            Form.Comment = equipment.Comment;
            Form.ImageUrl = equipment.ImageUrl;
            Form.CommissionedAt = equipment.CommissionedAt ?? DateOnly.FromDateTime(DateTime.Today);
        }

        //private void LoadLocalTestLookups()
        //{
        //    Rooms.Clear();
        //    foreach (var room in LocalTestDataStore.Rooms)
        //        Rooms.Add(room);

        //    ResponsiblePersons.Clear();
        //    foreach (var person in LocalTestDataStore.ResponsiblePersons)
        //        ResponsiblePersons.Add(person);

        //    if (!Form.CurrentRoomId.HasValue && Rooms.Count > 0)
        //        Form.CurrentRoomId = Rooms[0].Id;

        //    if (!Form.CurrentMolId.HasValue && ResponsiblePersons.Count > 0)
        //        Form.CurrentMolId = ResponsiblePersons[0].Id;
        //}

        private void SeedLocalTestEquipment()
        {
            if (string.IsNullOrWhiteSpace(Form.Name))
                Form.Name = "Системный блок Lenovo ThinkCentre M70q";

            if (string.IsNullOrWhiteSpace(Form.InventoryNumber))
                Form.InventoryNumber = $"INV-{Random.Shared.Next(100, 999)}";

            if (!Form.EquipmentTypeId.HasValue && EquipmentTypes.Count > 0)
                Form.EquipmentTypeId = EquipmentTypes[0].Id;

            if (!Form.CurrentRoomId.HasValue && Rooms.Count > 0)
                Form.CurrentRoomId = Rooms[0].Id;

            if (!Form.CurrentMolId.HasValue && ResponsiblePersons.Count > 0)
                Form.CurrentMolId = ResponsiblePersons[0].Id;

            Form.CommissionedAt ??= DateOnly.FromDateTime(DateTime.Today);

            if (string.IsNullOrWhiteSpace(Form.Characteristics))
                Form.Characteristics = "Intel Core i5-13500T, 16 ГБ ОЗУ, SSD 512 ГБ NVMe, Windows 11 Pro";

            if (string.IsNullOrWhiteSpace(Form.Comment))
                Form.Comment = "Тестовая позиция добавлена локально без внешнего API";

            RefreshBindings();
        }

        private async Task LoadTypesAsync()
        {
            try
            {
                var types = await EquipmentTypeContext.Get();
                EquipmentTypes.Clear();

                if (types != null && types.Count > 0)
                {
                    foreach (var t in types)
                        EquipmentTypes.Add(t);
                }
                else
                {
                    AddFallbackTypes();
                }

                if (EditEquipment != null && !string.IsNullOrWhiteSpace(EditEquipment.EquipmentTypeName))
                {
                    var current = EquipmentTypes.FirstOrDefault(t => t.Name == EditEquipment.EquipmentTypeName);
                    if (current != null)
                    {
                        Form.EquipmentTypeId = current.Id;
                    }
                }
                else if (!Form.EquipmentTypeId.HasValue && EquipmentTypes.Count > 0)
                {
                    Form.EquipmentTypeId = EquipmentTypes[0].Id;
                }

                RefreshBindings();
            }
            catch
            {
                AddFallbackTypes();
                if (!Form.EquipmentTypeId.HasValue && EquipmentTypes.Count > 0)
                    Form.EquipmentTypeId = EquipmentTypes[0].Id;

                RefreshBindings();
            }
        }

        private void AddFallbackTypes()
        {
            EquipmentTypes.Clear();
            EquipmentTypes.Add(new EquipmentTypeReadDto { Id = 1, Name = "Компьютер / Моноблок" });
            EquipmentTypes.Add(new EquipmentTypeReadDto { Id = 2, Name = "Монитор / Проектор" });
            EquipmentTypes.Add(new EquipmentTypeReadDto { Id = 3, Name = "МФУ / Принтер" });
            EquipmentTypes.Add(new EquipmentTypeReadDto { Id = 4, Name = "Сетевое оборудование" });
        }

        private void RefreshBindings()
        {
            DataContext = null;
            DataContext = this;
        }

        private void FillTestData(object sender, RoutedEventArgs e)
        {
            SeedLocalTestEquipment();
        }

        private void GenerateAiPhoto(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Form.ImageUrl))
                Form.ImageUrl = "pack://application:,,,/Assets/equipment-placeholder.png";

            Form.ImageSource = models_library.Models.ImageSource.Ai;

            RefreshBindings();
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
        }

        private async void Save(object sender, RoutedEventArgs e)
        {
            string name = (Form.Name ?? string.Empty).Trim();
            string invNumber = (Form.InventoryNumber ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(invNumber))
            {
                MessageBox.Show(
                    "Название и инвентарный номер не могут быть пустыми.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!Regex.IsMatch(invNumber, @"^[a-zA-Z0-9\-]{3,20}$"))
            {
                MessageBox.Show(
                    "Инвентарный номер должен содержать от 3 до 20 символов (только латинские буквы, цифры и дефис).",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (name.Length > 200)
            {
                MessageBox.Show(
                    "Название не должно превышать 200 символов.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (EditEquipment == null)
            {
                try
                {
                    var allEquipment = await EquipmentContext.Get() ?? new List<EquipmentReadDto>();
                    bool invExists = allEquipment.Any(x =>
                        string.Equals(x.InventoryNumber, invNumber, StringComparison.OrdinalIgnoreCase));

                    if (invExists)
                    {
                        MessageBox.Show(
                            "Оборудование с таким инвентарным номером уже существует.",
                            "Дубликат",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }
                }
                catch
                {
                    // Продолжаем сохранение при локальной работе
                }
            }

            Form.Name = name;
            Form.InventoryNumber = invNumber;
            Form.UserId = Application.Current.Properties["CurrentUserId"] is int id ? id : (int?)null;

            try
            {
                if (EditEquipment == null)
                {
                    await EquipmentContext.Add(Form);
                }
                else
                {
                    var update = new EquipmentUpdateDto
                    {
                        UserId = Form.UserId,
                        Name = Form.Name,
                        EquipmentTypeId = Form.EquipmentTypeId,
                        Characteristics = Form.Characteristics,
                        CurrentRoomId = Form.CurrentRoomId,
                        CurrentMolId = Form.CurrentMolId,
                        CommissionedAt = Form.CommissionedAt,
                        ImageUrl = Form.ImageUrl,
                        ImageSource = Form.ImageSource,
                        Comment = Form.Comment
                    };

                    await EquipmentContext.Update(EditEquipment.Id, update);
                }

                MessageBox.Show("Сохранено!", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);

                if (NavigationService?.CanGoBack == true)
                    NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
