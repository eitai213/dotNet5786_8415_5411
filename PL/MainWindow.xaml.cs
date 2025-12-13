using System;
using System.Windows;
using System.Windows.Threading;
using BO;

namespace PL
{
    public partial class MainWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;

        public MainWindow()
        {
            InitializeComponent();

            CurrentTime = _bl.Admin.GetClock();
        }

        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }

        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register(
                "CurrentTime",
                typeof(DateTime),
                typeof(MainWindow),
                new PropertyMetadata(DateTime.MinValue));



        



        private void BtnCouriers_Click(object sender, RoutedEventArgs e)
        {
            var win = new Courier.CourierListWindow();
            win.ShowDialog();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            var win = new Order.OrderListWindow();
            win.ShowDialog();
        }

        private void BtnConfig_Click(object sender, RoutedEventArgs e)
        {
            var win = new Config.ConfigWindow();
            win.ShowDialog();
        }

        // --- Clock control buttons handlers ---

        private void BtnAdvanceMinute_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _bl.Admin.ForwardClock(TimeUnit.MINUTE);
                RefreshClockDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to advance clock: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdvanceHour_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _bl.Admin.ForwardClock(TimeUnit.HOUR);
                RefreshClockDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to advance clock: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdvanceDay_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _bl.Admin.ForwardClock(TimeUnit.DAY);
                RefreshClockDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to advance clock: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdvanceYear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
              
                _bl.Admin.ForwardClock(TimeUnit.YEAR);
                RefreshClockDisplay();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to advance clock by year: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshClockDisplay()
        {
            var logicalClock = _bl.Admin.GetClock();
            CurrentTime = logicalClock;
            ClockText.Text = logicalClock.ToString("dd/MM/yyyy HH:mm:ss");
        }
    }
}
