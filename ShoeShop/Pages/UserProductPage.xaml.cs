using ShoeShop.DataBase;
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

namespace ShoeShop.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserProductPage.xaml
    /// </summary>
    public partial class UserProductPage : Page
    {
        private Users _currentUser;
        public UserProductPage()
        {
            InitializeComponent();
        }
        public UserProductPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            this.DataContext = _currentUser;
        }
    }
}
