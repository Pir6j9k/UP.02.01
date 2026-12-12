using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP02.pages
{
    public partial class OrderEditPage : Page
    {
        private int? _purchaseId;
        private List<PurchaseProductSelection> _products = new List<PurchaseProductSelection>();

        public OrderEditPage()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadProducts();
            PurchaseIdTb.Text = GetNextPurchaseId().ToString();
            OrderDp.SelectedDate = DateTime.Today;
            StatusCb.SelectedIndex = 0;
            DeleteButton.Visibility = Visibility.Collapsed;
        }

        public OrderEditPage(int purchaseId)
        {
            InitializeComponent();
            _purchaseId = purchaseId;
            LoadComboBoxes();
            LoadProducts();
            LoadOrder();
            PageTitle.Text = "Редактирование заказа";
            DeleteButton.Visibility = Visibility.Visible;
        }

        private int GetNextPurchaseId()
        {
            return Core.DB.Purchases.Any() ? Core.DB.Purchases.Max(p => p.PurchaseID) + 1 : 1;
        }

        private void LoadComboBoxes()
        {
            UserCb.ItemsSource = Core.DB.Users.ToList();
            AddressCb.ItemsSource = Core.DB.Addresses.ToList();
        }

        private void LoadProducts()
        {
            _products = Core.DB.Products.ToList()
                .Select(p => new PurchaseProductSelection
                {
                    Product = p,
                    IsSelected = false,
                    QuantityText = "1"
                }).ToList();

            ProductsListBox.ItemsSource = _products;
        }

        private void LoadOrder()
        {
            var purchase = Core.DB.Purchases.FirstOrDefault(p => p.PurchaseID == _purchaseId.Value);

            if (purchase == null)
            {
                MessageBox.Show("Заказ не найден.");
                NavigationService?.GoBack();
                return;
            }

            PurchaseIdTb.Text = purchase.PurchaseID.ToString();
            UserCb.SelectedValue = purchase.UserID;
            AddressCb.SelectedValue = purchase.AddressID;
            OrderDp.SelectedDate = purchase.OrderDate;
            DeliveryDp.SelectedDate = purchase.DeliveryDate;
            CodeTb.Text = purchase.Code?.ToString();

            string status = purchase.Status ?? "";

            for (int i = 0; i < StatusCb.Items.Count; i++)
            {
                ComboBoxItem item = StatusCb.Items[i] as ComboBoxItem;

                if (item != null && string.Equals(item.Content.ToString(), status, StringComparison.OrdinalIgnoreCase))
                {
                    StatusCb.SelectedIndex = i;
                    break;
                }
            }

            var orderItems = Core.DB.PurchaseItems
                .Where(p => p.PurchaseID == _purchaseId.Value)
                .ToList();

            foreach (PurchaseItem item in orderItems)
            {
                PurchaseProductSelection product = _products.FirstOrDefault(p => p.Product.ProductID == item.ProductID);

                if (product != null)
                {
                    product.IsSelected = true;
                    product.QuantityText = item.Quantity.ToString();
                }
            }

            ProductsListBox.Items.Refresh();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UserCb.SelectedValue == null || AddressCb.SelectedValue == null || OrderDp.SelectedDate == null || StatusCb.SelectedItem == null)
                {
                    MessageBox.Show("Заполните обязательные поля.");
                    return;
                }

                if (!int.TryParse(CodeTb.Text, out int code))
                {
                    MessageBox.Show("Введите корректный код заказа.");
                    return;
                }

                if (DeliveryDp.SelectedDate.HasValue && DeliveryDp.SelectedDate.Value < OrderDp.SelectedDate.Value)
                {
                    MessageBox.Show("Дата выдачи не может быть раньше даты заказа.");
                    return;
                }

                List<PurchaseProductSelection> selectedProducts = _products.Where(p => p.IsSelected).ToList();

                if (selectedProducts.Count == 0)
                {
                    MessageBox.Show("Выберите хотя бы один товар для заказа.");
                    return;
                }

                foreach (PurchaseProductSelection item in selectedProducts)
                {
                    if (!int.TryParse(item.QuantityText, out int quantity) || quantity <= 0)
                    {
                        MessageBox.Show("Введите корректное количество для товара " + item.Product.Article + ".");
                        return;
                    }
                }

                Purchase purchase;

                if (_purchaseId.HasValue)
                {
                    purchase = Core.DB.Purchases.FirstOrDefault(p => p.PurchaseID == _purchaseId.Value);

                    if (purchase == null)
                    {
                        MessageBox.Show("Заказ не найден.");
                        return;
                    }

                    var oldItems = Core.DB.PurchaseItems.Where(p => p.PurchaseID == _purchaseId.Value).ToList();

                    foreach (PurchaseItem item in oldItems)
                    {
                        Core.DB.PurchaseItems.Remove(item);
                    }
                }
                else
                {
                    purchase = new Purchase();
                    purchase.PurchaseID = GetNextPurchaseId();
                    Core.DB.Purchases.Add(purchase);
                }

                purchase.UserID = (int)UserCb.SelectedValue;
                purchase.AddressID = (int)AddressCb.SelectedValue;
                purchase.OrderDate = OrderDp.SelectedDate.Value;
                purchase.DeliveryDate = DeliveryDp.SelectedDate;
                purchase.Code = code;

                ComboBoxItem selectedStatus = StatusCb.SelectedItem as ComboBoxItem;
                purchase.Status = selectedStatus?.Content.ToString();

                foreach (PurchaseProductSelection item in selectedProducts)
                {
                    Core.DB.PurchaseItems.Add(new PurchaseItem
                    {
                        PurchaseID = purchase.PurchaseID,
                        ProductID = item.Product.ProductID,
                        Quantity = int.Parse(item.QuantityText)
                    });
                }

                Core.DB.SaveChanges();

                MessageBox.Show("Заказ успешно сохранён.");
                ReturnToOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Purchase purchase = Core.DB.Purchases.FirstOrDefault(p => p.PurchaseID == _purchaseId);

                if (purchase == null)
                {
                    MessageBox.Show("Заказ не найден.");
                    return;
                }

                MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить заказ?", "Удаление заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                var items = Core.DB.PurchaseItems.Where(p => p.PurchaseID == _purchaseId).ToList();

                foreach (PurchaseItem item in items)
                {
                    Core.DB.PurchaseItems.Remove(item);
                }

                Core.DB.Purchases.Remove(purchase);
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

    public class PurchaseProductSelection
    {
        public Product Product { get; set; }
        public bool IsSelected { get; set; }
        public string QuantityText { get; set; }
    }
}