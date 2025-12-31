using System;
using System.Windows;
using BlApi;
using BO;

namespace PL.CourierDashboard
{
    /// <summary>
    /// Interaction logic for CourierAreaWindow.xaml
    /// </summary>
    public partial class CourierAreaWindow : Window
    {
        // גישה לשכבת הלוגיקה (BL) דרך ה-Factory [cite: 553]
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _managerId = s_bl.Admin.GetConfig().BossId;

        // מזהה השליח שהתחבר, מועבר בבנאי מה-Login [cite: 1091]
        private readonly int _courierId;

        #region Dependency Properties

        // תכונת תלות עבור השליח המוצג - מאפשרת Data Binding מלא [cite: 1098, 1102]
        public BO.Courier CurrentCourier
        {
            get { return (BO.Courier)GetValue(CurrentCourierProperty); }
            set { SetValue(CurrentCourierProperty, value); }
        }

        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), typeof(CourierAreaWindow), new PropertyMetadata(null));

        // תכונת עזר לבדיקה אם אין הזמנה פעילה (לצורך חסימת שינוי סוג רכב) [cite: 166, 1110]
        public bool HasNoActiveOrder
        {
            get { return (bool)GetValue(HasNoActiveOrderProperty); }
            set { SetValue(HasNoActiveOrderProperty, value); }
        }

        public static readonly DependencyProperty HasNoActiveOrderProperty =
            DependencyProperty.Register("HasNoActiveOrder", typeof(bool), typeof(CourierAreaWindow), new PropertyMetadata(true));

        // תכונת עזר לבדיקה אם השליח יכול לבחור הזמנה חדשה [cite: 874, 1119]
        public bool CanSelectOrder
        {
            get { return (bool)GetValue(CanSelectOrderProperty); }
            set { SetValue(CanSelectOrderProperty, value); }
        }

        public static readonly DependencyProperty CanSelectOrderProperty =
            DependencyProperty.Register("CanSelectOrder", typeof(bool), typeof(CourierAreaWindow), new PropertyMetadata(false));

        #endregion

        public CourierAreaWindow(int id)
        {
            InitializeComponent();
            _courierId = id;

           // טעינת נתונים ראשונית בעת פתיחת החלון [cite: 800]
            refreshCourierData();
        }

       // פונקציית עזר לשליפת נתונים מעודכנים מה-BL ועדכון מצב המסך [cite: 582, 1102]
        private void refreshCourierData()
        {
            try
            {
              // קריאת נתוני השליח מהלוגיקה [cite: 611]
                CurrentCourier = s_bl.Courier.GetCourier(_managerId,_courierId);

                // עדכון משתני העזר ל-Binding ב-UI
                HasNoActiveOrder = (CurrentCourier.CurrentOrder == null); // [cite: 166]
                CanSelectOrder = CurrentCourier.IsActive && HasNoActiveOrder; // [cite: 874]
            }
            catch (Exception ex)
            {
                // הצגת שגיאה למשתמש במקרה של תקלה בשליפה [cite: 1086-1087]
                MessageBox.Show($"Error loading courier details: {ex.Message}", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #region Event Handlers

        // עדכון פרטים אישיים על ידי השליח [cite: 614, 873]
        private void UpdateDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // שליחת אובייקט השליח המעודכן ל-BL [cite: 593]
                s_bl.Courier.UpdateCourier(_managerId,CurrentCourier);
                MessageBox.Show("Personal details updated successfully.", "Update", MessageBoxButton.OK, MessageBoxImage.Information);
                refreshCourierData();
            }
            catch (Exception ex)
            {
                // טיפול בחריגות לוגיות (למשל מרחק לא חוקי) [cite: 589, 1086]
                MessageBox.Show(ex.Message, "Update Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // דיווח על סיום המשלוח הנוכחי [cite: 672-678, 878]
        //private void FinishDelivery_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (CurrentCourier.CurrentOrder != null)
        //        {
        //            // קריאה למתודת סיום הטיפול ב-BL [cite: 677]
        //            s_bl.Courier.FinishDelivery(_courierId, CurrentCourier.OrderInProgress.DeliveryId);
        //            refreshCourierData();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}

        // פתיחת מסך לבחירת הזמנה חדשה [cite: 888]
        // פתיחת מסך בחירת הזמנה לטיפול עבור השליח הנוכחי
        private void OpenSelectOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // יצירת מופע חדש של חלון הבחירה והעברת מזהה השליח בבנאי 
                var selectOrderWin = new SelectOrderWindow(_courierId);

                // פתיחת החלון. אנחנו משתמשים ב-Show ולא ב-ShowDialog 
                // כדי לאפשר למשתמש להמשיך לראות את הדאשבורד שלו במקביל [cite: 800, 812]
                selectOrderWin.Show();
            }
            catch (Exception ex)
            {
               // תפיסת חריגות והצגת הודעה ידידותית למשתמש [cite: 1086, 1087]
                MessageBox.Show($"Could not open selection window: {ex.Message}", "Navigation Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // פתיחת מסך היסטוריית משלוחים אישית [cite: 882]
        private void OpenHistory_Click(object sender, RoutedEventArgs e)
        {
            // TODO: לממש פתיחת חלון CourierHistoryWindow והעברת ה-Id בבנאי
            // new CourierHistoryWindow(_courierId).Show();
        }

        #endregion

        #region Observer Implementation

        // מתודת ההשקפה שתופעל מה-BL בכל שינוי רלוונטי [cite: 1090]
        private void courierObserver()
        {
            // חייבים להשתמש ב-Dispatcher כדי לעדכן את ה-UI מתהליכון אחר (שלב 7) [cite: 926]
            Dispatcher.Invoke(() => refreshCourierData());
        }

        // רישום למשקיף בעת טעינת המסך [cite: 1090]
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // הוספת המסך הנוכחי כמשקיף על ישות השליח הספציפית [cite: 593]
                s_bl.Courier.AddObserver(_courierId, courierObserver);
            }
            catch { /* חריגה שקטה בטעינה */ }
        }

        // ביטול רישום למשקיף בעת סגירת המסך למניעת דליפות זיכרון
        private void Window_Closed(object sender, EventArgs e)
        {
            try
            {
                s_bl.Courier.RemoveObserver(_courierId, courierObserver);
            }
            catch { /* חריגה שקטה בסגירה */ }
        }

        #endregion
    }
}