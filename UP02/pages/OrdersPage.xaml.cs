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

namespace UP02.pages
{
    /// <summary>
    /// Interaction logic for OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private bool _isAdmin;

        public OrdersPage()
        {
            InitializeComponent();

            string roleName = "";

            if (Core.CurrentUser != null)
            {
                roleName = Core.DB.Roles
                    .FirstOrDefault(r => r.RoleID == Core.CurrentUser.RoleID)
                    ?.RoleName ?? "";
            }

            _isAdmin = roleName.IndexOf(
                "администратор",
                StringComparison.OrdinalIgnoreCase) >= 0;

            AddOrderButton.Visibility = _isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = Core.DB.Purchases
                    .Select(p => new
                    {
                        p.PurchaseID,
                        Article = p.Code,
                        p.Status,
                        AddressName = p.Address.Name,
                        p.OrderDate,
                        p.DeliveryDate
                    })
                    .OrderByDescending(p => p.OrderDate)
                    .ToList();

                OrdersListBox.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить заказы: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isAdmin)
                NavigationService.Navigate(new OrderEditPage());
        }

        private void OrdersListBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!_isAdmin || OrdersListBox.SelectedItem == null)
                return;

            dynamic selected = OrdersListBox.SelectedItem;
            int purchaseId = selected.PurchaseID;

            OrdersListBox.SelectedItem = null;
            NavigationService.Navigate(new OrderEditPage(purchaseId));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
