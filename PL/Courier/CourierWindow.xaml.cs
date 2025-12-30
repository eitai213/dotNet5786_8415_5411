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

            _managerId = _bl.Admin.GetConfig().BossId;
            _courierId = courierId;

            TransportTypes = Enum.GetValues(typeof(TransportType)).Cast<TransportType>().ToList();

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

        private void SaveCourier()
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

            if (_courierId.HasValue)
            {
                _bl.Courier.UpdateCourier(_managerId, courier);
            }
            else
            {
                // מצב הוספה: מחייבים שהמשתמש הזין ID תקין (לא 0)
                if (Id <= 0)
                    throw new Exception("Please enter a valid ID (positive number).");

                _bl.Courier.AddCourier(_managerId, courier);
            }
        }


        // ---------------- Event Handlers ----------------

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveCourier();

                string message = Id == 0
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
    }
}
