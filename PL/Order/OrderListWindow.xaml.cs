using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Diagnostics;
using BO;
using PL.Helpers;

namespace PL.Order
{
    public partial class OrderListWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;
        private readonly int _managerId;

        // Observer mutex to throttle and serialize list refresh requests
        private readonly ObserverMutex _listMutex = new();

        public OrderListWindow()
        {
            InitializeComponent();

            _managerId = _bl.Admin.GetConfig().BossId;

            // Lists for ComboBoxes (DataBinding)
            OrderStatuses = Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>().ToList();
            OrderSortFields = Enum.GetValues(typeof(OrderSortField)).Cast<OrderSortField>().ToList();
            OrderTypeFields = Enum.GetValues(typeof(BurgerOrderType)).Cast<BurgerOrderType>().ToList();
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

        // NEW: Burger order types list (for ComboBox ItemsSource)
        public List<BurgerOrderType> OrderTypeFields
        {
            get => (List<BurgerOrderType>)GetValue(OrderTypeFieldsProperty);
            set => SetValue(OrderTypeFieldsProperty, value);
        }
        public static readonly DependencyProperty OrderTypeFieldsProperty =
            DependencyProperty.Register(nameof(OrderTypeFields),
                typeof(List<BurgerOrderType>),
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

        // NEW: Selected burger order type (filter)
        public BurgerOrderType SelectedOrderType
        {
            get => (BurgerOrderType)GetValue(SelectedOrderTypeProperty);
            set => SetValue(SelectedOrderTypeProperty, value);
        }
        public static readonly DependencyProperty SelectedOrderTypeProperty =
            DependencyProperty.Register(nameof(SelectedOrderType),
                typeof(BurgerOrderType),
                typeof(OrderListWindow),
                new PropertyMetadata(BurgerOrderType.NotChosen, OnFiltersChanged));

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
                // שליפת הרשימה מה-BL - כאן הלוגיקה של ה-CustomerRefused כבר פועלת
                var list = _bl.Order.GetOrders(_managerId).ToList();

                // Filter by status
                if (SelectedStatus != OrderStatus.All)
                    list = list.Where(o => o.Status == SelectedStatus).ToList();

                // Filter by burger type
                if (SelectedOrderType != BurgerOrderType.NotChosen)
                    list = list.Where(o => o.BurgerOrderType == SelectedOrderType).ToList();

                // Sort
                if (SelectedOrderSortField != OrderSortField.All)
                    list = SortOrders(list, SelectedOrderSortField).ToList();

                Orders = list; // עדכון ה-Dependency Property שמעדכן את ה-UI
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת הנתונים: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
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

        // ---------------- Observer (Stage 6a) ----------------

        private async void listObserver()
        {
            if (_listMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new Func<System.Threading.Tasks.Task>(async () =>
            {
                try
                {
                    RefreshList();
                }
                finally
                {
                    if (await _listMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        listObserver();
                }
            })).Task;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Debug.WriteLine($"[OrderListWindow] Window_Loaded. UI _bl hash={_bl.GetHashCode()}, Factory.Get hash={BlApi.Factory.Get.GetHashCode()}, _bl.Order hash={_bl.Order.GetHashCode()}");
                _bl.Order.AddObserver(listObserver);
                Debug.WriteLine($"[OrderListWindow] Registered listObserver. _bl.Order hash now={_bl.Order.GetHashCode()}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[OrderListWindow] AddObserver failed: {ex.Message}");
            }

            RefreshList();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            try
            {
                _bl.Order.RemoveObserver(listObserver);
                Debug.WriteLine("[OrderListWindow] Removed listObserver.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[OrderListWindow] RemoveObserver failed: {ex.Message}");
            }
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
