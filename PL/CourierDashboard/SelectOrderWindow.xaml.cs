using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BO;

namespace PL.CourierDashboard
{
    public partial class SelectOrderWindow : Window
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _courierId;
        private readonly int _managerId = s_bl.Admin.GetConfig().BossId;

        // תכונת תלות לרשימת ההזמנות הפתוחות
        public IEnumerable<BO.OpenOrderInList> OpenOrdersList
        {
            get { return (IEnumerable<BO.OpenOrderInList>)GetValue(OpenOrdersListProperty); }
            set { SetValue(OpenOrdersListProperty, value); }
        }

        public static readonly DependencyProperty OpenOrdersListProperty =
            DependencyProperty.Register("OpenOrdersList", typeof(IEnumerable<BO.OpenOrderInList>), typeof(SelectOrderWindow), new PropertyMetadata(null));

        public SelectOrderWindow(int courierId)
        {
            InitializeComponent();
            _courierId = courierId;
        }

        // טעינת ההזמנות שמתאימות לשליח (לפי מרחק וסטטוס OPEN)
        private void refreshList()
        {
            try
            {
                // קריאה למתודה שמחזירה רק הזמנות פתוחות המתאימות למרחק של השליח
                OpenOrdersList = s_bl.Order.GetOpenOrders(_courierId, _courierId,OrderStatus.Open,OrderStatus.Open);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error loading orders", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CollectOrder_Click(object sender, RoutedEventArgs e)
        {
            // הערה: לפי חוק 8, עדיף להשתמש ב-Command. 
            // אם בכל זאת משתמשים ב-Event, נשלוף את הנתון מה-SelectedItem של הרשימה (DataBinding)
            // ולא דרך ה-Sender של הכפתור.

            if (sender is Button button && button.CommandParameter is BO.OpenOrderInList selectedOrder)
            {
                try
                {
                    s_bl.Order.AssignOrderToCourier(_courierId, _courierId, selectedOrder.OrderId);

                    MessageBox.Show($"Order {selectedOrder.OrderId} collected successfully!",
                                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    // חוק 4: מסך העדכון ייסגר לאחר הצלחה
                    this.Close();
                }
                catch (Exception ex)
                {
                    // עמידה בחוק 1 ו-2: תפיסת השגיאה והצגתה בשפה אנושית
                    // אנחנו לוקחים את ה-Message מה-BL כי הוא מכיל את הסיבה העסקית לכישלון
                    string userFriendlyMessage = $"פעולת האיסוף נכשלה: {ex.Message}";

                    MessageBox.Show(userFriendlyMessage,
                                    "שגיאת איסוף",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            refreshList();
            s_bl.Order.AddObserver(refreshList); // עדכון אוטומטי אם רשימת ההזמנות משתנה [cite: 2227]
        }

        private void Window_Closed(object sender, EventArgs e) => s_bl.Order.RemoveObserver(refreshList);

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}