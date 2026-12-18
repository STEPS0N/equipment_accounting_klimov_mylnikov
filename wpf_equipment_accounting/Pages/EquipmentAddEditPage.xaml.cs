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
    public partial class EquipmentAddEditPage : Page
    {
        private readonly EquipmentReadDto? EditEquipment;

        public EquipmentCreateDto Form { get; set; } = new EquipmentCreateDto();

        public ObservableCollection<EquipmentTypeReadDto> EquipmentTypes { get; set; } = new ObservableCollection<EquipmentTypeReadDto>();
        public ObservableCollection<RoomApiDto> Rooms { get; set; } = new ObservableCollection<RoomApiDto>();
        public ObservableCollection<EmployeeApiDto> ResponsiblePersons { get; set; } = new ObservableCollection<EmployeeApiDto>();

        private string? _pendingLocalImagePath;

        public string FormTitle => EditEquipment == null ? "Карточка оборудования" : "Редактирование оборудования";
        public bool IsCreateMode => EditEquipment == null;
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
            CmbMol.SelectionChanged += (_, _) =>
            {
                // При обновлении справочника WPF временно снимает выделение.
                if (CmbMol.SelectedItem is EmployeeApiDto person)
                    Form.CurrentMolId = person.Id;
            };

            Form.CommissionedAt = DateOnly.FromDateTime(DateTime.Today);

            Loaded += async (s, e) =>
            {
                LoadingOverlay.Visibility = Visibility.Visible;
                try
                {
                    await LoadLookupsAsync();
                    await LoadTypesAsync();
                    ApplySelections();
                }
                finally
                {
                    LoadingOverlay.Visibility = Visibility.Collapsed;
                }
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки аудиторий и МОЛ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
                        Form.EquipmentTypeId = current.Id;
                }
            }
            catch
            {
                AddFallbackTypes();
            }
        }

        private void ApplySelections()
        {
            if (Form.EquipmentTypeId.HasValue)
                CmbType.SelectedValue = Form.EquipmentTypeId.Value;
            else if (EquipmentTypes.Count > 0)
                CmbType.SelectedValue = EquipmentTypes[0].Id;

            if (Form.CurrentRoomId.HasValue)
                CmbRoom.SelectedValue = Form.CurrentRoomId.Value;
            else if (Rooms.Count > 0)
                CmbRoom.SelectedValue = Rooms[0].Id;

            if (Form.CurrentMolId.HasValue)
                CmbMol.SelectedValue = Form.CurrentMolId.Value;
            else if (IsCreateMode && ResponsiblePersons.Count > 0)
                CmbMol.SelectedValue = ResponsiblePersons[0].Id;

            if (!string.IsNullOrWhiteSpace(Form.Status))
                CmbStatus.SelectedValue = Form.Status;
            else
                CmbStatus.SelectedValue = "InUse";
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
            Form.Status = equipment.Status;
        }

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

            if (IsCreateMode && !Form.CurrentMolId.HasValue && ResponsiblePersons.Count > 0)
                Form.CurrentMolId = ResponsiblePersons[0].Id;

            Form.CommissionedAt ??= DateOnly.FromDateTime(DateTime.Today);

            if (string.IsNullOrWhiteSpace(Form.Characteristics))
                Form.Characteristics = "Intel Core i5-13500T, 16 ГБ ОЗУ, SSD 512 ГБ NVMe, Windows 11 Pro";

            if (string.IsNullOrWhiteSpace(Form.Comment))
                Form.Comment = "Тестовая позиция добавлена локально без внешнего API";

            ApplySelections();
            RefreshBindings();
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
            ApplySelections();
        }

        private void FillTestData(object sender, RoutedEventArgs e)
        {
            SeedLocalTestEquipment();
        }

        private async void GenerateAiPhoto(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Form.Name))
            {
                MessageBox.Show("Сначала введите наименование оборудования.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var btn = sender as Button;
            if (btn != null)
            {
                btn.IsEnabled = false;
                btn.Content = "Генерация...";
            }

            try
            {
                var typeName = EquipmentTypes.FirstOrDefault(t => t.Id == Form.EquipmentTypeId)?.Name;
                string imageUrl = await EquipmentContext.GenerateAiImage(Form.Name, typeName, Form.Characteristics);

                _pendingLocalImagePath = null;
                Form.ImageUrl = imageUrl;
                Form.ImageSource = models_library.Models.ImageSource.Ai;
                RefreshBindings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка генерации фото", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (btn != null)
                {
                    btn.IsEnabled = true;
                    btn.Content = "Сгенерировать фото через ИИ";
                }
            }
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
        }

        private async void Save(object sender, RoutedEventArgs e)
        {
            // забираем выбранные значения из ComboBox
            Form.EquipmentTypeId = CmbType.SelectedValue as int?;
            Form.CurrentRoomId = CmbRoom.SelectedValue as int?;
            Form.CurrentMolId = (CmbMol.SelectedItem as EmployeeApiDto)?.Id;
            Form.Status = CmbStatus.SelectedValue?.ToString() ?? "InUse";

            string name = (Form.Name ?? string.Empty).Trim();
            string invNumber = (Form.InventoryNumber ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Название не может быть пустым.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (name.Length > 200)
            {
                MessageBox.Show("Название не должно превышать 200 символов.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditEquipment == null)
            {
                if (invNumber.StartsWith("INV-", StringComparison.OrdinalIgnoreCase))
                    invNumber = invNumber.Substring(4);

                if (invNumber.Length == 0 || invNumber.Length > 6 || !invNumber.All(char.IsDigit))
                {
                    MessageBox.Show("Введите до 6 цифр для инвентарного номера (INV- добавится автоматически).", "Проверка данных",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                invNumber = "INV-" + invNumber;
            }
            else
            {
                invNumber = EditEquipment.InventoryNumber;
            }

            if (!Form.EquipmentTypeId.HasValue)
            {
                MessageBox.Show("Выберите тип оборудования.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!Form.CurrentRoomId.HasValue)
            {
                MessageBox.Show("Выберите аудиторию.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Form.CurrentMolId is null or <= 0)
            {
                MessageBox.Show("Выберите МОЛ.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Form.CommissionedAt.HasValue)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                if (Form.CommissionedAt.Value > today)
                {
                    MessageBox.Show("Дата ввода не может быть в будущем.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(Form.ImageUrl) && Form.ImageUrl.Length > 500)
            {
                MessageBox.Show("Ссылка на изображение слишком длинная (макс. 500).", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if ((Form.Characteristics?.Length ?? 0) > 2000 || (Form.Comment?.Length ?? 0) > 2000)
            {
                MessageBox.Show("Характеристики и комментарий не должны превышать 2000 символов.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                        MessageBox.Show("Оборудование с таким инвентарным номером уже существует.", "Дубликат",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                catch
                {
                }
            }

            Form.Name = name;
            Form.InventoryNumber = invNumber;
            Form.UserId = Application.Current.Properties["CurrentUserId"] is int id ? id : (int?)null;

            try
            {
                if (!string.IsNullOrWhiteSpace(_pendingLocalImagePath))
                {
                    Form.ImageUrl = await EquipmentContext.UploadImage(_pendingLocalImagePath);
                    Form.ImageSource = models_library.Models.ImageSource.User;
                    _pendingLocalImagePath = null;
                }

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
                    if (EditEquipment.CurrentMolId != update.CurrentMolId)
                    {
                        EquipmentReadDto? saved;
                        try
                        {
                            saved = await EquipmentContext.GetById(EditEquipment.Id);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Не удалось проверить МОЛ после сохранения. {ex.Message}",
                                "Проверка сохранения", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (saved == null || saved.CurrentMolId != update.CurrentMolId)
                        {
                            MessageBox.Show($"Смена МОЛ не подтверждена. Выбран ID {update.CurrentMolId}, " +
                                $"сервер вернул {saved?.CurrentMolId?.ToString() ?? "пустое значение"}.",
                                "Проверка сохранения", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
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

        private void InventoryNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void SelectPhoto(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Выберите фото оборудования",
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp"
            };

            if (dialog.ShowDialog() == true)
            {
                _pendingLocalImagePath = dialog.FileName;
                Form.ImageUrl = dialog.FileName;
                Form.ImageSource = models_library.Models.ImageSource.User;
                RefreshBindings();
            }
        }
    }
}
