using models_library.Models.ModelsDTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using wpf_equipment_accounting.Classes;
using wpf_equipment_accounting.Classes.Context;
using static wpf_equipment_accounting.Classes.Context.GetRoomsUsersContext;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для MovementsPage.xaml
    /// </summary>
    public partial class MovementsPage : Page, INotifyPropertyChanged
    {
        private EquipmentReadDto? _newMovementEquipment;
        private RoomDto? _targetRoom;
        private EmployeeDto? _targetPerson;
        private string? _movementComment;
        private MovementReadDto? _selectedMovement;

        public EquipmentReadDto? PreselectedEquipment { get; set; }

        public ObservableCollection<MovementReadDto> FilteredMovements { get; set; } = new ObservableCollection<MovementReadDto>();

        public MovementReadDto? SelectedMovement
        {
            get => _selectedMovement;
            set { _selectedMovement = value; OnPropertyChanged(); }
        }

        public ObservableCollection<EquipmentReadDto> AvailableEquipment { get; set; } = new ObservableCollection<EquipmentReadDto>();

        public EquipmentReadDto? NewMovementEquipment
        {
            get => _newMovementEquipment;
            set
            {
                if (_newMovementEquipment?.Id == value?.Id)
                    return;

                _newMovementEquipment = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentLocationText));

                if (value != null && LoadingOverlay.Visibility != Visibility.Visible)
                    ReloadHistorySafeAsync(value.Id);
                else if (value == null)
                    FilteredMovements.Clear();
            }
        }

        private async Task ReloadHistorySafeAsync(int equipmentId)
        {
            try
            {
                await ReloadHistoryAsync(equipmentId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки истории",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public string CurrentLocationText
        {
            get
            {
                if (NewMovementEquipment == null)
                    return "Выберите позицию выше";

                var room = Rooms.FirstOrDefault(r => r.Id == NewMovementEquipment.CurrentRoomId)?.Name
                    ?? NewMovementEquipment.CurrentRoomNumber
                    ?? "Не указана";

                var mol = ResponsiblePersons.FirstOrDefault(p => p.Id == NewMovementEquipment.CurrentMolId)?.FullName
                    ?? NewMovementEquipment.CurrentMolFullName
                    ?? "Не указан";

                return $"Ауд.: {room} | МОЛ: {mol}";
            }
        }

        public ObservableCollection<RoomDto> Rooms { get; set; } = new ObservableCollection<RoomDto>();
        public ObservableCollection<EmployeeDto> ResponsiblePersons { get; set; } = new ObservableCollection<EmployeeDto>();

        public RoomDto? TargetRoom
        {
            get => _targetRoom;
            set { _targetRoom = value; OnPropertyChanged(); }
        }

        public EmployeeDto? TargetPerson
        {
            get => _targetPerson;
            set { _targetPerson = value; OnPropertyChanged(); }
        }

        public string? MovementComment
        {
            get => _movementComment;
            set { _movementComment = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public MovementsPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += async (s, e) =>
            {
                LoadingOverlay.Visibility = Visibility.Visible;
                try
                {
                    await LoadDataAsync();
                }
                finally
                {
                    LoadingOverlay.Visibility = Visibility.Collapsed;
                }
            };
        }

        public MovementsPage(EquipmentReadDto equipment) : this()
        {
            PreselectedEquipment = equipment;
        }

        private bool CanMoveEquipment(EquipmentReadDto? eq)
        {
            if (eq == null) return false;
            if (SessionContext.IsAdmin) return true;

            return SessionContext.CurrentMolId.HasValue
                   && eq.CurrentMolId == SessionContext.CurrentMolId.Value;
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

                var allEquipment = await EquipmentContext.Get() ?? new List<EquipmentReadDto>();
                var allowedEquipment = SessionContext.IsAdmin
                    ? allEquipment
                    : allEquipment.Where(CanMoveEquipment).ToList();

                AvailableEquipment.Clear();
                foreach (var eq in allowedEquipment)
                    AvailableEquipment.Add(eq);

                if (PreselectedEquipment != null)
                {
                    if (!CanMoveEquipment(PreselectedEquipment))
                    {
                        MessageBox.Show(
                            "Вы можете перемещать только оборудование, закрепленное за вами.",
                            "Доступ запрещен",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        NewMovementEquipment = AvailableEquipment.FirstOrDefault();
                    }
                    else
                    {
                        NewMovementEquipment = AvailableEquipment.FirstOrDefault(x => x.Id == PreselectedEquipment.Id)
                            ?? PreselectedEquipment;

                        if (!AvailableEquipment.Any(x => x.Id == NewMovementEquipment.Id))
                            AvailableEquipment.Insert(0, NewMovementEquipment);
                    }
                }
                else if (NewMovementEquipment == null && AvailableEquipment.Count > 0)
                {
                    NewMovementEquipment = AvailableEquipment[0];
                }

                if (NewMovementEquipment != null)
                {
                    await ReloadHistoryAsync(NewMovementEquipment.Id);
                }
                else
                {
                    FilteredMovements.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ReloadHistoryAsync(int equipmentId)
        {
            var history = await MovementContext.GetHistory(equipmentId) ?? new List<MovementReadDto>();
            var eq = AvailableEquipment.FirstOrDefault(x => x.Id == equipmentId) ?? NewMovementEquipment;

            var roomsById = Rooms.ToDictionary(r => r.Id, r => r.Name);
            var personsById = ResponsiblePersons.ToDictionary(p => p.Id, p => p.FullName);

            FilteredMovements.Clear();
            foreach (var m in history.OrderByDescending(x => x.MovedAt))
            {
                m.InventoryNumber = eq?.InventoryNumber ?? $"ID:{m.EquipmentId}";
                m.EquipmentName = eq?.Name ?? string.Empty;

                m.OldRoomDisplay = m.OldRoomId.HasValue && roomsById.TryGetValue(m.OldRoomId.Value, out var oldRoom)
                    ? oldRoom
                    : (m.OldRoomId?.ToString() ?? "—");

                m.NewRoomDisplay = m.NewRoomId.HasValue && roomsById.TryGetValue(m.NewRoomId.Value, out var newRoom)
                    ? newRoom
                    : (m.NewRoomId?.ToString() ?? "—");

                m.OldMolDisplay = m.OldMolId.HasValue && personsById.TryGetValue(m.OldMolId.Value, out var oldMol)
                    ? oldMol
                    : (m.OldMolId?.ToString() ?? "—");

                m.NewMolDisplay = m.NewMolId.HasValue && personsById.TryGetValue(m.NewMolId.Value, out var newMol)
                    ? newMol
                    : (m.NewMolId?.ToString() ?? "—");

                FilteredMovements.Add(m);
            }
        }

        private async void ConfirmMovement(object sender, RoutedEventArgs e)
        {
            if (NewMovementEquipment == null)
            {
                MessageBox.Show("Выберите оборудование!");
                return;
            }

            if (!CanMoveEquipment(NewMovementEquipment))
            {
                MessageBox.Show(
                    "Вы можете перемещать только оборудование, закрепленное за вами.",
                    "Доступ запрещен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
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
                    NewRoomId = TargetRoom?.Id ?? NewMovementEquipment.CurrentRoomId,
                    NewMolId = TargetPerson?.Id ?? (NewMovementEquipment.CurrentMolId is > 0
                        ? NewMovementEquipment.CurrentMolId : (int?)null),
                    Basis = string.IsNullOrWhiteSpace(MovementComment) ? null : MovementComment.Trim(),
                    UserId = SessionContext.CurrentUserId
                };

                await MovementContext.Add(dto);

                if (TargetRoom != null)
                {
                    NewMovementEquipment.CurrentRoomId = TargetRoom.Id;
                    NewMovementEquipment.CurrentRoomNumber = TargetRoom.Name;
                }

                if (TargetPerson != null)
                {
                    NewMovementEquipment.CurrentMolId = TargetPerson.Id;
                    NewMovementEquipment.CurrentMolFullName = TargetPerson.FullName;
                }

                OnPropertyChanged(nameof(CurrentLocationText));
                MovementComment = string.Empty;
                TargetRoom = null;
                TargetPerson = null;

                MessageBox.Show("Перемещение зафиксировано!");
                await ReloadHistoryAsync(NewMovementEquipment.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка перемещения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void RefreshMovements(object sender, RoutedEventArgs e)
        {
            int? currentEqId = NewMovementEquipment?.Id;
            LoadingOverlay.Visibility = Visibility.Visible;
            try
            {
                PreselectedEquipment = null;
                NewMovementEquipment = null;
                await LoadDataAsync();

                if (currentEqId.HasValue && NewMovementEquipment?.Id != currentEqId.Value)
                {
                    var refreshed = AvailableEquipment.FirstOrDefault(x => x.Id == currentEqId.Value);
                    if (refreshed != null)
                    {
                        NewMovementEquipment = refreshed;
                        await ReloadHistoryAsync(refreshed.Id);
                    }
                }
            }
            finally
            {
                LoadingOverlay.Visibility = Visibility.Collapsed;
            }
        }
    }
}
