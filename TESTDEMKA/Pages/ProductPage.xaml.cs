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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private Products product;

        public ProductPage(Products selectedProduct)
        {
            InitializeComponent();

            product = selectedProduct;

            if (product == null)
                return;

            NameProduct.Text = product.ProductName;
            ManufacturerText.Text = product.Manufacturer;
            DescriptionText.Text = product.Description;
            CompositionText.Text = product.Composition;
            PriceText.Text = product.BasePrice.ToString() + " ₽";

            CategoryText.Text = product.Subcategories.Categories.CategoryName;
            SubcategoryText.Text = product.Subcategories.SubcategoryName;

            // Загрузка фотографии товара
            if (!string.IsNullOrWhiteSpace(product.ImagePath))
            {
                string imagePath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..\\..\\Images\\",
                    product.ImagePath);

                if (System.IO.File.Exists(imagePath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(System.IO.Path.GetFullPath(imagePath));
                    bitmap.EndInit();

                    ProductImage.Source = bitmap;
                }
            }

            // Размеры и остатки товара
            var stock = AppConnect.BeatuBD.Stock_Items
                .Where(x => x.ProductID == product.ProductID)
                .ToList();

            if (stock.Count > 0)
            {
                SizesText.Text = "Доступные объёмы:\n";

                foreach (var item in stock)
                {
                    SizesText.Text += item.Sizes.VolumeML +
                        " мл — " + item.AvailableQuantity + " шт.\n";
                }
            }
            else
            {
                SizesText.Text = "Нет информации об остатках";
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.GoBack();
        }
    }
}