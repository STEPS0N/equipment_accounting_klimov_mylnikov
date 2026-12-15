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

        public string FormTitle => EditEquipment == null ? "Карточка оборудования" : "Редактирование оборудования";

        public EquipmentAddEditPage()
        {
            InitializeComponent();
            DataContext = this;
            Form.CommissionedAt = DateOnly.FromDateTime(DateTime.Today);
            Loaded += async (s, e) => await LoadTypesAsync();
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
            Form.CommissionedAt = equipment.CommissionedAt;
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

                if (EditEquipment != null && !string.IsNullOrWhiteSpace(EditEquipment.EquipmentTypeName))
                {
                    var current = EquipmentTypes.FirstOrDefault(t => t.Name == EditEquipment.EquipmentTypeName);

                    if (current != null)
                    {
                        Form.EquipmentTypeId = current.Id;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки типов", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateAiPhoto(object sender, RoutedEventArgs e)
        {

        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private async void Save(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Form.Name) || string.IsNullOrWhiteSpace(Form.InventoryNumber))
            {
                MessageBox.Show("Название и инвентарный номер не могут быть пустыми.");
                return;
            }

            if (!Regex.IsMatch(Form.InventoryNumber.Trim(), @"^[a-zA-Z0-9\-]{3,20}$"))
            {
                MessageBox.Show("Инвентарный номер должен содержать от 3 до 20 символов (только латинские буквы, цифры и дефис).");
                return;
            }

            if (Form.Name.Length > 200)
            {
                MessageBox.Show("Название не должно превышать 200 символов.");
                return;
            }

            if (EditEquipment == null)
            {
                var allEquipment = await EquipmentContext.Get() ?? new List<EquipmentReadDto>();
                bool invExists = allEquipment.Any(x =>
                    string.Equals(x.InventoryNumber, Form.InventoryNumber.Trim(), StringComparison.OrdinalIgnoreCase));

                if (invExists)
                {
                    MessageBox.Show("Оборудование с таким инвентарным номером уже существует.");
                    return;
                }
            }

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
                        Name = Form.Name!.Trim(),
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

                MessageBox.Show("Сохранено!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
