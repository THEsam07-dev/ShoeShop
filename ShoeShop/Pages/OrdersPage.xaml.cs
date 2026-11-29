using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeShop.DataBase; // Обязательно для работы с БД

namespace ShoeShop.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    // ВОТ ГЛАВНАЯ ОШИБКА: Не хватало вот этой строчки (объявления класса)
    public partial class OrdersPage : Page
    {
        // Конструктор теперь находится ВНУТРИ класса
        public OrdersPage(Users user)
        {
            InitializeComponent();

            // Выбираем заказы только этого пользователя
            var userOrders = App.Context.Orders
                .Where(o => o.UserId == user.UserId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    // Считаем общую сумму заказа
                    TotalSum = o.OrderItems.Sum(item => item.Quantity * item.UnitPrice)
                }).ToList();

            LViewOrders.ItemsSource = userOrders;
        }

        // Обработчик кнопки "Назад" тоже внутри класса
        private void BtnGoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}