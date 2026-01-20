using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BO;
using PL.Helpers;

namespace PL.CourierDashboard
{
    public partial class SelectOrderWindow : Window
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _courierId;
        private readonly int _managerId = s_bl.Admin.GetConfig().BossId;

        // Observer mutex to throttle and serialize refresh requests
        private readonly ObserverMutex _refreshMutex = new();

        // תכונת תלות לרשימת ההזמנות הפתוחות
        public IEnumerable<BO.OpenOrderInList> OpenOrdersList
        {
            get { return (IEnumerable<BO.OpenOrderInList>)GetValue(OpenOrdersListProperty); }
            set { SetValue(OpenOrdersListProperty, value); }
        }

        public static readonly DependencyProperty OpenOrdersListProperty =
            DependencyProperty.Register("OpenOrdersList", typeof(IEnumerable<BO.OpenOrderInList>), typeof(SelectOrderWindow), new PropertyMetadata(null));

        // המאפיין שיחזיק את השורה שנבחרה כרגע ב-DataGrid
        public BO.OpenOrderInList SelectedOrder
        {
            get { return (BO.OpenOrderInList)GetValue(SelectedOrderProperty); }
            set { SetValue(SelectedOrderProperty, value); }
        }

        public static readonly DependencyProperty SelectedOrderProperty =
            DependencyProperty.Register("SelectedOrder", typeof(BO.OpenOrderInList), typeof(SelectOrderWindow), new PropertyMetadata(null));

        public SelectOrderWindow(int courierId)
        {
            InitializeComponent();
            _courierId = courierId;
        }

        // טעינת ההזמנות שמתאימות לשליח (לפי מרחק וסטטוס OPEN)
        private async void refreshList()
        {
            if (_refreshMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new Func<System.Threading.Tasks.Task>(async () =>
            {
                try
                {
                    try
                    {
                        // קריאה למתודה שמחזירה רק הזמנות פתוחות המתאימות למרחק של השליח
                        OpenOrdersList = await s_bl.Order.GetOpenOrders(_courierId, _courierId, OrderStatus.Open, OrderStatus.Open);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error loading orders", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                finally
                {
                    if (await _refreshMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    {
                        refreshList();
                    }
                }
            })).Task;
        }

        private async void CollectOrder_Click(object sender, RoutedEventArgs e)

        {
            // הבדיקה אם נבחר פריט מתבצעת כאן באופן בטוח
            if (SelectedOrder is BO.OpenOrderInList selectedItem)
            {
                try
                {
                    // שימוש ב-selectedItem המקומי שנוצר מה-Pattern Matching
                    await s_bl.Order.AssignOrderToCourier(_courierId, _courierId, selectedItem.OrderId);

                    MessageBox.Show($"Order {selectedItem.OrderId} collected successfully!",
                                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);



                    this.Close(); // חוק 4: סגירה לאחר הצלחה
                }
                catch (Exception ex)
                {
                    // חוק 2: הודעה ברורה בשפה אנושית
                    MessageBox.Show($"פעולת האיסוף נכשלה: {ex.Message}", "שגיאת איסוף",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                // חוק 2: הסבר למשתמש מה חסר
                MessageBox.Show("נא לבחור הזמנה מהרשימה לפני לחיצה על איסוף.", "שימת לב",
                                MessageBoxButton.OK, MessageBoxImage.Information);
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