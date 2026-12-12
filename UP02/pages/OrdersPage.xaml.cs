using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP02.pages
{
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
                    .FirstOrDefault(r => r.Id == Core.CurrentUser.RoleId)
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
                OrdersListBox.ItemsSource = Core.DB.Orders.ToList();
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
            {
                NavigationService?.Navigate(new OrderEditPage());
            }
        }

        private void OrdersListBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!_isAdmin || OrdersListBox.SelectedItem == null)
            {
                return;
            }

            Order selected = OrdersListBox.SelectedItem as Order;

            if (selected == null)
            {
                return;
            }

            int orderId = selected.Id;

            OrdersListBox.SelectedItem = null;

            NavigationService?.Navigate(new OrderEditPage(orderId));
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