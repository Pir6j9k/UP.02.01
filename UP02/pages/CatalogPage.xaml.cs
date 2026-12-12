using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using UP02.helpers;

namespace UP02.pages
{
    public partial class CatalogPage : Page
    {
        private bool _canManageCatalog;
        private bool _isAdmin;

        public CatalogPage()
        {
            InitializeComponent();

            UserNameText.Text = Core.CurrentUser?.FullName ?? "Гость";

            string roleName = "";

            if (Core.CurrentUser != null)
            {
                roleName = Core.DB.Roles
                    .Where(r => r.Id == Core.CurrentUser.RoleId)
                    .Select(r => r.RoleName)
                    .FirstOrDefault() ?? "";
            }

            _canManageCatalog =
                roleName.IndexOf("менеджер", StringComparison.OrdinalIgnoreCase) >= 0 ||
                roleName.IndexOf("администратор", StringComparison.OrdinalIgnoreCase) >= 0;

            _isAdmin = roleName.IndexOf(
                "администратор",
                StringComparison.OrdinalIgnoreCase) >= 0;

            FilterPanel.Visibility = _canManageCatalog
                ? Visibility.Visible
                : Visibility.Collapsed;

            AddProductButton.Visibility = _isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
            LoadManufacturers();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = Core.DB.Products.ToList()
                    .Select(p =>
                    {
                        decimal price = p.Price;
                        int discount = p.Discount;

                        return new
                        {
                            p.Id,
                            p.Article,
                            p.ProductName,
                            p.Description,
                            p.StockQuantity,
                            Price = price,
                            Discount = discount,
                            FinalPrice = price - price * discount / 100,
                            HasDiscount = discount > 0,
                            IsHighDiscount = discount > 12,
                            CategoryName = p.Category?.CategoryName ?? "",
                            ManufacturerName = p.Manufacturer?.ManufacturerName ?? "",
                            SupplierName = p.Supplier?.SupplierName ?? "",
                            ProductImage = ImageHelper.LoadImage(p.Photo)
                        };
                    }).ToList();

                string search = SearchTextBox.Text?.Trim() ?? "";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    products = products.Where(p =>
                        (p.Article ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (p.ProductName ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (p.Description ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        p.CategoryName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        p.ManufacturerName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        p.SupplierName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    ).ToList();
                }


                if (ManufacturerComboBox.SelectedValue != null)
                {
                    int manufacturerId = (int)ManufacturerComboBox.SelectedValue;

                    if (manufacturerId != 0)
                    {
                        products = products
                            .Where(p => p.ManufacturerName ==
                                Core.DB.Manufacturers.FirstOrDefault(m => m.Id == manufacturerId).ManufacturerName)
                            .ToList();
                    }
                }

                switch (SortComboBox.SelectedIndex)
                {
                    case 1:
                        {
                            products = products.OrderBy(p => p.Price).ToList();
                            break;
                        }
                    case 2:
                        {
                            products = products.OrderByDescending(p => p.Price).ToList();
                            break;
                        }
                    case 3:
                        {
                            products = products.OrderBy(p => p.StockQuantity).ToList();
                            break;
                        }
                    case 4:
                        {
                            products = products.OrderByDescending(p => p.StockQuantity).ToList();
                            break;
                        }
                    case 5:
                        {
                            products = products.OrderBy(p => p.Discount).ToList();
                            break;
                        }
                    case 6:
                        {
                            products = products.OrderByDescending(p => p.Discount).ToList();
                            break;
                        }
                }

                ProductsListView.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки товаров: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            if (IsInitialized)
            {
                LoadProducts();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isAdmin)
            {
                NavigationService?.Navigate(new ProductEditPage());
            }
        }

        private void ProductsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isAdmin || ProductsListView.SelectedItem == null)
            {
                return;
            }

            dynamic selected = ProductsListView.SelectedItem;
            int productId = selected.Id;

            ProductsListView.SelectedItem = null;

            NavigationService?.Navigate(new ProductEditPage(productId));
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (_canManageCatalog)
            {
                NavigationService?.Navigate(new OrdersPage());
            }
            else
            {
                MessageBox.Show(
                    "У вас нет доступа к заказам.",
                    "Доступ запрещён",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;

            AuthWindow authWindow = new AuthWindow();
            authWindow.Show();

            Window mainWindow = Window.GetWindow(this);
            mainWindow?.Close();
        }
        private void LoadManufacturers()
        {
            try
            {
                var manufacturers = Core.DB.Manufacturers
                    .OrderBy(m => m.ManufacturerName)
                    .ToList();

                manufacturers.Insert(0, new Manufacturer
                {
                    Id = 0,
                    ManufacturerName = "Все производители"
                });

                ManufacturerComboBox.ItemsSource = manufacturers;
                ManufacturerComboBox.DisplayMemberPath = "ManufacturerName";
                ManufacturerComboBox.SelectedValuePath = "Id";
                ManufacturerComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки производителей",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ManufacturerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ManufacturerComboBox.SelectedValue == null)
            {
                return;
            }

            LoadProducts();
        }
    }
}