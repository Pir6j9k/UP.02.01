using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP02.pages
{
    public partial class OrderEditPage : Page
    {
        private int? _orderId;
        private List<OrderProductSelection> _products = new List<OrderProductSelection>();

        public OrderEditPage()
        {
            InitializeComponent();

            LoadComboBoxes();
            LoadProducts();

            OrderDp.SelectedDate = DateTime.Today;
            StatusCb.SelectedIndex = 0;

            DeleteButton.Visibility = Visibility.Collapsed;
        }

        public OrderEditPage(int orderId)
        {
            InitializeComponent();

            _orderId = orderId;

            LoadComboBoxes();
            LoadProducts();
            LoadOrder();

            PageTitle.Text = "Редактирование заказа";
            DeleteButton.Visibility = Visibility.Visible;
        }

        private void LoadComboBoxes()
        {
            UserCb.ItemsSource = Core.DB.Users.ToList();
            UserCb.DisplayMemberPath = "FullName";
            UserCb.SelectedValuePath = "Id";

            AddressCb.ItemsSource = Core.DB.PickUpPoints.ToList();
            AddressCb.DisplayMemberPath = "Address";
            AddressCb.SelectedValuePath = "Id";
        }

        private void LoadProducts()
        {
            _products = Core.DB.Products.ToList()
                .Select(p => new OrderProductSelection
                {
                    Product = p,
                    IsSelected = false,
                    QuantityText = "1"
                }).ToList();

            ProductsListBox.ItemsSource = _products;
        }

        private void LoadOrder()
        {
            Order order = Core.DB.Orders.FirstOrDefault(p => p.Id == _orderId.Value);

            if (order == null)
            {
                MessageBox.Show("Заказ не найден.");
                NavigationService?.GoBack();
                return;
            }

            PurchaseIdTb.Text = order.Id.ToString();

            UserCb.SelectedValue = order.UserId;
            AddressCb.SelectedValue = order.PickUpPointId;

            OrderDp.SelectedDate = order.OrderDate;
            DeliveryDp.SelectedDate = order.DeliveryDate;
            CodeTb.Text = order.PickupCode.ToString();

            var orderItems = Core.DB.OrderItems
                .Where(p => p.OrderId == _orderId.Value)
                .ToList();

            foreach (OrderItem item in orderItems)
            {
                OrderProductSelection product = _products.FirstOrDefault(
                    p => p.Product.Id == item.ProductId);

                if (product != null)
                {
                    product.IsSelected = true;
                    product.QuantityText = item.Quantity.ToString();
                }
            }

            ProductsListBox.Items.Refresh();

            string status = order.Status ?? "";

            for (int i = 0; i < StatusCb.Items.Count; i++)
            {
                ComboBoxItem item = StatusCb.Items[i] as ComboBoxItem;

                if (item != null &&
                    string.Equals(
                        item.Content.ToString(),
                        status,
                        StringComparison.OrdinalIgnoreCase))
                {
                    StatusCb.SelectedIndex = i;
                    break;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UserCb.SelectedValue == null ||
                    AddressCb.SelectedValue == null ||
                    OrderDp.SelectedDate == null ||
                    DeliveryDp.SelectedDate == null ||
                    StatusCb.SelectedItem == null)
                {
                    MessageBox.Show("Заполните обязательные поля.");
                    return;
                }

                if (!int.TryParse(CodeTb.Text, out int code))
                {
                    MessageBox.Show("Введите корректный код заказа.");
                    return;
                }

                if (DeliveryDp.SelectedDate.Value < OrderDp.SelectedDate.Value)
                {
                    MessageBox.Show("Дата выдачи не может быть раньше даты заказа.");
                    return;
                }

                List<OrderProductSelection> selectedProducts =
                    _products.Where(p => p.IsSelected).ToList();

                if (selectedProducts.Count == 0)
                {
                    MessageBox.Show("Выберите хотя бы один товар для заказа.");
                    return;
                }

                foreach (OrderProductSelection item in selectedProducts)
                {
                    if (!int.TryParse(item.QuantityText, out int quantity) || quantity <= 0)
                    {
                        MessageBox.Show(
                            "Введите корректное количество для товара " +
                            item.Product.Article + ".");
                        return;
                    }

                    if (quantity > item.Product.StockQuantity)
                    {
                        MessageBox.Show(
                            "Недостаточно товара на складе: " +
                            item.Product.ProductName + ".");
                        return;
                    }
                }

                Order order;

                if (_orderId.HasValue)
                {
                    order = Core.DB.Orders.FirstOrDefault(
                        p => p.Id == _orderId.Value);

                    if (order == null)
                    {
                        MessageBox.Show("Заказ не найден.");
                        return;
                    }

                    var oldItems = Core.DB.OrderItems
                        .Where(p => p.OrderId == _orderId.Value)
                        .ToList();

                    foreach (OrderItem item in oldItems)
                    {
                        Core.DB.OrderItems.Remove(item);
                    }
                }
                else
                {
                    order = new Order();
                    Core.DB.Orders.Add(order);
                }

                order.UserId = (int)UserCb.SelectedValue;
                order.PickUpPointId = (int)AddressCb.SelectedValue;
                order.OrderDate = OrderDp.SelectedDate.Value;
                order.DeliveryDate = DeliveryDp.SelectedDate.Value;
                order.PickupCode = code;

                ComboBoxItem selectedStatus = StatusCb.SelectedItem as ComboBoxItem;
                order.Status = selectedStatus?.Content.ToString();

                Core.DB.SaveChanges();

                foreach (OrderProductSelection item in selectedProducts)
                {
                    Core.DB.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.Product.Id,
                        Quantity = int.Parse(item.QuantityText)
                    });
                }

                Core.DB.SaveChanges();

                MessageBox.Show("Заказ успешно сохранён.");

                ReturnToOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения заказа: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Order order = Core.DB.Orders.FirstOrDefault(
                    p => p.Id == _orderId.Value);

                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.");
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    "Вы действительно хотите удалить заказ?",
                    "Удаление заказа",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                var items = Core.DB.OrderItems
                    .Where(p => p.OrderId == _orderId.Value)
                    .ToList();

                foreach (OrderItem item in items)
                {
                    Core.DB.OrderItems.Remove(item);
                }

                Core.DB.Orders.Remove(order);
                Core.DB.SaveChanges();

                MessageBox.Show("Заказ успешно удалён.");

                ReturnToOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        private void ReturnToOrders()
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;

            if (mainWindow != null)
            {
                mainWindow.Navigate(new OrdersPage());
            }
            else
            {
                MessageBox.Show("Не удалось открыть список заказов.");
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

    public class OrderProductSelection
    {
        public Product Product { get; set; }
        public bool IsSelected { get; set; }
        public string QuantityText { get; set; }
    }
}