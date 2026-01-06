using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using BO;

namespace PL.Order
{
    public partial class OrderListWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;
        private readonly int _managerId;

        public OrderListWindow()
        {
            InitializeComponent();

            _managerId = _bl.Admin.GetConfig().BossId;

            // Lists for ComboBoxes (DataBinding)
            OrderStatuses = Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>().ToList();
            OrderSortFields = Enum.GetValues(typeof(OrderSortField)).Cast<OrderSortField>().ToList();
        }

        // ---------------- Dependency Properties ----------------

        public IEnumerable<OrderInList> Orders
        {
            get => (IEnumerable<OrderInList>)GetValue(OrdersProperty);
            set => SetValue(OrdersProperty, value);
        }
        public static readonly DependencyProperty OrdersProperty =
            DependencyProperty.Register(nameof(Orders),
                typeof(IEnumerable<OrderInList>),
                typeof(OrderListWindow),
                new PropertyMetadata(null));

        public OrderInList SelectedOrder
        {
            get => (OrderInList)GetValue(SelectedOrderProperty);
            set => SetValue(SelectedOrderProperty, value);
        }
        public static readonly DependencyProperty SelectedOrderProperty =
            DependencyProperty.Register(nameof(SelectedOrder),
                typeof(OrderInList),
                typeof(OrderListWindow),
                new PropertyMetadata(null));

        public List<OrderStatus> OrderStatuses
        {
            get => (List<OrderStatus>)GetValue(OrderStatusesProperty);
            set => SetValue(OrderStatusesProperty, value);
        }
        public static readonly DependencyProperty OrderStatusesProperty =
            DependencyProperty.Register(nameof(OrderStatuses),
                typeof(List<OrderStatus>),
                typeof(OrderListWindow),
                new PropertyMetadata(null));

        public List<OrderSortField> OrderSortFields
        {
            get => (List<OrderSortField>)GetValue(OrderSortFieldsProperty);
            set => SetValue(OrderSortFieldsProperty, value);
        }
        public static readonly DependencyProperty OrderSortFieldsProperty =
            DependencyProperty.Register(nameof(OrderSortFields),
                typeof(List<OrderSortField>),
                typeof(OrderListWindow),
                new PropertyMetadata(null));

        // ✅ Filter (DataBinding מלא)
        public OrderStatus SelectedStatus
        {
            get => (OrderStatus)GetValue(SelectedStatusProperty);
            set => SetValue(SelectedStatusProperty, value);
        }
        public static readonly DependencyProperty SelectedStatusProperty =
            DependencyProperty.Register(nameof(SelectedStatus),
                typeof(OrderStatus),
                typeof(OrderListWindow),
                new PropertyMetadata(OrderStatus.All, OnFiltersChanged));

        // ✅ Sort (DataBinding מלא)
        public OrderSortField SelectedOrderSortField
        {
            get => (OrderSortField)GetValue(SelectedOrderSortFieldProperty);
            set => SetValue(SelectedOrderSortFieldProperty, value);
        }
        public static readonly DependencyProperty SelectedOrderSortFieldProperty =
            DependencyProperty.Register(nameof(SelectedOrderSortField),
                typeof(OrderSortField),
                typeof(OrderListWindow),
                new PropertyMetadata(OrderSortField.All, OnFiltersChanged));

        private static void OnFiltersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var win = (OrderListWindow)d;
            if (win.IsLoaded)
                win.RefreshList();
        }

        // ---------------- Core logic ----------------

        private void RefreshList()
        {
            try
            {
                var list = _bl.Order.GetOrders(_managerId).ToList();

                // Filter
                if (SelectedStatus != OrderStatus.All)
                    list = list.Where(o => o.Status == SelectedStatus).ToList();

                // Sort
                if (SelectedOrderSortField != OrderSortField.All)
                    list = SortOrders(list, SelectedOrderSortField).ToList();

                Orders = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static IEnumerable<OrderInList> SortOrders(IEnumerable<OrderInList> orders, OrderSortField sortField)
        {
            return sortField switch
            {
                OrderSortField.byID => orders.OrderBy(o => o.OrderId),
                OrderSortField.byName => orders.OrderBy(o => o.CustomerName ?? string.Empty),
                OrderSortField.byDistanceFromTheResturant => orders.OrderBy(o => o.AirDistance),
                _ => orders
            };
        }

        // ---------------- Observer (Stage 5) ----------------

        private void listObserver() => Dispatcher.Invoke(RefreshList);

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            TryAttachOrderObserver(listObserver);
            RefreshList();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            TryDetachOrderObserver(listObserver);
        }

        private void TryAttachOrderObserver(Action observer)
        {
            try
            {
                // Try: _bl.Order.AddObserver(Action)
                var orderObj = _bl.Order;
                var mi = orderObj?.GetType().GetMethods()
                    .FirstOrDefault(m => m.Name == "AddObserver"
                                         && m.GetParameters().Length == 1
                                         && typeof(Delegate).IsAssignableFrom(m.GetParameters()[0].ParameterType));

                mi?.Invoke(orderObj, new object[] { observer });
            }
            catch { /* ignore */ }
        }

        private void TryDetachOrderObserver(Action observer)
        {
            try
            {
                // Try: _bl.Order.RemoveObserver(Action)
                var orderObj = _bl.Order;
                var mi = orderObj?.GetType().GetMethods()
                    .FirstOrDefault(m => m.Name == "RemoveObserver"
                                         && m.GetParameters().Length == 1
                                         && typeof(Delegate).IsAssignableFrom(m.GetParameters()[0].ParameterType));

                mi?.Invoke(orderObj, new object[] { observer });
            }
            catch { /* ignore */ }
        }

        // ---------------- UI events ----------------

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OrderWindow();
            window.ShowDialog();
            RefreshList();
        }

        private void OpenOrder_Click(object sender, MouseButtonEventArgs e)
        {
            if (SelectedOrder == null) return;

            var window = new OrderWindow(SelectedOrder.OrderId);
            window.ShowDialog();
            RefreshList();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show("Please select an order to cancel.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to cancel order #{SelectedOrder.OrderId}?",
                "Confirm Cancel", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                _bl.Order.CancelOrder(_managerId, SelectedOrder.OrderId);
                MessageBox.Show("Order cancelled successfully.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cancelling order:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
