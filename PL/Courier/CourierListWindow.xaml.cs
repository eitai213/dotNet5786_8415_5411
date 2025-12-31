using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace PL.Courier
{
    public partial class CourierListWindow : Window
    {
        private static readonly IBl s_bl = BlApi.Factory.Get;
        private readonly int _managerId;
        private readonly HashSet<int> _observedCourierIds = new();

        public CourierListWindow()
        {
            InitializeComponent();
            _managerId = s_bl.Admin.GetConfig().BossId;
        }

        public sealed class ActiveFilterOption
        {
            public string Display { get; init; } = "";
            public bool? Value { get; init; }
        }

        public IReadOnlyList<ActiveFilterOption> ActiveFilterOptions { get; } =
            new List<ActiveFilterOption>
            {
                new ActiveFilterOption { Display = "All", Value = null },
                new ActiveFilterOption { Display = "Active", Value = true },
                new ActiveFilterOption { Display = "Inactive", Value = false }
            };

        public IEnumerable<CourierInList> CourierList
        {
            get => (IEnumerable<CourierInList>)GetValue(CourierListProperty);
            set => SetValue(CourierListProperty, value);
        }
        public static readonly DependencyProperty CourierListProperty =
            DependencyProperty.Register(nameof(CourierList),
                typeof(IEnumerable<CourierInList>), typeof(CourierListWindow),
                new PropertyMetadata(null));

        public CourierInList SelectedCourier
        {
            get => (CourierInList)GetValue(SelectedCourierProperty);
            set => SetValue(SelectedCourierProperty, value);
        }
        public static readonly DependencyProperty SelectedCourierProperty =
            DependencyProperty.Register(nameof(SelectedCourier),
                typeof(CourierInList), typeof(CourierListWindow),
                new PropertyMetadata(null));

        public TransportType? SelectedTransportType
        {
            get => (TransportType?)GetValue(SelectedTransportTypeProperty);
            set => SetValue(SelectedTransportTypeProperty, value);
        }
        public static readonly DependencyProperty SelectedTransportTypeProperty =
            DependencyProperty.Register(nameof(SelectedTransportType),
                typeof(TransportType?), typeof(CourierListWindow),
                new PropertyMetadata(TransportType.All, OnFilterChanged));

        public bool? IsActiveFilter
        {
            get => (bool?)GetValue(IsActiveFilterProperty);
            set => SetValue(IsActiveFilterProperty, value);
        }
        public static readonly DependencyProperty IsActiveFilterProperty =
            DependencyProperty.Register(nameof(IsActiveFilter),
                typeof(bool?), typeof(CourierListWindow),
                new PropertyMetadata(null, OnFilterChanged));

        private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var win = (CourierListWindow)d;
            if (win.IsLoaded)
                win.RefreshList();
        }

        private void listObserver()
        {
            Dispatcher.Invoke(() => RefreshList());
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Courier.AddObserver(listObserver);
            EnsureItemObserversRegistered();
            RefreshList();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            try { s_bl.Courier.RemoveObserver(listObserver); } catch { }

            foreach (var id in _observedCourierIds.ToList())
            {
                try { s_bl.Courier.RemoveObserver(id, listObserver); } catch { }
                _observedCourierIds.Remove(id);
            }
        }

        private void EnsureItemObserversRegistered()
        {
            IEnumerable<int> ids;
            try
            {
                ids = s_bl.Courier.GetCouriers(_managerId, null).Select(c => c.Id);
            }
            catch
            {
                return;
            }

            var newIds = ids.ToHashSet();

            foreach (var id in newIds.Except(_observedCourierIds))
            {
                try { s_bl.Courier.AddObserver(id, listObserver); _observedCourierIds.Add(id); } catch { }
            }

            foreach (var id in _observedCourierIds.Except(newIds).ToList())
            {
                try { s_bl.Courier.RemoveObserver(id, listObserver); } catch { }
                _observedCourierIds.Remove(id);
            }
        }

        private void RefreshList()
        {
            try
            {
                var couriers = s_bl.Courier.GetCouriers(_managerId, IsActiveFilter);

                if (SelectedTransportType != null && SelectedTransportType != TransportType.All)
                    couriers = couriers.Where(c => c.TransportType == SelectedTransportType);

                CourierList = couriers.ToList();
                EnsureItemObserversRegistered();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading couriers:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e) => RefreshList();

        private void AddButton_Click(object sender, RoutedEventArgs e) => new CourierWindow().Show();

        private void OpenCourier_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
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

            if (MessageBox.Show($"Delete courier '{SelectedCourier.Name}'?", "Confirm",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                s_bl.Courier.DeleteCourier(_managerId, SelectedCourier.Id);
                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting courier:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
