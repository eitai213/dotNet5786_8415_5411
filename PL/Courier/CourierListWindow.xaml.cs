using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BO;

namespace PL.Courier
{
    public partial class CourierListWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;
        private readonly int _managerId;

        public CourierListWindow()
        {
            InitializeComponent();

            // טוען את ת"ז המנהל מתוך הקונפיג
            _managerId = _bl.Admin.GetConfig().BossId;

            TransportTypes = Enum.GetValues(typeof(TransportType)).Cast<TransportType>().ToList();
            LoadCouriers();
        }

        // ------------- Dependency Properties -------------


        public IEnumerable<BO.CourierInList> Couriers
        {
            get { return (IEnumerable<BO.CourierInList>)GetValue(CouriersProperty); }
            set { SetValue(CouriersProperty, value); }
        }

        public static readonly DependencyProperty CouriersProperty =
            DependencyProperty.Register("Couriers", typeof(IEnumerable<CourierInList>), typeof(CourierListWindow), new PropertyMetadata(null));



        public List<TransportType> TransportTypes
        {
            get => (List<TransportType>)GetValue(TransportTypesProperty);
            set => SetValue(TransportTypesProperty, value);
        }
        public static readonly DependencyProperty TransportTypesProperty =
            DependencyProperty.Register("TransportTypes", typeof(List<TransportType>), typeof(CourierListWindow));

        public TransportType? SelectedTransportType
        {
            get => (TransportType?)GetValue(SelectedTransportTypeProperty);
            set => SetValue(SelectedTransportTypeProperty, value);
        }
        public static readonly DependencyProperty SelectedTransportTypeProperty =
            DependencyProperty.Register("SelectedTransportType", typeof(TransportType?), typeof(CourierListWindow));

        // ------------- Methods -------------

        private void LoadCouriers()
        {
            try
            {
                var couriers = _bl.Courier.GetCouriers(_managerId).ToList();

                if (SelectedTransportType != null)
                    couriers = couriers.Where(c => c.TransportType == SelectedTransportType).ToList();

                Couriers = couriers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading couriers:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadCouriers();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new CourierWindow(); // opens the courier detail window
            window.ShowDialog();
            LoadCouriers();
        }

        private void OpenCourier_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CouriersGrid.SelectedItem is CourierInList selected)
            {
                var window = new CourierWindow(selected.Id);
                window.ShowDialog();
                LoadCouriers();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (CouriersGrid.SelectedItem is not CourierInList selected)
            {
                MessageBox.Show("Please select a courier to delete.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to delete courier '{selected.Name}' (ID: {selected.Id})?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    _bl.Courier.DeleteCourier(_managerId, selected.Id);
                    MessageBox.Show("Courier deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadCouriers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting courier:\n{ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}
