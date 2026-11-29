using System;
using System.Linq;
using System.Windows;
using ShoeShop.DataBase;

namespace ShoeShop
{
    public partial class AddProductWindow : Window
    {
        public AddProductWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            // Загружаем данные для выпадающих списков
            ComboManufacturer.ItemsSource = App.Context.Manufacturers.ToList();
            ComboSubcategory.ItemsSource = App.Context.Subcategories.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) || string.IsNullOrWhiteSpace(TxtPrice.Text))
            {
                MessageBox.Show("Заполните хотя бы название и цену!", "Ошибка");
                return;
            }

            if (!decimal.TryParse(TxtPrice.Text, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом!", "Ошибка");
                return;
            }

            try
            {
                Products newProduct = new Products
                {
                    ProductName = TxtName.Text,
                    Price = price,
                    Description = TxtDesc.Text,
                    Composition = TxtComposition.Text,
                    Image = string.IsNullOrWhiteSpace(TxtImage.Text) ? "picture.png" : TxtImage.Text,

                    // ИСПРАВЛЕНО ТУТ: Используем Convert.ToInt32, чтобы избежать ошибки int? -> int
                    ManufacturerId = Convert.ToInt32(ComboManufacturer.SelectedValue),
                    SubcategoryId = Convert.ToInt32(ComboSubcategory.SelectedValue)
                };

                App.Context.Products.Add(newProduct);
                App.Context.SaveChanges();

                MessageBox.Show("Товар успешно добавлен!", "Успех");

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}