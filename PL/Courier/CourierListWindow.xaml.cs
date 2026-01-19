using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PL.Helpers;

namespace PL.Courier
{
    public partial class CourierListWindow : Window
    {
        private static readonly IBl s_bl = BlApi.Factory.Get;
        private readonly int _managerId;

        // Observer mutex to throttle and serialize list refresh requests
        private readonly ObserverMutex _listMutex = new();

        public CourierListWindow()
        {
            InitializeComponent();
            _managerId = s_bl.Admin.GetConfig().BossId;
        }

        // ---------------- Dependency Properties ----------------

        public IEnumerable<CourierInList> CourierList
        {
            get => (IEnumerable<CourierInList>)GetValue(CourierListProperty);
            set => SetValue(CourierListProperty, value);
        }

        public static readonly DependencyProperty CourierListProperty =
            DependencyProperty.Register(nameof(CourierList),
                typeof(IEnumerable<CourierInList>),
                typeof(CourierListWindow),
                new PropertyMetadata(null));

        public CourierInList SelectedCourier
        {
            get => (CourierInList)GetValue(SelectedCourierProperty);
            set => SetValue(SelectedCourierProperty, value);
        }

        public static readonly DependencyProperty SelectedCourierProperty =
            DependencyProperty.Register(nameof(SelectedCourier),
                typeof(CourierInList),
                typeof(CourierListWindow),
                new PropertyMetadata(null));

        // ✅ TransportType filter (DataBinding מלא)
        public BO.TransportType SelectedTransportType
        {
            get => (TransportType)GetValue(SelectedTransportTypeProperty);
            set => SetValue(SelectedTransportTypeProperty, value);
        }

        public static readonly DependencyProperty SelectedTransportTypeProperty =
            DependencyProperty.Register(nameof(SelectedTransportType),
                typeof(TransportType),
                typeof(CourierListWindow),
                new PropertyMetadata(TransportType.All, OnFiltersChanged));

        // ✅ Active filter (DataBinding מלא)
        public bool? IsActiveFilter
        {
            get => (bool?)GetValue(IsActiveFilterProperty);
            set => SetValue(IsActiveFilterProperty, value);
        }

        public static readonly DependencyProperty IsActiveFilterProperty =
            DependencyProperty.Register(nameof(IsActiveFilter),
                typeof(bool?),
                typeof(CourierListWindow),
                new PropertyMetadata(null, OnFiltersChanged));

        // ✅ Sort field (DataBinding מלא)
        public CourierSortField SelectedCourierSortField
        {
            get => (CourierSortField)GetValue(SelectedCourierSortFieldProperty);
            set => SetValue(SelectedCourierSortFieldProperty, value);
        }

        public static readonly DependencyProperty SelectedCourierSortFieldProperty =
            DependencyProperty.Register(nameof(SelectedCourierSortField),
                typeof(CourierSortField),
                typeof(CourierListWindow),
                new PropertyMetadata(CourierSortField.All, OnFiltersChanged));

        private static void OnFiltersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var win = (CourierListWindow)d;
            if (win.IsLoaded)
                win.RefreshList();
        }

        // ---------------- Logic ----------------

        private void RefreshList()
        {
            try
            {
                var couriers = s_bl.Courier.GetCouriers(_managerId, IsActiveFilter);

                if (SelectedTransportType != TransportType.All)
                    couriers = couriers.Where(c => c.TransportType == SelectedTransportType);

                // מיון לפי שדה נבחר
                if (SelectedCourierSortField != CourierSortField.All)
                    couriers = s_bl.Courier.SortCouriers(couriers, SelectedCourierSortField);

                CourierList = couriers.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading list: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ---------------- Observer ----------------

        private async void listObserver()
        {
            if (_listMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new System.Func<System.Threading.Tasks.Task>(async () =>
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
            s_bl.Courier.AddObserver(listObserver);
            RefreshList();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Courier.RemoveObserver(listObserver);
        }

        // ---------------- UI Events ----------------

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            new CourierWindow().Show();
        }

        private void OpenCourier_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedCourier != null)
                new CourierWindow(SelectedCourier.Id).Show();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCourier == null)
            {
                MessageBox.Show("Please select a courier to delete.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show(
                    $"Are you sure you want to delete courier '{SelectedCourier.Name}' (ID: {SelectedCourier.Id})?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                s_bl.Courier.DeleteCourier(_managerId, SelectedCourier.Id);
                MessageBox.Show("Courier deleted successfully.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting courier:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e) => RefreshList();

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
