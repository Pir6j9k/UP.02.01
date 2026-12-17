using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace UP02.pages
{
    public partial class ProductEditPage : Page
    {
        private int? _productId;
        private string _selectedPhotoPath;

        private string ResourcesPath =>
            System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "images");

        public ProductEditPage()
        {
            InitializeComponent();

            LoadComboBoxes();

            DeleteButton.Visibility = Visibility.Collapsed;
        }

        public ProductEditPage(int productId)
        {
            InitializeComponent();

            _productId = productId;

            LoadComboBoxes();
            LoadProduct();

            PageTitle.Text = "Редактирование товара";
            DeleteButton.Visibility = Visibility.Visible;
        }

        private void LoadComboBoxes()
        {
            CategoryCb.ItemsSource = Core.DB.Categories.ToList();
            CategoryCb.DisplayMemberPath = "CategoryName";
            CategoryCb.SelectedValuePath = "Id";

            ManufacturerCb.ItemsSource = Core.DB.Manufacturers.ToList();
            ManufacturerCb.DisplayMemberPath = "ManufacturerName";
            ManufacturerCb.SelectedValuePath = "Id";

            SupplierCb.ItemsSource = Core.DB.Suppliers.ToList();
            SupplierCb.DisplayMemberPath = "SupplierName";
            SupplierCb.SelectedValuePath = "Id";
        }

        private void LoadProduct()
        {
            Product product = Core.DB.Products.FirstOrDefault(
                p => p.Id == _productId.Value);

            if (product == null)
            {
                MessageBox.Show("Товар не найден.");
                NavigationService?.GoBack();
                return;
            }

            ProductIdTb.Text = product.Id.ToString();
            ArticleTb.Text = product.Article;
            NameTb.Text = product.ProductName;
            DescriptionTb.Text = product.Description;
            PriceTb.Text = product.Price.ToString();
            CountTb.Text = product.StockQuantity.ToString();
            DiscountTb.Text = product.Discount.ToString();

            CategoryCb.SelectedValue = product.CategoryId;
            ManufacturerCb.SelectedValue = product.ManufacturerId;
            SupplierCb.SelectedValue = product.SupplierId;

            PhotoTb.Text = product.Photo;

            if (!string.IsNullOrWhiteSpace(product.Photo))
            {
                string path = System.IO.Path.Combine(
                    ResourcesPath,
                    product.Photo);

                if (File.Exists(path))
                {
                    ProductImage.Source = new BitmapImage(new Uri(path));
                }
            }
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            _selectedPhotoPath = dialog.FileName;

            PhotoTb.Text = System.IO.Path.GetFileName(_selectedPhotoPath);

            ProductImage.Source = new BitmapImage(
                new Uri(_selectedPhotoPath));
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ArticleTb.Text) ||
                    string.IsNullOrWhiteSpace(NameTb.Text) ||
                    CategoryCb.SelectedValue == null ||
                    ManufacturerCb.SelectedValue == null ||
                    SupplierCb.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Заполните все обязательные поля.",
                        "Проверка данных",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (!decimal.TryParse(PriceTb.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Цена должна быть неотрицательным числом и больше 0");
                    return;
                }

                if (!int.TryParse(CountTb.Text, out int count) || count < 0)
                {
                    MessageBox.Show("Количество должно быть неотрицательным целым числом.");
                    return;
                }

                int discount = 0;

                if (!string.IsNullOrWhiteSpace(DiscountTb.Text) &&
                    (!int.TryParse(DiscountTb.Text, out discount) ||
                     discount < 0 || discount > 100))
                {
                    MessageBox.Show("Скидка должна быть целым числом от 0 до 100.");
                    return;
                }

                Product product;

                if (_productId.HasValue)
                {
                    product = Core.DB.Products.FirstOrDefault(
                        p => p.Id == _productId.Value);

                    if (product == null)
                    {
                        MessageBox.Show("Товар не найден.");
                        return;
                    }
                }
                else
                {
                    product = new Product();
                    Core.DB.Products.Add(product);
                }

                product.Article = ArticleTb.Text.Trim();
                product.ProductName = NameTb.Text.Trim();
                product.Description = DescriptionTb.Text.Trim();
                product.Price = price;
                product.StockQuantity = count;
                product.Discount = discount;

                product.CategoryId = (int)CategoryCb.SelectedValue;
                product.ManufacturerId = (int)ManufacturerCb.SelectedValue;
                product.SupplierId = (int)SupplierCb.SelectedValue;

                if (!string.IsNullOrWhiteSpace(_selectedPhotoPath))
                {
                    if (!Directory.Exists(ResourcesPath))
                    {
                        Directory.CreateDirectory(ResourcesPath);
                    }

                    string extension = System.IO.Path.GetExtension(
                        _selectedPhotoPath);

                    string fileName = Guid.NewGuid().ToString() + extension;

                    string destination = System.IO.Path.Combine(
                        ResourcesPath,
                        fileName);

                    using (var source = System.Drawing.Image.FromFile(_selectedPhotoPath))
                    using (var resized = new System.Drawing.Bitmap(source, 300, 200))
                    {
                        resized.Save(destination);
                    }

                    if (_productId.HasValue &&
                        !string.IsNullOrWhiteSpace(product.Photo))
                    {
                        string oldPath = System.IO.Path.Combine(
                            ResourcesPath,
                            product.Photo);

                        if (File.Exists(oldPath))
                        {
                            File.Delete(oldPath);
                        }
                    }

                    product.Photo = fileName;
                }

                Core.DB.SaveChanges();

                MessageBox.Show(
                    "Товар успешно сохранён.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                ReturnToCatalog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения товара: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ReturnToCatalog()
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;

            if (mainWindow != null)
            {
                mainWindow.Navigate(new CatalogPage());
            }
            else
            {
                MessageBox.Show("Не удалось открыть каталог.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Product product = Core.DB.Products.FirstOrDefault(
                    p => p.Id == _productId.Value);

                if (product == null)
                {
                    MessageBox.Show("Товар не найден.");
                    return;
                }

                bool hasOrders = Core.DB.OrderItems.Any(
                    item => item.ProductId == product.Id);

                if (hasOrders)
                {
                    MessageBox.Show(
                        "Нельзя удалить товар, который присутствует в заказах.",
                        "Удаление запрещено",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (MessageBox.Show(
                    "Вы действительно хотите удалить товар?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    return;
                }

                string photoPath = System.IO.Path.Combine(
                    ResourcesPath,
                    product.Photo ?? "");

                Core.DB.Products.Remove(product);
                Core.DB.SaveChanges();

                if (File.Exists(photoPath))
                {
                    File.Delete(photoPath);
                }

                MessageBox.Show("Товар удалён.");

                ReturnToCatalog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка удаления товара: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}