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
using models_library.Models.ModelsDTO;
using QRCoder;
using QRCoder.Xaml;
using wpf_equipment_accounting.Classes;

namespace wpf_equipment_accounting.Pages
{
    /// <summary>
    /// Логика взаимодействия для QrCodePage.xaml
    /// </summary>
    public partial class QrCodePage : Page
    {
        public string? InventoryNumber { get; set; }
        public string? EquipmentName { get; set; }
        public ImageSource? QrCodeImage { get; set; }

        public QrCodePage()
        {
            InitializeComponent();
            DataContext = this;
        }

        public QrCodePage(EquipmentReadDto equipment) : this()
        {
            InventoryNumber = equipment.InventoryNumber;
            EquipmentName = equipment.Name;
            GenerateQr(equipment.InventoryNumber);

            DataContext = null;
            DataContext = this;
        }

        private void GenerateQr(string inventoryNumber)
        {
            try
            {
                string url = $"http://192.168.100.7:5000/api/Equipment/view/{Uri.EscapeDataString(inventoryNumber)}";

                using var qrGenerator = new QRCodeGenerator();
                using var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new XamlQRCode(qrCodeData);
                QrCodeImage = qrCode.GetGraphic(20);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка генерации QR", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
