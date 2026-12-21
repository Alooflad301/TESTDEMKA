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
using TESTDEMKA.AppData;

namespace TESTDEMKA.Pages
{
    /// <summary>
    /// Логика взаимодействия для AutPage.xaml
    /// </summary>
    public partial class AutPage : Page
    {
        public AutPage()
        {
            InitializeComponent();
        }

        private void AutButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userobj = AppData.AppConnect.BeatuBD.Users.FirstOrDefault(x => x.Login == LoginText.Text);
                if (userobj == null)
                {
                    MessageBox.Show("Данного пользователя нет", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    AppData.CurrentUser.User = userobj;
                    MessageBox.Show("Добро пожаловать " + userobj.FirstName + " " + userobj.LastName, "Успешаня авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                    AppFrame.framemain.Navigate(new Pages.CatalogPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Критическая ошибка" + ex.Message.ToString(), "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.User = null;
            AppFrame.framemain.Navigate(new CatalogPage());
        }
    }
}
