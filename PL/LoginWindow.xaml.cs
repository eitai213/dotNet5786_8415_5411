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
                var role = _bl.Courier.Login(UserId, Password);

                Window nextWindow =
                    role == "Manager"
                        ? new MainWindow()
                        : new CourierDashboard.CourierAreaWindow(UserId);

                Application.Current.MainWindow = nextWindow;
                nextWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void fast_manger_login(object sender, RoutedEventArgs e)
        {
            // 1. יצירת המופע של חלון המנהל
            Window nextWindow = new MainWindow();

            // 2. הצגת החלון בצורה מודלס (Modeless)
            // השתמש ב-Show() ולא ב-ShowDialog() כדי לא לחסום את חלון ה-Login
            nextWindow.Show();

            // 3. הסרת Close() ושינוי ה-MainWindow
            // אנחנו לא סוגרים את חלון ה-Login כדי שנוכל להמשיך להשתמש בו
            // וגם לא מעדכנים את Application.Current.MainWindow כדי למנוע קריסה בסגירה
        }
    }
}
