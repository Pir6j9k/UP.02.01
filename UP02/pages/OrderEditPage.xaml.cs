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
    /// Interaction logic for OrderEditPage.xaml
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private int? _purchaseId;

        public OrderEditPage()
        {
            InitializeComponent();

            LoadComboBoxes();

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

        private void LoadOrder()
        {
            var order = Core.DB.Purchases.FirstOrDefault(p => p.PurchaseID == _purchaseId.Value);

            if (order == null)
            {
                MessageBox.Show("Заказ не найден.");
                NavigationService.GoBack();
                return;
            }

            PurchaseIdTb.Text = order.PurchaseID.ToString();
            UserCb.SelectedValue = order.UserID;
            AddressCb.SelectedValue = order.AddressID;

            OrderDp.SelectedDate = order.OrderDate;
            DeliveryDp.SelectedDate = order.DeliveryDate;

            CodeTb.Text = order.Code?.ToString();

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

                Purchase order;

                if (_purchaseId.HasValue)
                {
                    order = Core.DB.Purchases.FirstOrDefault(p => p.PurchaseID == _purchaseId.Value);

                    if (order == null)
                    {
                        MessageBox.Show("Заказ не найден.");
                        return;
                    }
                }
                else
                {
                    order = new Purchase();
                    order.PurchaseID = GetNextPurchaseId();
                    Core.DB.Purchases.Add(order);
                }

                order.UserID = (int)UserCb.SelectedValue;
                order.AddressID = (int)AddressCb.SelectedValue;
                order.OrderDate = OrderDp.SelectedDate.Value;
                order.DeliveryDate = DeliveryDp.SelectedDate;
                order.Code = code;

                ComboBoxItem selectedStatus = StatusCb.SelectedItem as ComboBoxItem;

                order.Status = selectedStatus?.Content.ToString();

                Core.DB.SaveChanges();

                MessageBox.Show("Заказ успешно сохранён.");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Purchase order = Core.DB.Purchases.FirstOrDefault(p => p.PurchaseID == _purchaseId);

                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.");
                    return;
                }

                MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить заказ?", "Удаление заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                var items = Core.DB.PurchaseItems
                    .Where(p => p.PurchaseID == _purchaseId)
                    .ToList();

                foreach (PurchaseItem item in items)
                {
                    Core.DB.PurchaseItems.Remove(item);
                }
                Core.DB.Purchases.Remove(order);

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
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}

