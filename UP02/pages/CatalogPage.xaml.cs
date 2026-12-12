
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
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
            UserNameText.Text = Core.CurrentUser?.FIO ?? "Гость";
            string roleName = "";

            if (Core.CurrentUser != null)
            {
                roleName = Core.DB.Roles.Where(r => r.RoleID == Core.CurrentUser.RoleID).Select(r => r.RoleName).FirstOrDefault() ?? "";
            }

            _canManageCatalog = roleName.IndexOf("менеджер", StringComparison.OrdinalIgnoreCase) >= 0 || roleName.IndexOf("администратор", StringComparison.OrdinalIgnoreCase) >= 0;
            _isAdmin = roleName.IndexOf("администратор", StringComparison.OrdinalIgnoreCase) >= 0;
            FilterPanel.Visibility = _canManageCatalog ? Visibility.Visible : Visibility.Collapsed;
            AddProductButton.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoadSuppliers();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = Core.DB.Products.ToList().Select(p =>
                {
                    decimal price = p.Price ?? 0;
                    decimal discount = p.Discount ?? 0;
                    return new
                    {
                        p.ProductID,
                        p.Article,
                        p.ProductName,
                        p.Description,
                        p.Count,
                        Price = price,
                        Discount = discount,
                        FinalPrice = price - price * discount / 100,
                        HasDiscount = discount > 0,
                        IsHighDiscount = discount > 17,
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

                if(SupplierComboBox.SelectedValue!=null)
                {
                    int supplierId = (int)SupplierComboBox.SelectedValue;
                    if(supplierId != 0)
                    {
                        products = products
                            .Where(p => p.SupplierName == 
                                Core.DB.Suppliers.FirstOrDefault(s => s.SupplierID == supplierId).SupplierName)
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
                            products = products.OrderBy(p => p.Count ?? 0).ToList();
                            break;
                        }
                    case 4:
                        {
                            products = products.OrderByDescending(p => p.Count ?? 0).ToList();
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
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            int productId = selected.ProductID;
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
                MessageBox.Show("У вас нет доступа к заказам.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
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

        private void LoadSuppliers()
        {
            try
            {
                var suppliers = Core.DB.Suppliers
                    .OrderBy(s => s.SupplierName)
                    .ToList();

                suppliers.Insert(0, new Supplier
                {
                    SupplierID = 0,
                    SupplierName = "Все поставщики"
                });

                SupplierComboBox.ItemsSource = suppliers;
                SupplierComboBox.DisplayMemberPath = "SupplierName";
                SupplierComboBox.SelectedValuePath = "SupplierID";
                SupplierComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки поставщиков",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(SupplierComboBox.SelectedValue == null)
            {
                return;
            }
            LoadProducts();
        }
    }
}
