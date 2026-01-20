using PL.CourierDashboard;
using System.Windows;
using System.Windows.Threading;
using PL.Helpers;

namespace PL.CourierDashboard // חייב להיות תואם ל-x:Class ב-XAML
{
    public partial class CourierAreaWindow : Window
    {
        // גישה ל-IBl דרך ה-Factory
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _courierId;
        private readonly int _managerId;

        // Observer mutex to throttle and serialize courier refresh requests
        private readonly ObserverMutex _courierMutex = new();

        #region Dependency Properties
        // תכונת תלות עבור השליח - מאפשרת עדכון אוטומטי של ה-UI
        public BO.Courier CurrentCourier
        {
            get { return (BO.Courier)GetValue(CurrentCourierProperty); }
            set { SetValue(CurrentCourierProperty, value); }
        }

        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), typeof(CourierAreaWindow), new PropertyMetadata(null));

        // תכונת עזר לבדיקה אם אין הזמנה פעילה
        public bool HasNoActiveOrder
        {
            get { return (bool)GetValue(HasNoActiveOrderProperty); }
            set { SetValue(HasNoActiveOrderProperty, value); }
        }

        public static readonly DependencyProperty HasNoActiveOrderProperty =
            DependencyProperty.Register("HasNoActiveOrder", typeof(bool), typeof(CourierAreaWindow), new PropertyMetadata(true));

        // Optional: new password for the courier (empty = keep current password)
        public string NewPassword
        {
            get { return (string)GetValue(NewPasswordProperty); }
            set { SetValue(NewPasswordProperty, value); }
        }

        public static readonly DependencyProperty NewPasswordProperty =
            DependencyProperty.Register(nameof(NewPassword), typeof(string), typeof(CourierAreaWindow), new PropertyMetadata(string.Empty));
        #endregion


        public CourierAreaWindow(int id)
        {
            InitializeComponent();
            _courierId = id;
            _managerId = s_bl.Admin.GetConfig().BossId;

            // הגדרת מקור הנתונים של החלון לעצמו לצורך Binding ל-Dependency Properties
            this.DataContext = this;

            // 1. רישום למשקיף (Observer) דרך ה-BL בעת יצירת החלון
            s_bl.Courier.AddObserver(_courierId, CourierObserverAction);

            // 2. הסרת הרישום בעת סגירת החלון למניעת דליפות זיכרון
            this.Closed += (s, e) => s_bl.Courier.RemoveObserver(_courierId, CourierObserverAction);

            refreshCourierData();
        }



        /// <summary>
        /// מתודת ה-Callback שתיקרא על ידי ה-BL בכל פעם שיש עדכון לשליח
        /// </summary>
        private async void CourierObserverAction()
        {
            if (_courierMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new System.Func<System.Threading.Tasks.Task>(async () =>
            {
                try
                {
                    refreshCourierData();
                }
                finally
                {
                    if (await _courierMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        CourierObserverAction();
                }
            })).Task;
        }

        /// <summary>
        /// שליפת נתונים מעודכנים ורענון מצב ה-UI
        /// </summary>
        private void refreshCourierData()
        {
            try
            {
                // שליפת השליח המעודכן (כולל ה-CurrentOrder המחושב ב-BL)
                CurrentCourier = s_bl.Courier.GetCourier(_courierId, _courierId);

                // עדכון משתני העזר עבור ה-Bindings ב-XAML
                HasNoActiveOrder = (CurrentCourier.CurrentOrder == null); //
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update Error: {ex.Message}", "System", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #region Event Handlers
        private void OpenSelectOrder_Click(object sender, RoutedEventArgs e)
        {
            // פתיחת חלון בחירת הזמנה חדשה

            if(CurrentCourier.IsActive == false)
            {
                MessageBox.Show("Your employment is inactive. You cannot accept new orders.", "Inactive Courier", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new SelectOrderWindow(_courierId).Show();
        }

        private void UpdateDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // If user typed a new password, validate strength and send it to BL.
                if (!string.IsNullOrWhiteSpace(NewPassword))
                {
                    bool strong =
                        NewPassword.Length >= 8 &&
                        NewPassword.Any(char.IsUpper) &&
                        NewPassword.Any(char.IsLower) &&
                        NewPassword.Any(char.IsDigit) &&
                        NewPassword.Any(ch => !char.IsLetterOrDigit(ch));

                    if (!strong)
                    {
                        MessageBox.Show(
                            "Password must be strong:\n- 8+ characters\n- Uppercase + lowercase\n- At least one digit\n- At least one special character",
                            "Weak password",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    // BL will hash/store; empty keeps the existing password.
                    CurrentCourier.Password = NewPassword;
                }

                s_bl.Courier.UpdateCourier(_courierId, CurrentCourier);
                MessageBox.Show("Details updated.");

                // Clear the password box after success
                NewPassword = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fail", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        #endregion

        #region Closing Order Logic

        // רשימת האפשרויות לסגירת הזמנה (סינון ה-Enum)
        public IEnumerable<BO.OrderStatus> ClosingStatuses { get; } = new[]
        {
            BO.OrderStatus.Delivered,
            BO.OrderStatus.CustomerRefused,
            BO.OrderStatus.Cancelled
        };

        // הסטטוס שנבחר ב-ComboBox
        public BO.OrderStatus SelectedClosingStatus
        {
            get { return (BO.OrderStatus)GetValue(SelectedClosingStatusProperty); }
            set { SetValue(SelectedClosingStatusProperty, value); }
        }

        public static readonly DependencyProperty SelectedClosingStatusProperty =
            DependencyProperty.Register("SelectedClosingStatus", typeof(BO.OrderStatus), typeof(CourierAreaWindow), new PropertyMetadata(BO.OrderStatus.Delivered));

        #endregion


        private void FinishDelivery_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentCourier.CurrentOrder == null) return;

                s_bl.Order.CompleteOrder(_courierId, _courierId,
                    CurrentCourier.CurrentOrder.DeliveryId, SelectedClosingStatus
                );

                // עדכון מקומי: כדי ש-WPF יזהה את השינוי ב-CurrentOrder, 
                // לפעמים צריך לרענן את האובייקט הראשי אם אין לו NotifyPropertyChanged
                var tempCourier = CurrentCourier;
                tempCourier.CurrentOrder = null;
                CurrentCourier = null; // "ניקוי" זמני
                CurrentCourier = tempCourier; // הצבה מחדש גורמת ל-Binding לפעול

                MessageBox.Show($"המשלוח נסגר בהצלחה בסטטוס: {SelectedClosingStatus}", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // חוק 2: אסור להשתמש ב-ex.Message הטכני בלבד
                MessageBox.Show("חלה שגיאה בעת סגירת המשלוח. אנא וודא שבחרת סיבת סגירה ונסה שוב.",
                                "שגיאה בעדכון", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenHistory_Click(object sender, RoutedEventArgs e)
        {
            // פתיחת חלון ההיסטוריה והעברת ה-Id שקיבלנו בבנאי
            new CourierHistoryWindow(_courierId).Show();
        }
    }
}
