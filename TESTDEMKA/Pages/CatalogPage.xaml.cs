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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            ListCatalog.ItemsSource = AppConnect.BeatuBD.Products.ToList();
            Fill();
            ListCatalog.ItemsSource = productsList();
        }

        public void Fill()
        {
            SortBox.Items.Add("Сортировка");
            SortBox.Items.Add("По возрастанию цены");
            SortBox.Items.Add("По убыванию цены");
            SortBox.SelectedIndex = 0;

            FillBox.Items.Add("Все категории");

            var categories = AppConnect.BeatuBD.Categories.ToList();

            foreach (var c in categories)
            {
                FillBox.Items.Add(c.CategoryName);
            }

            FillBox.SelectedIndex = 0;
        }

        Products[] productsList()
        {
            try
            {
                List<Products> products = AppConnect.BeatuBD.Products.ToList();

                if (StrText != null && !string.IsNullOrWhiteSpace(StrText.Text))
                {
                    string search = StrText.Text.ToLower();

                    products = products.Where(x =>
                        x.ProductName.ToLower().Contains(search) ||
                        x.Manufacturer.ToLower().Contains(search) ||
                        x.Description.ToLower().Contains(search)
                    ).ToList();
                }

                if (FillBox.SelectedIndex > 0)
                {
                    int categoryID = AppConnect.BeatuBD.Categories
                        .ToList()[FillBox.SelectedIndex - 1].CategoryID;

                    products = products.Where(x =>
                        x.Subcategories.CategoryID == categoryID
                    ).ToList();
                }

                if (SortBox.SelectedIndex > 0)
                {
                    switch (SortBox.SelectedIndex)
                    {
                        case 1:
                            products = products.OrderBy(x => x.BasePrice).ToList();
                            break;

                        case 2:
                            products = products.OrderByDescending(x => x.BasePrice).ToList();
                            break;
                    }
                }

                QnText.Text = "Найдено " + products.Count + " товаров";

                return products.ToArray();
            }
            catch
            {
                return new Products[0];
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortBox.SelectedIndex >= 0)
                ListCatalog.ItemsSource = productsList();
        }

        private void FillBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FillBox.SelectedIndex >= 0)
                ListCatalog.ItemsSource = productsList();
        }

        private void StrText_TextChanged(object sender, TextChangedEventArgs e)
        {
            ListCatalog.ItemsSource = productsList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Здесь будет переход на страницу добавления товара
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedItem = ListCatalog.SelectedItem as Products;

                if (selectedItem == null)
                {
                    MessageBox.Show("Выберите товар для удаления");
                    return;
                }

                var result = MessageBox.Show(
                    "Вы действительно хотите удалить данный товар?",
                    "Удаление товара",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                var item = AppConnect.BeatuBD.Products
                    .FirstOrDefault(x => x.ProductID == selectedItem.ProductID);

                if (item != null)
                {
                    AppConnect.BeatuBD.Products.Remove(item);
                    AppConnect.BeatuBD.SaveChanges();
                }

                ListCatalog.ItemsSource = productsList();

                MessageBox.Show("Товар успешно удалён");
            }
            catch
            {
                MessageBox.Show("Не удалось удалить товар. Возможно, он используется в заказах или на складе.");
            }
        }

        private void ListCatalog_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListCatalog.SelectedItem is Products selectedProduct)
            {
                AppFrame.framemain.Navigate(new ProductPage(selectedProduct));
            }
        }
    }
}
