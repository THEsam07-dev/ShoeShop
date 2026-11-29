using ShoeShop.DataBase;
using ShoeShop.ViewModels;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShoeShop.Pages
{
    public partial class UserProductPage : Page
    {
        private Users _currentUser;
        private Orders _existingOrder;

        public UserProductPage(Users user, Orders existingOrder = null)
        {
            InitializeComponent();
            _currentUser = user;
            _existingOrder = existingOrder;
            this.DataContext = _currentUser;

            // Проверка роли
            if (_currentUser.Roles != null && (_currentUser.Roles.RoleName == "Менеджер" || _currentUser.Roles.RoleName == "Администратор"))
            {
                BtnOrders.Visibility = Visibility.Visible;
                BtnAddProduct.Visibility = Visibility.Visible; // Показываем кнопку добавления
            }
            else
            {
                BtnOrders.Visibility = Visibility.Collapsed;
                BtnAddProduct.Visibility = Visibility.Collapsed; // Скрываем
            }

            ComboCategory.SelectedIndex = 0;
            ComboSortBy.SelectedIndex = 0;
            UpdateProduct();
        }

        private void UpdateProduct()
        {
            // 1. Базовый запрос (начинаем с таблицы Products)
            var query = App.Context.Products.AsQueryable();

            // 2. Поиск по названию или описанию
            if (!string.IsNullOrWhiteSpace(TBoxSearch.Text))
            {
                string search = TBoxSearch.Text.ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(search) || p.Description.ToLower().Contains(search));
            }

            // 3. Фильтр по категории (если выбран не "Все")
            if (ComboCategory.SelectedIndex > 0)
            {
                string category = (ComboCategory.SelectedItem as ComboBoxItem).Content.ToString();
                query = query.Where(p => p.Subcategories.Categories.CategoryName == category);
            }

            // Выгружаем в память для преобразования
            var productsList = query.ToList();

            // 4. Преобразуем в ViewModel
            var products = productsList.Select(p => new ProductViewModel
            {
                ProductID = p.ProductId,
                ProductName = p.ProductName,
                Description = p.Description,
                ImagePath = p.Image,
                Composition = p.Composition,
                ManufactureName = p.Manufacturers != null ? p.Manufacturers.ManufacturerName : "Неизвестно",
                CategoryName = p.Subcategories != null && p.Subcategories.Categories != null ? p.Subcategories.Categories.CategoryName : "",
                Price = p.Price,
                FinalPrice = p.Price * 0.8m,
                TotalQuantity = p.StockItems.Sum(s => (int?)s.AvailableQuantity) ?? 0,
                SizeRange = string.Join(", ", p.StockItems.Select(s => s.Sizes.SizeValue))
            }).ToList();

            // 5. Сортировка
            if (ComboSortBy.SelectedIndex == 0) // По возрастанию
                products = products.OrderBy(p => p.Price).ToList();
            else if (ComboSortBy.SelectedIndex == 1) // По убыванию
                products = products.OrderByDescending(p => p.Price).ToList();

            LViewProduct.ItemsSource = products;
        }

        private void ComboSortBy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) UpdateProduct();
        }

        private void ComboCategorty_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) UpdateProduct();
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) UpdateProduct();
        }

        private void BtnGoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void BtnOrder_Click(object sender, RoutedEventArgs e)
        {
            // Было new OrderPage(_currentUser), а нужно new OrdersPage (с буквой S)
            NavigationService.Navigate(new OrdersPage(_currentUser));
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.CommandParameter != null)
            {
                int productId = (int)button.CommandParameter;

                // 1. Ищем товар на складе, чтобы узнать его цену и размер
                // (Для простоты берем первый доступный размер)
                var stockItem = App.Context.StockItems.FirstOrDefault(s => s.ProductId == productId && s.AvailableQuantity > 0);
                var product = App.Context.Products.FirstOrDefault(p => p.ProductId == productId);

                if (stockItem != null && product != null)
                {
                    // 2. Создаем новый заказ для текущего пользователя
                    Orders newOrder = new Orders
                    {
                        OrderDate = DateTime.Now,
                        UserId = _currentUser.UserId
                    };
                    App.Context.Orders.Add(newOrder);
                    App.Context.SaveChanges(); // Сохраняем, чтобы заказ получил свой OrderId

                    // 3. Добавляем товар в этот заказ (OrderItems)
                    OrderItems newItem = new OrderItems
                    {
                        OrderId = newOrder.OrderId,
                        ProductId = productId,
                        SizeId = stockItem.SizeId,
                        Quantity = 1, // По умолчанию 1 шт.
                        UnitPrice = product.Price
                    };
                    App.Context.OrderItems.Add(newItem);

                    // 4. Уменьшаем остаток на складе
                    stockItem.AvailableQuantity -= 1;

                    App.Context.SaveChanges(); // Сохраняем изменения
                    MessageBox.Show("Товар успешно добавлен в заказ!", "Успех");
                }
                else
                {
                    MessageBox.Show("Этого товара нет в наличии!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            // Создаем экземпляр окна
            AddProductWindow addWindow = new AddProductWindow();

            // ShowDialog() открывает окно так, что пользователь не может вернуться назад, пока не закроет его.
            // Если в окне сохранение прошло успешно (DialogResult = true), обновляем список.
            if (addWindow.ShowDialog() == true)
            {
                UpdateProduct(); // Обновляем ListView, чтобы новый товар сразу появился на экране
            }
        }
    }
}