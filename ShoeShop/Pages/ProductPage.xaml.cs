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
using ShoeShop;

namespace ShoeShop.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
            LViewProduct.ItemsSource = App.Context.View_ProductCatalog.ToList();
        }
        private void BtnEnter(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page.AuthorizationPage());
        }
    }
}
