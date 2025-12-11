using System;
using System.Windows;
using System.Windows.Threading;
using BO;                 // 👈 חשוב! כדי להשתמש ב-BO.Config בלי בלבול

namespace PL
{
    public partial class MainWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;
        private readonly DispatcherTimer _clockTimer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            InitClock();
            LoadConfigData();
        }

        /// <summary>
        /// מציג את השעון הלוגי של המערכת (לא DateTime.Now)
        /// בעזרת IAdmin.GetClock
        /// </summary>
        private void InitClock()
        {
            _clockTimer.Interval = TimeSpan.FromSeconds(1);
            _clockTimer.Tick += (s, e) =>
            {
                DateTime logicalClock = _bl.Admin.GetClock();
                ClockText.Text = logicalClock.ToString("dd/MM/yyyy HH:mm:ss");
            };
            _clockTimer.Start();
        }

        /// <summary>
        /// טוען את כל נתוני ה-Config דרך IAdmin.GetConfig
        /// ומציג אותם בבקרי המסך.
        /// </summary>
        private void LoadConfigData()
        {
            BO.Config cfg = _bl.Admin.GetConfig();

            BossIdText.Text = cfg.BossId.ToString();
            CompanyAddressText.Text = cfg.CompanyAddress ?? "Not defined";
            LocationText.Text = $"{cfg.Latitude ?? 0:F4}, {cfg.Longitude ?? 0:F4}";
            MaxTimeText.Text = $"{cfg.MaxTimeSupplyRange.TotalMinutes} min";
            SpeedText.Text = $"{cfg.AverageCarSpeed} km/h";
            RiskRangeText.Text = $"{cfg.RiskRange.TotalMinutes} min";
        }

        private void BtnCouriers_Click(object sender, RoutedEventArgs e)
        {
            var win = new Courier.CourierListWindow();
            win.ShowDialog();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            var win = new Order.OrderListWindow();
            win.ShowDialog();
        }

        private void BtnConfig_Click(object sender, RoutedEventArgs e)
        {
            var win = new Config.ConfigWindow();
            win.ShowDialog();
            LoadConfigData();
        }
    }
}
