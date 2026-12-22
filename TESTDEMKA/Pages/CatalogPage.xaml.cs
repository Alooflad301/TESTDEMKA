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
            var mw = Application.Current.MainWindow as MainWindow;
            mw.fio.Text = CurrentUser.User?.FIO ?? "Гость";
        }

        private void StatusText_Loaded(object sender, RoutedEventArgs e)
        {
            TextBlock text = (TextBlock)sender;
            Products product = (Products)text.DataContext;

            int quantity = product.Stock_Items.Sum(x => x.AvailableQuantity);

            bool low = quantity <= 3;

            text.Text = low ? "Мало" : "Много";
            text.Foreground = (Brush)new BrushConverter().ConvertFrom(
                low ? "#FF8080" : "#D2F6E7");
        }

        public void Fill()
        {
            SortBox.Items.Add("Сортировка");
            SortBox.Items.Add("По возрастанию цены");
            SortBox.Items.Add("По убыванию цены");
            SortBox.SelectedIndex = 0;

            FillBox.Items.Add("Все категории");
            var categories = AppConnect.BeatuBD.Categories;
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

                if (StrText != null)
                {
                    products = products.Where(x => x.ProductName.ToLower().Contains(StrText.Text.ToLower())).ToList();
                    products = products.Where(x => x.Description.ToLower().Contains(StrText.Text.ToLower())).ToList();
                }

                if (FillBox.SelectedIndex > 0)
                {
                    products = products.Where(x => x.SubcategoryID == FillBox.SelectedIndex).ToList();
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

                if (products.Count > 0)
                {
                    QnText.Text = "Найдено " + products.Count + " товаров";
                }
                else 
                {
                    QnText.Text = "Найдено 0 товаров";
                }
                return products.ToArray();

            }
            catch
            {
                return null;
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
                ListCatalog.ItemsSource = productsList();
        }

        private void FillBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
                ListCatalog.ItemsSource = productsList();
        }

        private void StrText_TextChanged(object sender, TextChangedEventArgs e)
        {
            ListCatalog.ItemsSource = productsList();
        }

        private void ListCatalog_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListCatalog.SelectedItem is Products selectedProduct)
            {
                AppFrame.framemain.Navigate(new ProductPage(selectedProduct));
            }
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.User = null;
            AppFrame.framemain.Navigate(new AutPage());
        }
    }
}
