using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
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
            OrderStatuses = Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>().ToList();

            LoadOrders();
        }

        // ------------- Dependency Properties -------------

        public List<OrderInList> Orders
        {
            get => (List<OrderInList>)GetValue(OrdersProperty);
            set => SetValue(OrdersProperty, value);
        }
        public static readonly DependencyProperty OrdersProperty =
            DependencyProperty.Register("Orders", typeof(List<OrderInList>), typeof(OrderListWindow));

        public List<OrderStatus> OrderStatuses
        {
            get => (List<OrderStatus>)GetValue(OrderStatusesProperty);
            set => SetValue(OrderStatusesProperty, value);
        }
        public static readonly DependencyProperty OrderStatusesProperty =
            DependencyProperty.Register("OrderStatuses", typeof(List<OrderStatus>), typeof(OrderListWindow));

        public OrderStatus? SelectedStatus
        {
            get => (OrderStatus?)GetValue(SelectedStatusProperty);
            set => SetValue(SelectedStatusProperty, value);
        }
        public static readonly DependencyProperty SelectedStatusProperty =
            DependencyProperty.Register("SelectedStatus", typeof(OrderStatus?), typeof(OrderListWindow));

        // ------------- Methods -------------

        private void LoadOrders()
        {
            try
            {
                var orders = _bl.Order.GetOrders(_managerId).ToList();

                if (SelectedStatus != null)
                    orders = orders.Where(o => o.Status == SelectedStatus).ToList();

                Orders = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OrderWindow();
            window.ShowDialog();
            LoadOrders();
        }

        private void OpenOrder_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (OrdersGrid.SelectedItem is OrderInList selected)
            {
                var window = new OrderWindow(selected.OrderId);
                window.ShowDialog();
                LoadOrders();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is not OrderInList selected)
            {
                MessageBox.Show("Please select an order to cancel.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to cancel order #{selected.OrderId}?",
                "Confirm Cancel", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    _bl.Order.CancelOrder(_managerId, selected.OrderId);
                    MessageBox.Show("Order cancelled successfully.", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error cancelling order:\n{ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
