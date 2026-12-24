using models_library.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using wpf_equipment_accounting.Classes.Context;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuditLogsPage.xaml
    /// </summary>
    public partial class AuditLogsPage : Page, INotifyPropertyChanged
    {

        // Добавлена поддержка INotifyPropertyChanged, чтобы при выборе записи в журнале аудита правая панель отображала информацию.
        public ObservableCollection<AuditLog> FilterLogs { get; set; } = new ObservableCollection<AuditLog>();
        
        private AuditLog? _selectedLog;

        public AuditLog? SelectedLog
        {
            get => _selectedLog;
            set
            {
                _selectedLog = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public AuditLogsPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += async (s, e) =>
            {
                LoadingOverlay.Visibility = Visibility.Visible;
                try
                {
                    await LoadLogsAsync();
                }
                finally
                {
                    LoadingOverlay.Visibility = Visibility.Collapsed;
                }
            };
        }

        private async Task LoadLogsAsync()
        {
            try
            {
                var logs = await AuditLogContext.Get();
                FilterLogs.Clear();

                if (logs != null)
                {
                    foreach (var log in logs)
                        FilterLogs.Add(log);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки журнала аудита", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void RefreshLogs(object sender, RoutedEventArgs e)
        {
            LoadingOverlay.Visibility = Visibility.Visible;
            try
            {
                await LoadLogsAsync();
            }
            finally
            {
                LoadingOverlay.Visibility = Visibility.Collapsed;
            }
        }
    }
}
