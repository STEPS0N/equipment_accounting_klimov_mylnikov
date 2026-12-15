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
    /// Логика взаимодействия для MovementsPage.xaml
    /// </summary>
    public partial class MovementsPage : Page
    {
        public EquipmentReadDto? PreselectedEquipment;

        public ObservableCollection<MovementReadDto> FilteredMovements = new ObservableCollection<MovementReadDto>();
        public MovementReadDto? SelectedMovement;

        public ObservableCollection<EquipmentReadDto> AvailableEquipment = new ObservableCollection<EquipmentReadDto>();
        public EquipmentReadDto? NewMovementEquipment;

        public ObservableCollection<RoomStub> Rooms = new ObservableCollection<RoomStub>();
        public ObservableCollection<PersonStub> ResponsiblePersons = new ObservableCollection<PersonStub>();

        public RoomStub? TargetRoom;
        public PersonStub? TargetPerson;
        public string? MovementComment;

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
            
        }

        private void ConfirmMovement(object sender, RoutedEventArgs e)
        {

        }
    }

    public class RoomStub
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class PersonStub
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
    }
}
