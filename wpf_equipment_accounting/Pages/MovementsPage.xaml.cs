using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using models_library.Models.ModelsDTO;
using wpf_equipment_accounting.Classes.Context;
using static wpf_equipment_accounting.Classes.Context.GetRoomsUsersContext;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для MovementsPage.xaml
    /// </summary>
    public partial class MovementsPage : Page
    {
        public EquipmentReadDto? PreselectedEquipment { get; set; }

        public ObservableCollection<MovementReadDto> FilteredMovements { get; set; } = new ObservableCollection<MovementReadDto>();
        public MovementReadDto? SelectedMovement { get; set; }

        public ObservableCollection<EquipmentReadDto> AvailableEquipment { get; set; } = new ObservableCollection<EquipmentReadDto>();
        public EquipmentReadDto? NewMovementEquipment { get; set; }

        public ObservableCollection<RoomDto> Rooms { get; set; } = new ObservableCollection<RoomDto>();
        public ObservableCollection<EmployeeDto> ResponsiblePersons { get; set; } = new ObservableCollection<EmployeeDto>();

        public RoomDto? TargetRoom { get; set; }
        public EmployeeDto? TargetPerson { get; set; }
        public string? MovementComment { get; set; }

        public MovementsPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += async (s, e) => await LoadDataAsync();
        }

        public MovementsPage(EquipmentReadDto equipment) : this()
        {
            PreselectedEquipment = equipment;
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var rooms = await ExternalContext.GetRooms();
                Rooms.Clear();
                if (rooms != null)
                {
                    foreach (var r in rooms)
                        Rooms.Add(r);
                }

                var employees = await ExternalContext.GetEmployees();

                ResponsiblePersons.Clear();

                if (employees != null)
                {
                    foreach (var emp in employees)
                        ResponsiblePersons.Add(emp);
                }

                if (PreselectedEquipment != null)
                {
                    AvailableEquipment.Clear();
                    AvailableEquipment.Add(PreselectedEquipment);
                    NewMovementEquipment = PreselectedEquipment;

                    var history = await MovementContext.GetHistory(PreselectedEquipment.Id);

                    FilteredMovements.Clear();

                    if (history != null)
                    {
                        foreach (var m in history)
                            FilteredMovements.Add(m);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ConfirmMovement(object sender, RoutedEventArgs e)
        {
            if (NewMovementEquipment == null)
            {
                MessageBox.Show("Выберите оборудование!");
                return;
            }

            if (TargetRoom == null && TargetPerson == null)
            {
                MessageBox.Show("Выберите новую аудиторию или нового МОЛ!");
                return;
            }

            try
            {
                var dto = new MovementCreateDto
                {
                    EquipmentId = NewMovementEquipment.Id,
                    NewRoomId = TargetRoom?.Id,
                    NewMolId = TargetPerson?.Id,
                    Basis = MovementComment,
                    UserId = Application.Current.Properties["CurrentUserId"] is int id ? id : (int?)null
                };

                await MovementContext.Add(dto);
                MessageBox.Show("Перемещение зафиксировано!");

                var history = await MovementContext.GetHistory(NewMovementEquipment.Id);

                FilteredMovements.Clear();

                if (history != null)
                {
                    foreach (var m in history)
                        FilteredMovements.Add(m);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка перемещения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
