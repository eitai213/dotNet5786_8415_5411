using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BO;

namespace PL.Courier
{
    public partial class CourierWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;
        private readonly int _managerId;
        private readonly int? _courierId;

        public CourierWindow(int? courierId = null)
        {
            InitializeComponent();

            // populate ComboBox source with all TransportType enum values so selection works and refresh reflects choice
            TransportTypes = Enum.GetValues(typeof(TransportType)).Cast<TransportType>().ToList();

            _managerId = _bl.Admin.GetConfig().BossId;
            _courierId = courierId;

            if (_courierId.HasValue)
                LoadCourier(_courierId.Value);
            else
                ResetFields();
        }

        // ---------------- Dependency Properties ----------------

        public int Id
        {
            get => (int)GetValue(IdProperty);
            set => SetValue(IdProperty, value);
        }
        public static readonly DependencyProperty IdProperty =
            DependencyProperty.Register("Id", typeof(int), typeof(CourierWindow));

        public string Name
        {
            get => (string)GetValue(NameProperty);
            set => SetValue(NameProperty, value);
        }
        public static readonly DependencyProperty NameProperty =
            DependencyProperty.Register("Name", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        public string Email
        {
            get => (string)GetValue(EmailProperty);
            set => SetValue(EmailProperty, value);
        }
        public static readonly DependencyProperty EmailProperty =
            DependencyProperty.Register("Email", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        public string PhoneNumber
        {
            get => (string)GetValue(PhoneNumberProperty);
            set => SetValue(PhoneNumberProperty, value);
        }
        public static readonly DependencyProperty PhoneNumberProperty =
            DependencyProperty.Register("PhoneNumber", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        public string Password
        {
            get => (string)GetValue(PasswordProperty);
            set => SetValue(PasswordProperty, value);
        }
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register("Password", typeof(string), typeof(CourierWindow), new PropertyMetadata(string.Empty));

        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }
        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register("IsActive", typeof(bool), typeof(CourierWindow));

        public double? MaxDistance
        {
            get => (double?)GetValue(MaxDistanceProperty);
            set => SetValue(MaxDistanceProperty, value);
        }
        public static readonly DependencyProperty MaxDistanceProperty =
            DependencyProperty.Register("MaxDistance", typeof(double?), typeof(CourierWindow));

        public TransportType TransportType
        {
            get => (TransportType)GetValue(TransportTypeProperty);
            set => SetValue(TransportTypeProperty, value);
        }
        public static readonly DependencyProperty TransportTypeProperty =
            DependencyProperty.Register("TransportType", typeof(TransportType), typeof(CourierWindow));

        public List<TransportType> TransportTypes
        {
            get => (List<TransportType>)GetValue(TransportTypesProperty);
            set => SetValue(TransportTypesProperty, value);
        }
        public static readonly DependencyProperty TransportTypesProperty =
            DependencyProperty.Register("TransportTypes", typeof(List<TransportType>), typeof(CourierWindow));

        // ---------------- Methods ----------------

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
                IsActive = courier.IsActive;
                MaxDistance = courier.MaxDistance;
                TransportType = courier.TransportType;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courier:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetFields()
        {
            Id = 0;
            Name = string.Empty;
            Email = string.Empty;
            PhoneNumber = string.Empty;
            Password = string.Empty;
            IsActive = true;
            MaxDistance = null;
            TransportType = TransportType.Car;
        }

        /// <summary>
        /// Save courier. If courier.Id == 0 -> Add.
        /// If Id != 0 -> try Update; if Update reports not found, call Add.
        /// Returns true if created, false if updated.
        /// </summary>
        private bool SaveCourier()
        {
            var courier = new BO.Courier
            {
                Id = Id,
                Name = Name,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Password = Password,
                IsActive = IsActive,
                MaxDistance = MaxDistance,
                TransportType = TransportType,
                StartTime = DateTime.Now
            };

            // New courier (auto id) -> Add
            if (courier.Id == 0)
            {
                _bl.Courier.AddCourier(_managerId, courier);
                return true; // created
            }

            // Existing id -> try update; if not found, add as new with provided id
            try
            {
                _bl.Courier.UpdateCourier(_managerId, courier);
                return false; // updated
            }
            catch (BO.BlDoesNotExistException)
            {
                // If update failed because courier not found -> create with provided id
                _bl.Courier.AddCourier(_managerId, courier);
                return true; // created
            }
        }

        // ---------------- Event Handlers ----------------

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool created = SaveCourier();

                string message = created
                    ? "Courier added successfully!"
                    : "Courier updated successfully!";

                MessageBox.Show(message, "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving courier:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            if (_courierId.HasValue)
                LoadCourier(_courierId.Value);
            else
                ResetFields();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.PasswordBox pb)
                Password = pb.Password;
        }

        // ---------------- Observer Implementation (Stage 5) ----------------

        // 1. מתודת ההשקפה - תיקרא אוטומטית כשיש שינוי ב-BL
        private void courierObserver()
        {
            // אם אנחנו במצב עדכון (יש ID), טען מחדש את הנתונים
            if (_courierId.HasValue)
            {
                // שימוש ב-Dispatcher כדי לעדכן את ה-UI מתהליכון אחר
                Dispatcher.Invoke(() => LoadCourier(_courierId.Value));
            }
        }

        // 2. רישום לאירוע טעינת המסך
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // נרשמים להאזנה רק אם אנחנו במצב עדכון (יש ID קיים)
            if (_courierId.HasValue)
            {
                try
                {
                    _bl.Courier.AddObserver(_courierId.Value, courierObserver);
                }
                catch { }
            }
        }

        // 3. רישום לאירוע סגירת המסך
        private void Window_Closed(object sender, EventArgs e)
        {
            // הסרת הרישום כדי למנוע דליפת זיכרון
            if (_courierId.HasValue)
            {
                try
                {
                    _bl.Courier.RemoveObserver(_courierId.Value, courierObserver);
                }
                catch { }
            }
        }
    }
}
