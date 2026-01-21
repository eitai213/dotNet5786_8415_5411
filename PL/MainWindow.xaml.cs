using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BO;
using PL.Helpers;

namespace PL
{
    public partial class MainWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;

        // Dedicated observer mutexes to keep UI updates thread-safe and throttled
        private readonly ObserverMutex _clockMutex = new();
        private readonly ObserverMutex _configMutex = new();
        private readonly ObserverMutex _orderSummaryMutex = new();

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


            // רישום ה-MainWindow כמאזין לעדכונים
            _bl.Order.AddObserver(orderSummaryObserver);

            // טעינה ראשונית של הנתונים
            RefreshOrderSummary();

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




        // Optional: new manager password (empty = keep current password)
        public string NewBossPassword
        {
            get => (string)GetValue(NewBossPasswordProperty);
            set => SetValue(NewBossPasswordProperty, value);
        }

        public static readonly DependencyProperty NewBossPasswordProperty =
            DependencyProperty.Register(nameof(NewBossPassword), typeof(string), typeof(MainWindow), new PropertyMetadata(string.Empty));


        // ---------------- UI handlers / helpers ----------------

        private void BtnCouriers_Click(object sender, RoutedEventArgs e)
        {
            var win = new Courier.CourierListWindow();
            win.Show();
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

                // Optional manager password update.
                // If empty -> keep existing password.
                if (!string.IsNullOrWhiteSpace(NewBossPassword))
                {
                    bool strong =
                        NewBossPassword.Length >= 8 &&
                        NewBossPassword.Any(char.IsUpper) &&
                        NewBossPassword.Any(char.IsLower) &&
                        NewBossPassword.Any(char.IsDigit) &&
                        NewBossPassword.Any(ch => !char.IsLetterOrDigit(ch));

                    if (!strong)
                    {
                        MessageBox.Show(
                            "Manager password must be strong:\n- 8+ characters\n- Uppercase + lowercase\n- At least one digit\n- At least one special character",
                            "Weak password",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    // BL will hash and store the password.
                    Configuration.BossPassword = NewBossPassword;
                }

                _bl.Admin.SetConfig(Configuration);
                Configuration = _bl.Admin.GetConfig();

                NewBossPassword = string.Empty;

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




        private void BtnSimulator_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!IsSimulatorRunning)
                {
                    // הפעלה
                    _bl.Admin.startSimulator(Interval);
                    IsSimulatorRunning = true;
                }
                else
                {
                    // עצירה
                    _bl.Admin.stopSimulator();
                    IsSimulatorRunning = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Simulator Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                IsSimulatorRunning = false;
            }
        }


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
                //foreach (var w in others)
                  //  w.Close();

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

        private async void orderSummaryObserver()
        {
            if (_orderSummaryMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new Func<System.Threading.Tasks.Task>(async () =>
            {
                try
                {
                    RefreshOrderSummary();
                }
                finally
                {
                    if (await _orderSummaryMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        orderSummaryObserver();
                }
            })).Task;
        }

        private async void clockObserver()
        {
            if (_clockMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new Func<System.Threading.Tasks.Task>(async () =>
            {
                try
                {
                    CurrentTime = _bl.Admin.GetClock();
                }
                finally
                {
                    if (await _clockMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        clockObserver();
                }
            })).Task;
        }

        private async void configObserver()
        {
            if (_configMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new Func<System.Threading.Tasks.Task>(async () =>
            {
                try
                {
                    Configuration = _bl.Admin.GetConfig();
                }
                finally
                {
                    if (await _configMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        configObserver();
                }
            })).Task;
        }

        // מתודה זו תופעל ברגע שהמשתמש לוחץ על ה-X או סוגר את החלון
        private void Window_Closed(object sender, EventArgs e)
        {
            // סגירה מסודרת של הסימולטור אם הוא רץ
            if (IsSimulatorRunning)
            {
                _bl.Admin.stopSimulator();
            }

            _bl.Admin.RemoveClockObserver(clockObserver);
            _bl.Admin.RemoveConfigObserver(configObserver);
            _bl.Order.RemoveObserver(orderSummaryObserver);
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



        public int LateOrders // Property חדש לסיכום המנהל
        {
            get => (int)GetValue(LateOrdersProperty);
            set => SetValue(LateOrdersProperty, value);
        }
        public static readonly DependencyProperty LateOrdersProperty =
            DependencyProperty.Register(nameof(LateOrders), typeof(int), typeof(MainWindow));

        // קצב התקדמות השעון (בדקות)
        public int Interval
        {
            get { return (int)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(int), typeof(MainWindow), new PropertyMetadata(1));

        // דגל המסמן אם הסימולטור רץ
        public bool IsSimulatorRunning
        {
            get { return (bool)GetValue(IsSimulatorRunningProperty); }
            set { SetValue(IsSimulatorRunningProperty, value); }
        }
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));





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









