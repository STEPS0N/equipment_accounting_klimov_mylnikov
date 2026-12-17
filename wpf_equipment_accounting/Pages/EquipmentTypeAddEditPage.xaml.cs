using models_library.Models.ModelsDTO;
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
using wpf_equipment_accounting.Classes;
using wpf_equipment_accounting.Classes.Context;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для EquipmentTypeAddEditPage.xaml
    /// </summary>
    public partial class EquipmentTypeAddEditPage : Page
    {
        private int EditTypeId = 0;

        public EquipmentTypeAddEditPage()
        {
            InitializeComponent();
            DataContext = new { FormTitle = "Новый тип оборудования", Name = "" };
        }

        public EquipmentTypeAddEditPage(int id, string name) : this()
        {
            EditTypeId = id;
            DataContext = new { FormTitle = "Редактирование типа", Name = name };
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private async void Save(object sender, RoutedEventArgs e)
        {
            string typeName = tbTypeName.Text.Trim();

            if (string.IsNullOrWhiteSpace(typeName))
            {
                MessageBox.Show("Название типа не может быть пустым.");
                return;
            }

            if (typeName.Length > 150)
            {
                MessageBox.Show("Название типа не должно превышать 150 символов.");
                return;
            }

            var allTypes = await EquipmentTypeContext.Get() ?? new List<EquipmentTypeReadDto>();
            
            bool nameExists = allTypes.Any(t =>
                t.Id != EditTypeId &&
                string.Equals(t.Name.Trim(), typeName, StringComparison.OrdinalIgnoreCase));

            if (nameExists)
            {
                MessageBox.Show("Тип оборудования с таким названием уже существует.");
                return;
            }

            try
            {
                var dto = new EquipmentTypeCreateDto
                {
                    Name = typeName,
                    UserId = SessionContext.CurrentUserId
                };

                if (EditTypeId == 0)
                {
                    await EquipmentTypeContext.Add(dto);
                }
                else
                {
                    await EquipmentTypeContext.Update(EditTypeId, dto);
                }

                MessageBox.Show("Тип успешно сохранен!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
