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
using ShoeShop.DataBase;

namespace ShoeShop.Pages
{
    /// <summary>
    /// Логика взаимодействия для АuthorizationPage.xaml
    /// </summary>
    public partial class АuthorizationPage : Page
    {
        public АuthorizationPage()
        {
            InitializeComponent();
        }
        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var currenuser = App.Context.Users.FirstOrDefault(p => p.Login == TBoxLogin.Text);
            if (currenuser != null)
            {
                App.CurrentUser = currenuser;
                NavigationService.Navigate(new UserProductPage(currenuser));
            }
            else
            {
                MessageBox.Show("Неверный логин!");
            }
        }
    }
}
