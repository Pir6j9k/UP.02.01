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
using UP02.helpers;

namespace UP02.pages
{
    /// <summary>
    /// Interaction logic for CatalogPage.xaml
    /// </summary>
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

            FilterPanel.Visibility = _canManageCatalog
                ? Visibility.Visible
                : Visibility.Collapsed;

            AddProductButton.Visibility = _isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadProducts();
        }


        private void LoadProducts()
        {
            try
            {
                var products = Core.DB.Products
                    .ToList()
                    .Select(p =>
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
                            IsHighDiscount = discount > 15,

                            CategoryName = p.Category?.CategoryName ?? "",
                            ManufacturerName = p.Manufacturer?.ManufacturerName ?? "",
                            SupplierName = p.Supplier?.SupplierName ?? "",

                            ProductImage = ImageHelper.LoadImage(p.Photo)
                        };
                    })
                    .ToList();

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
                LoadProducts();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isAdmin)
                NavigationService.Navigate(new ProductEditPage());
        }

        private void ProductsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isAdmin || ProductsListView.SelectedItem == null)
                return;

            dynamic selected = ProductsListView.SelectedItem;
            int productId = selected.ProductID;

            ProductsListView.SelectedItem = null;
            NavigationService.Navigate(new ProductEditPage(productId));
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (_canManageCatalog)
                NavigationService.Navigate(new OrdersPage());
            else
                MessageBox.Show("У вас нет доступа к заказам.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;

            AuthWindow authWindow = new AuthWindow();
            authWindow.Show();

            Window mainWindow = Window.GetWindow(this);
            mainWindow.Close();
        }
    }
}
