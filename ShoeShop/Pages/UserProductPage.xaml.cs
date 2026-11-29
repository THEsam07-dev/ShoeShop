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
            if (_currentUser.Roles != null &&
           (_currentUser.Roles.RoleName == "Менеджер" || _currentUser.Roles.RoleName == "Администратор"))
            {
                BtnOrders.Visibility = Visibility.Visible;
            }
            else
            {
                BtnOrders.Visibility = Visibility.Collapsed; // Скрываем для обычных юзеров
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

                // 1. Ищем или создаем активный (неоплаченный) заказ для текущего пользователя
                // В таблице Orders должен быть статус, но пока допустим, что мы просто создаем новый заказ
                Orders newOrder = new Orders
                {
                    OrderDate = DateTime.Now,
                    UserId = _currentUser.UserId // Берем ID авторизованного пользователя
                };
                App.Context.Orders.Add(newOrder);
                App.Context.SaveChanges(); // Сохраняем, чтобы получить OrderId

                // 2. В реальности здесь нужно спросить у пользователя размер!
                // Для простоты берем первый доступный размер этого товара
                var stockItem = App.Context.StockItems.FirstOrDefault(s => s.ProductId == productId && s.AvailableQuantity > 0);

                if (stockItem != null)
                {
                    // 3. Создаем позицию заказа
                    OrderItems newItem = new OrderItems
                    {
                        OrderId = newOrder.OrderId,
                        ProductId = productId,
                        SizeId = stockItem.SizeId,
                        Quantity = 1,
                        UnitPrice = App.Context.Products.First(p => p.ProductId == productId).Price
                    };
                    App.Context.OrderItems.Add(newItem);

                    // 4. Уменьшаем остаток на складе
                    stockItem.AvailableQuantity -= 1;

                    App.Context.SaveChanges();
                    MessageBox.Show("Товар добавлен в заказ!");
                }
                else
                {
                    MessageBox.Show("Этого товара нет в наличии!");
                }
            }
        }
    }
}