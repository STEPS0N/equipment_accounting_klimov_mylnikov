using System.Text;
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
using wpf_equipment_accounting.Pages;

namespace wpf_equipment_accounting
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Login(object sender, RoutedEventArgs e)
        {
            try
            {           
                //var result = await AuthContext.Login(tbLogin.Text, tbPassword.Password);

                Application.Current.Properties["CurrentUserName"] = "Чубака";
                Application.Current.Properties["CurrentUserRole"] = "Admin";
                //Application.Current.Properties["CurrentUserId"] = result.UserId;
                //Application.Current.Properties["CurrentUserName"] = result.FullName;
                //Application.Current.Properties["CurrentUserRole"] = result.Role;

                MainMenu menu = new MainMenu();
                menu.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}