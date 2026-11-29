using ShoeShop.DataBase;
using ShoeShop.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShoeShop.Pages
{
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем данные из БД. Используем .ToList() перед Select, чтобы избежать ошибок с вычислениями
            var productsList = App.Context.Products.ToList();

            var products = productsList.Select(p => new ProductViewModel
            {
                ProductID = p.ProductId,
                ProductName = p.ProductName,
                Description = p.Description,
                ImagePath = p.Image, // Поле называется Image
                Composition = p.Composition,

                // Связь с производителем (ManufacturerName)
                ManufactureName = p.Manufacturers != null ? p.Manufacturers.ManufacturerName : "Неизвестно",

                // Связь Категории и Подкатегории
                CategoryName = p.Subcategories != null && p.Subcategories.Categories != null
                                ? p.Subcategories.Categories.CategoryName : "Без категории",

                // Цена берется из таблицы Products
                Price = p.Price,
                FinalPrice = p.Price * 0.8m, // Допустим, скидка 20%

                // Суммируем AvailableQuantity из StockItems
                TotalQuantity = p.StockItems.Sum(s => (int?)s.AvailableQuantity) ?? 0,

                // Собираем размеры через таблицу Sizes
                SizeRange = string.Join(", ", p.StockItems.Select(s => s.Sizes.SizeValue))
            }).ToList();

            LViewProduct.ItemsSource = products;
        }

        private void BtnEnter(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthorizationPage());
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Для заказа необходимо авторизоваться!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            NavigationService.Navigate(new AuthorizationPage());
        }
    }
}