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
using models_library.Models;
using wpf_equipment_accounting.Classes.Context;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuditLogsPage.xaml
    /// </summary>
    public partial class AuditLogsPage : Page
    {
        public ObservableCollection<AuditLog> FilterLogs { get; set; } = new ObservableCollection<AuditLog>();
        public AuditLog? SelectedLog { get; set; }

        public AuditLogsPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += async (s, e) => await LoadLogsAsync();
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
    }
}
