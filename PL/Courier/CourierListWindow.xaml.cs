using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;

namespace PL.Courier
{
    public partial class CourierListWindow : Window
    {
        // גישה לשכבת ה-BL
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _managerId = s_bl.Admin.GetConfig().BossId;

        public CourierListWindow()
        {
            InitializeComponent();

            // טעינת מזהה המנהל מהקונפיגורציה
            _managerId = s_bl.Admin.GetConfig().BossId;
        }

        // ---------------- Dependency Properties ----------------

        // 1. תכונת התלות שמחזיקה את הרשימה (מקושרת ל-DataGrid ב-XAML)
        public IEnumerable<BO.CourierInList> CourierList
        {
            get { return (IEnumerable<BO.CourierInList>)GetValue(CourierListProperty); }
            set { SetValue(CourierListProperty, value); }
        }

        public static readonly DependencyProperty CourierListProperty =
            DependencyProperty.Register("CourierList", typeof(IEnumerable<BO.CourierInList>), typeof(CourierListWindow), new PropertyMetadata(null));

        public BO.CourierInList SelectedCourier
        {
            get { return (BO.CourierInList)GetValue(SelectedCourierProperty); }
            set { SetValue(SelectedCourierProperty, value); }
        }

        public static readonly DependencyProperty SelectedCourierProperty =
            DependencyProperty.Register("SelectedCourier", typeof(BO.CourierInList), typeof(CourierListWindow), new PropertyMetadata(null));


        // 2. תכונה רגילה שמחזיקה את סוג הסינון שנבחר (מקושרת ל-ComboBox)
        // השתמשנו ב-? כדי ש-null ייחשב כ"הכל"
        public BO.TransportType? SelectedTransportType { get; set; } = TransportType.All;


        // ---------------- Methods (Logic) ----------------

        // פונקציה ראשית לטעינת וסינון הרשימה
        private void RefreshList()
        {
            try
            {
                // שליפת כל השליחים מה-BL
                var tempCouriers = s_bl.Courier.GetCouriers(_managerId);

                // ביצוע סינון אם נבחר משהו ספציפי ב-ComboBox
                // (הנחה: אם SelectedTransportType הוא null, לא מסננים)
                if (SelectedTransportType != TransportType.All)
                {
                    tempCouriers = tempCouriers.Where(c => c.TransportType == SelectedTransportType);
                }

                // עדכון התכונה -> גורם לעדכון אוטומטי במסך
                CourierList = tempCouriers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading list: {ex.Message}");
            }
        }

        // ---------------- Observer Mechanism (Stage 5) ----------------

        // זו הפונקציה שה-BL יקרא לה כשמשהו משתנה
        private void listObserver()
        {
            // חייבים להשתמש ב-Dispatcher כי הקריאה מגיעה מתהליך אחר
            Dispatcher.Invoke(() => RefreshList());
        }

        // בעליית המסך - נרשמים לקבלת עדכונים
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Courier.AddObserver(listObserver); // רישום
            RefreshList(); // טעינה ראשונית
        }

        // בסגירת המסך - מבטלים רישום
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Courier.RemoveObserver(listObserver); // ביטול רישום
        }


        // ---------------- Event Handlers (UI Interactions) ----------------

        // סינון: כשהמשתמש משנה בחירה ב-ComboBox
        private void ComboBoxTransportType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // עדכון משתנה הסינון מתבצע אוטומטית ע"י ה-Binding (אם מוגדר TwoWay)
            // או שאפשר לקחת ידנית מה-Sender.
            // כאן נקרא לרענון הרשימה בהתאם לבחירה החדשה
            RefreshList();
        }

        // הוספה: פתיחת חלון במצב הוספה
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // שים לב: משתמשים ב-Show ולא ShowDialog כדי לאפשר עבודה במקביל (Observer יעשה את העדכון)
            new CourierWindow().Show();
        }

        // עדכון: לחיצה כפולה על שורה
        private void OpenCourier_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            // השורה שנבחרה נכנסת אוטומטית לתוך SelectedItem של ה-DataGrid
            // (אנחנו מניחים שיש לך DataGrid עם שם ב-XAML או משתמשים ב-sender)

            // דרך אלגנטית: ה-sender הוא ה-DataGrid או ה-ListView
            var grid = sender as DataGrid;
            if (grid?.SelectedItem is BO.CourierInList selected)
            {
                new CourierWindow(selected.Id).Show();
            }
        }

        // מחיקה: כפתור מחיקה (אופציונלי, אם הוספת כפתור כזה לכל שורה או כפתור ראשי)
        private void DeleteButton_Click(object sender, RoutedEventArgs e)

        {

            if (SelectedCourier == null)
            {

                MessageBox.Show("Please select a courier to delete.", "Info",

                    MessageBoxButton.OK, MessageBoxImage.Information);

                return;

            }

            if (MessageBox.Show($"Are you sure you want to delete courier '{SelectedCourier.Name}' (ID: {SelectedCourier.Id})?",

                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)

            {
                try

                {
                    s_bl.Courier.DeleteCourier(_managerId, SelectedCourier.Id);

                    MessageBox.Show("Courier deleted successfully!", "Success",

                        MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshList();
                }

                catch (Exception ex)

                {

                    MessageBox.Show($"Error deleting courier:\n{ex.Message}", "Error",

                        MessageBoxButton.OK, MessageBoxImage.Error);

                }

            }

        }
        // פונקציה לכפתור רענון
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshList(); // קריאה לפונקציית העזר שכבר קיימת אצלך
        }

        // פונקציה לכפתור סגירה
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close(); // סגירת החלון הנוכחי
        }


    private bool? _isActiveFilter = null; // null = הכל

        private void ComboBoxIsActive_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var text = ((ComboBoxItem)((ComboBox)sender).SelectedItem).Content?.ToString();
            _isActiveFilter =
                text == "Active" ? true :
                text == "Inactive" ? false :
                (bool?)null;

            RefreshList();
        }



    }
}