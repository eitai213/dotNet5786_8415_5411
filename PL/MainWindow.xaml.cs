using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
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
            Loaded += MainWindow_OnLoaded;
            RefreshOrderSummary();   ///update orders summerys 
        }

        // Loaded event handler — runs once when the Window is fully loaded
        private void MainWindow_OnLoaded(object? sender, RoutedEventArgs e)
        {
            // 1) set CurrentTime from BL Admin
            CurrentTime = _bl.Admin.GetClock();

            // 2) set Configuration from BL Admin
            Configuration = _bl.Admin.GetConfig();

            // 3) register observers through Admin interface

            try
            {
                _bl.Admin.AddClockObserver(clockObserver);
            }
            catch (Exception)
            {
                // swallow or log — observer registration should not crash UI load
            }

            try
            {
                _bl.Admin.AddConfigObserver(configObserver);
            }
            catch (Exception)
            {
                // swallow or log
            }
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

        // ------- New DependencyProperty: Configuration (BO.Config) -------

        public BO.Config Configuration
        {
            get => (BO.Config)GetValue(ConfigurationProperty);
            set => SetValue(ConfigurationProperty, value);
        }

        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register(
                nameof(Configuration),
                typeof(BO.Config),
                typeof(MainWindow));

        // ---------------- UI handlers / helpers ----------------

        private void BtnCouriers_Click(object sender, RoutedEventArgs e)
        {
            var win = new Courier.CourierListWindow();
            win.ShowDialog();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            // 1. יצירת מופע של רשימת ההזמנות
            var win = new Order.OrderListWindow();

            // 2. פתיחת החלון כמודלס (Modeless)
            // זה מאפשר להשאיר את החלון הנוכחי פעיל ולעבוד עם שניהם יחד
            win.Show();

            // 3. שימו לב: הקריאה ל-RefreshOrderSummary תתבצע כעת מיד עם פתיחת החלון.
            // מכיוון שיש לנו Observer, החלון הנוכחי יתעדכן אוטומטית כשיקרו שינויים ב-BL.
            RefreshOrderSummary();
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

            RefreshOrderSummary();   ///update orders summerys 

        }

        // --- Configuration buttons: Save / Reload ---

        private void BtnSaveConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Configuration == null)
                    throw new InvalidOperationException("Configuration is null.");

                // persist configuration to DAL via BL
                _bl.Admin.SetConfig(Configuration);

                // read back authoritative config from DAL to refresh bindings
                Configuration = _bl.Admin.GetConfig();

                MessageBox.Show("Configuration updated successfully.", "Configuration", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save configuration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnReloadConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Configuration = _bl.Admin.GetConfig();
                MessageBox.Show("Configuration reloaded from data store.", "Configuration", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to reload configuration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- Reset / Initialize DB handlers ---

        private void BtnResetDB_Click(object sender, RoutedEventArgs e)
        {

            RefreshOrderSummary();   ///update orders summerys 


            var result = MessageBox.Show("האם אתה בטוח שברצונך לאפס את מסד הנתונים? פעולה זו תמחק נתונים קיימים.", "Confirm Reset DB", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            // change cursor to wait
            var previousCursor = Mouse.OverrideCursor;
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                // close all other windows except main
                var others = Application.Current.Windows.Cast<Window>().Where(w => w != this).ToList();
                foreach (var w in others)
                    w.Close();

                // call BL reset
                _bl.Admin.ResetDB();

                // refresh UI state
                Configuration = _bl.Admin.GetConfig();
                RefreshClockDisplay();

                MessageBox.Show("Database reset completed.", "Reset DB", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to reset database: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = previousCursor;
            }
        }

        private void BtnInitializeDB_Click(object sender, RoutedEventArgs e)
        {
            RefreshOrderSummary();   ///update orders summerys 


            var result = MessageBox.Show("האם אתה בטוח שברצונך לאתחל את מסד הנתונים עם נתוני דמו? פעולה זו תחליף את התוכן הנוכחי.", "Confirm Initialize DB", MessageBoxButton.YesNo, MessageBoxImage.Question);


            if (result != MessageBoxResult.Yes) return;

            // change cursor to wait
            var previousCursor = Mouse.OverrideCursor;
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                // close all other windows except main
                var others = Application.Current.Windows.Cast<Window>().Where(w => w != this).ToList();
                foreach (var w in others)
                    w.Close();

                // call BL initialize
                _bl.Admin.InitializeDB();

                // refresh UI state
                Configuration = _bl.Admin.GetConfig();
                RefreshClockDisplay();

                MessageBox.Show("Database initialized with demo data.", "Initialize DB", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize database: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = previousCursor;
            }
        }

        private void clockObserver()
        {
            CurrentTime = _bl.Admin.GetClock();
        }

        private void configObserver()
        {
            Configuration = _bl.Admin.GetConfig();
        }

        // מתודה זו תופעל ברגע שהמשתמש לוחץ על ה-X או סוגר את החלון
        private void Window_Closed(object sender, EventArgs e)
        {
            // הסרת הרישום מהשעון - מפסיקים להאזין לשינויי זמן
            _bl.Admin.RemoveClockObserver(clockObserver);

            // הסרת הרישום מהקונפיגורציה - מפסיקים להאזין לשינויי הגדרות
            _bl.Admin.RemoveConfigObserver(configObserver);
        }







        // ==================== Order Summary Section ====================

        public int TotalOrders
        {
            get => (int)GetValue(TotalOrdersProperty);
            set => SetValue(TotalOrdersProperty, value);
        }
        public static readonly DependencyProperty TotalOrdersProperty =
            DependencyProperty.Register(nameof(TotalOrders), typeof(int), typeof(MainWindow));

        public int OpenOrders
        {
            get => (int)GetValue(OpenOrdersProperty);
            set => SetValue(OpenOrdersProperty, value);
        }
        public static readonly DependencyProperty OpenOrdersProperty =
            DependencyProperty.Register(nameof(OpenOrders), typeof(int), typeof(MainWindow));

        public int InProgressOrders
        {
            get => (int)GetValue(InProgressOrdersProperty);
            set => SetValue(InProgressOrdersProperty, value);
        }
        public static readonly DependencyProperty InProgressOrdersProperty =
            DependencyProperty.Register(nameof(InProgressOrders), typeof(int), typeof(MainWindow));

        public int DeliveredOrders
        {
            get => (int)GetValue(DeliveredOrdersProperty);
            set => SetValue(DeliveredOrdersProperty, value);
        }
        public static readonly DependencyProperty DeliveredOrdersProperty =
            DependencyProperty.Register(nameof(DeliveredOrders), typeof(int), typeof(MainWindow));

        public int CancelledOrders
        {
            get => (int)GetValue(CancelledOrdersProperty);
            set => SetValue(CancelledOrdersProperty, value);
        }
        public static readonly DependencyProperty CancelledOrdersProperty =
            DependencyProperty.Register(nameof(CancelledOrders), typeof(int), typeof(MainWindow));

        public int CustomerRefusedOrders
        {
            get => (int)GetValue(CustomerRefusedOrdersProperty);
            set => SetValue(CustomerRefusedOrdersProperty, value);
        }
        public static readonly DependencyProperty CustomerRefusedOrdersProperty =
            DependencyProperty.Register(nameof(CustomerRefusedOrders), typeof(int), typeof(MainWindow));

        // === פונקציה שמעדכנת את הנתונים ===
        private void RefreshOrderSummary()
        {
            try
            {
                var managerId = _bl.Admin.GetConfig().BossId;
                var orders = _bl.Order.GetOrders(managerId).ToList();

                TotalOrders = orders.Count;
                OpenOrders = orders.Count(o => o.Status == BO.OrderStatus.Open);
                InProgressOrders = orders.Count(o => o.Status == BO.OrderStatus.InProgress);
                DeliveredOrders = orders.Count(o => o.Status == BO.OrderStatus.Delivered);
                CancelledOrders = orders.Count(o => o.Status == BO.OrderStatus.Cancelled);
                CustomerRefusedOrders = orders.Count(o => o.Status == BO.OrderStatus.CustomerRefused);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order summary:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



    }
}





