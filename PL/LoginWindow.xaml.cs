using PL.Courier;
using System;
using System.Windows;

namespace PL
{
    public partial class LoginWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;

        public static readonly DependencyProperty UserIdProperty =
            DependencyProperty.Register(nameof(UserId), typeof(int), typeof(LoginWindow), new PropertyMetadata(0));

        public int UserId
        {
            get => (int)GetValue(UserIdProperty);
            set => SetValue(UserIdProperty, value);
        }

        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register(nameof(Password), typeof(string), typeof(LoginWindow), new PropertyMetadata(""));

        public string Password
        {
            get => (string)GetValue(PasswordProperty);
            set => SetValue(PasswordProperty, value);
        }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var role = _bl.Courier.Login(UserId, Password); // כבר קיים אצלך :contentReference[oaicite:3]{index=3}

                Window nextWindow =
                    role == "Manager"
                        ? new MainWindow()
                        : new CourierDashboard.CourierAreaWindow(UserId);

                Application.Current.MainWindow = nextWindow; // ✅ חשוב
                nextWindow.Show();

                Close(); // סוגר את ה-Login
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void fast_manger_login(object sender ,RoutedEventArgs e) {
            Window Window = new MainWindow();
            Window.Show();
        }
    }
}
