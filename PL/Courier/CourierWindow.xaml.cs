using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BO;
using PL.Helpers;

namespace PL.Courier
{
    public partial class CourierWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;
        private readonly int _managerId;
        private readonly int? _courierId;

        // Observer mutex to throttle and serialize courier refresh requests
        private readonly ObserverMutex _courierMutex = new();

        public CourierWindow(int? courierId = null)
        {
            InitializeComponent(); 
            _managerId = _bl.Admin.GetConfig().BossId;
            _courierId = courierId;

            HasOrderInProgress = false;
            OrderInProgressList = Array.Empty<OrderInProgress>();

            if (_courierId.HasValue)
                LoadCourier(_courierId.Value);
            else
                ResetFields();
        }

        // Dependency Properties

        public int Id { get => (int)GetValue(IdProperty); set => SetValue(IdProperty, value); }
        public static readonly DependencyProperty IdProperty =
            DependencyProperty.Register("Id", typeof(int), typeof(CourierWindow));

        public string Name { get => (string)GetValue(NameProperty); set => SetValue(NameProperty, value); }
        public static readonly DependencyProperty NameProperty =
            DependencyProperty.Register("Name", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        public string Email { get => (string)GetValue(EmailProperty); set => SetValue(EmailProperty, value); }
        public static readonly DependencyProperty EmailProperty =
            DependencyProperty.Register("Email", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        public string PhoneNumber { get => (string)GetValue(PhoneNumberProperty); set => SetValue(PhoneNumberProperty, value); }
        public static readonly DependencyProperty PhoneNumberProperty =
            DependencyProperty.Register("PhoneNumber", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        public string Password { get => (string)GetValue(PasswordProperty); set => SetValue(PasswordProperty, value); }
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register("Password", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        // ✅ Changed from IsActive to IsCourierActive
        public bool IsCourierActive { get => (bool)GetValue(IsCourierActiveProperty); set => SetValue(IsCourierActiveProperty, value); }
        public static readonly DependencyProperty IsCourierActiveProperty =
            DependencyProperty.Register(nameof(IsCourierActive), typeof(bool), typeof(CourierWindow));

        public double? MaxDistance { get => (double?)GetValue(MaxDistanceProperty); set => SetValue(MaxDistanceProperty, value); }
        public static readonly DependencyProperty MaxDistanceProperty =
            DependencyProperty.Register("MaxDistance", typeof(double?), typeof(CourierWindow));

        public TransportType TransportType { get => (TransportType)GetValue(TransportTypeProperty); set => SetValue(TransportTypeProperty, value); }
        public static readonly DependencyProperty TransportTypeProperty =
            DependencyProperty.Register("TransportType", typeof(TransportType), typeof(CourierWindow));

        public List<TransportType> TransportTypes { get => (List<TransportType>)GetValue(TransportTypesProperty); set => SetValue(TransportTypesProperty, value); }
        public static readonly DependencyProperty TransportTypesProperty =
            DependencyProperty.Register("TransportTypes", typeof(List<TransportType>), typeof(CourierWindow));

        public bool HasOrderInProgress { get => (bool)GetValue(HasOrderInProgressProperty); set => SetValue(HasOrderInProgressProperty, value); }
        public static readonly DependencyProperty HasOrderInProgressProperty =
            DependencyProperty.Register("HasOrderInProgress", typeof(bool), typeof(CourierWindow), new PropertyMetadata(false));

        public IEnumerable<OrderInProgress> OrderInProgressList
        {
            get => (IEnumerable<OrderInProgress>)GetValue(OrderInProgressListProperty);
            set => SetValue(OrderInProgressListProperty, value);
        }
        public static readonly DependencyProperty OrderInProgressListProperty =
            DependencyProperty.Register("OrderInProgressList", typeof(IEnumerable<OrderInProgress>), typeof(CourierWindow),
                new PropertyMetadata(Array.Empty<OrderInProgress>()));

        // Methods

        private void LoadCourier(int id)
        {
            try
            {
                var courier = _bl.Courier.GetCourier(_managerId, id);
                Id = courier.Id;
                Name = courier.Name;
                Email = courier.Email;
                PhoneNumber = courier.PhoneNumber;
                Password = courier.Password;
                IsCourierActive = courier.IsActive;
                MaxDistance = courier.MaxDistance;
                TransportType = courier.TransportType;

                var currentOrder = courier.CurrentOrder;
                HasOrderInProgress = currentOrder != null;
                OrderInProgressList = currentOrder != null ? new[] { currentOrder } : Array.Empty<OrderInProgress>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courier:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                HasOrderInProgress = false;
                OrderInProgressList = Array.Empty<OrderInProgress>();
            }
        }

        private void ResetFields()
        {
            Id = 0;
            Name = Email = PhoneNumber = Password = string.Empty;
            IsCourierActive = true;
            MaxDistance = null;
            TransportType = TransportType.Car;
            HasOrderInProgress = false;
            OrderInProgressList = Array.Empty<OrderInProgress>();
        }

        private bool SaveCourier()
        {
            var courier = new BO.Courier
            {
                Id = Id,
                Name = Name,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Password = Password,
                IsActive = IsCourierActive,
                MaxDistance = MaxDistance,
                TransportType = TransportType,
                StartTime = DateTime.Now
            };

            if (_courierId.HasValue)
            {
                _bl.Courier.UpdateCourier(_managerId, courier);
                return false;
            }
            else
            {
                _bl.Courier.AddCourier(_managerId, courier);
                return true;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. בדיקת תקינות תעודת זהות (בדיוק 9 ספרות)
                if (!System.Text.RegularExpressions.Regex.IsMatch(Id.ToString(), @"^\d{9}$"))
                {
                    MessageBox.Show("תעודת הזהות חייבת להכיל בדיוק 9 ספרות.", "שגיאת קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 2. בדיקת שם (רק אותיות בעברית/אנגלית ורווחים)
                if (string.IsNullOrWhiteSpace(Name) || !System.Text.RegularExpressions.Regex.IsMatch(Name, @"^[a-zA-Zא-ת\s]+$"))
                {
                    MessageBox.Show("שם השליח חייב להכיל אותיות בלבד.", "שגיאת קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 3. בדיקת מייל (חייב להסתיים ב-@gmail.com)
                if (string.IsNullOrWhiteSpace(Email) || !Email.ToLower().EndsWith("@gmail.com"))
                {
                    MessageBox.Show("כתובת המייל חייבת להיות תקינה ולהסתיים ב-@gmail.com.", "שגיאת קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 4. בדיקת מספר טלפון (מתחיל ב-05 ובדיוק 10 ספרות)
                if (string.IsNullOrWhiteSpace(PhoneNumber) || !System.Text.RegularExpressions.Regex.IsMatch(PhoneNumber, @"^05\d{8}$"))
                {
                    MessageBox.Show("מספר הטלפון חייב להיות בן 10 ספרות ולהתחיל ב-05.", "שגיאת קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 5. בדיקת סיסמה (אם המשתמש הזין סיסמה חדשה - היא חייבת להיות חזקה)
                if (!string.IsNullOrWhiteSpace(Password))
                {
                    bool strong =
                        Password.Length >= 8 &&
                        Password.Any(char.IsUpper) &&
                        Password.Any(char.IsLower) &&
                        Password.Any(char.IsDigit) &&
                        Password.Any(ch => !char.IsLetterOrDigit(ch));

                    if (!strong)
                    {
                        MessageBox.Show(
                            "Password must be strong:\n- 8+ characters\n- Uppercase + lowercase\n- At least one digit\n- At least one special character",
                            "Weak password",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }
                }


                // אם כל הבדיקות עברו - נבצע את השמירה
                bool created = SaveCourier();

                MessageBox.Show(created ? "השליח נוסף בהצלחה!" : "פרטי השליח עודכנו בהצלחה!",
                    "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);

                Close(); // סגירת החלון לאחר הצלחה
            }
            catch (Exception ex)
            {
                // חוק 2: הצגת הודעה ברורה בשפה אנושית
                MessageBox.Show($"חלה שגיאה בעת שמירת נתוני השליח: {ex.Message}",
                    "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            if (_courierId.HasValue)
                LoadCourier(_courierId.Value);
            else
                ResetFields();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        private async void courierObserver()
        {
            if (_courierId == null || _courierMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            await Dispatcher.BeginInvoke(new System.Func<System.Threading.Tasks.Task>(async () =>
            {
                try
                {
                    LoadCourier(_courierId.Value);
                }
                finally
                {
                    if (await _courierMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        courierObserver();
                }
            })).Task;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (_courierId.HasValue)
            {
                try { _bl.Courier.AddObserver(_courierId.Value, courierObserver); } catch { }
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_courierId.HasValue)
            {
                try { _bl.Courier.RemoveObserver(_courierId.Value, courierObserver); } catch { }
            }
        }
    }
}
