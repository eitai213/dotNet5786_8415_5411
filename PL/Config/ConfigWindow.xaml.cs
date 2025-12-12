using System;
using System.Windows;
using BO;

namespace PL.Config
{
    public partial class ConfigWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;

        public ConfigWindow()
        {
            InitializeComponent();
            LoadConfig();
            CurrentClock = _bl.Admin.GetClock();
        }

        // ------------- Dependency Properties -------------

        public int BossId
        {
            get => (int)GetValue(BossIdProperty);
            set => SetValue(BossIdProperty, value);
        }
        public static readonly DependencyProperty BossIdProperty =
            DependencyProperty.Register("BossId", typeof(int), typeof(ConfigWindow));

        public string BossPassword
        {
            get => (string)GetValue(BossPasswordProperty);
            set => SetValue(BossPasswordProperty, value);
        }
        public static readonly DependencyProperty BossPasswordProperty =
            DependencyProperty.Register("BossPassword", typeof(string), typeof(ConfigWindow), new PropertyMetadata(string.Empty));

        public string CompanyAddress
        {
            get => (string)GetValue(CompanyAddressProperty);
            set => SetValue(CompanyAddressProperty, value);
        }
        public static readonly DependencyProperty CompanyAddressProperty =
            DependencyProperty.Register("CompanyAddress", typeof(string), typeof(ConfigWindow), new PropertyMetadata(string.Empty));

        public double Latitude
        {
            get => (double)GetValue(LatitudeProperty);
            set => SetValue(LatitudeProperty, value);
        }
        public static readonly DependencyProperty LatitudeProperty =
            DependencyProperty.Register("Latitude", typeof(double), typeof(ConfigWindow));

        public double Longitude
        {
            get => (double)GetValue(LongitudeProperty);
            set => SetValue(LongitudeProperty, value);
        }
        public static readonly DependencyProperty LongitudeProperty =
            DependencyProperty.Register("Longitude", typeof(double), typeof(ConfigWindow));

        public double MaxAirDistance
        {
            get => (double)GetValue(MaxAirDistanceProperty);
            set => SetValue(MaxAirDistanceProperty, value);
        }
        public static readonly DependencyProperty MaxAirDistanceProperty =
            DependencyProperty.Register("MaxAirDistance", typeof(double), typeof(ConfigWindow));

        public double AverageCarSpeed
        {
            get => (double)GetValue(AverageCarSpeedProperty);
            set => SetValue(AverageCarSpeedProperty, value);
        }
        public static readonly DependencyProperty AverageCarSpeedProperty =
            DependencyProperty.Register("AverageCarSpeed", typeof(double), typeof(ConfigWindow));

        public double AverageMCSpeed
        {
            get => (double)GetValue(AverageMCSpeedProperty);
            set => SetValue(AverageMCSpeedProperty, value);
        }
        public static readonly DependencyProperty AverageMCSpeedProperty =
            DependencyProperty.Register("AverageMCSpeed", typeof(double), typeof(ConfigWindow));

        public double AverageBCSpeed
        {
            get => (double)GetValue(AverageBCSpeedProperty);
            set => SetValue(AverageBCSpeedProperty, value);
        }
        public static readonly DependencyProperty AverageBCSpeedProperty =
            DependencyProperty.Register("AverageBCSpeed", typeof(double), typeof(ConfigWindow));

        public double AverageWalkSpeed
        {
            get => (double)GetValue(AverageWalkSpeedProperty);
            set => SetValue(AverageWalkSpeedProperty, value);
        }
        public static readonly DependencyProperty AverageWalkSpeedProperty =
            DependencyProperty.Register("AverageWalkSpeed", typeof(double), typeof(ConfigWindow));

        public TimeSpan MaxTimeSupplyRange
        {
            get => (TimeSpan)GetValue(MaxTimeSupplyRangeProperty);
            set => SetValue(MaxTimeSupplyRangeProperty, value);
        }
        public static readonly DependencyProperty MaxTimeSupplyRangeProperty =
            DependencyProperty.Register("MaxTimeSupplyRange", typeof(TimeSpan), typeof(ConfigWindow));

        public TimeSpan RiskRange
        {
            get => (TimeSpan)GetValue(RiskRangeProperty);
            set => SetValue(RiskRangeProperty, value);
        }
        public static readonly DependencyProperty RiskRangeProperty =
            DependencyProperty.Register("RiskRange", typeof(TimeSpan), typeof(ConfigWindow));

        public TimeSpan UnActiveTimeRange
        {
            get => (TimeSpan)GetValue(UnActiveTimeRangeProperty);
            set => SetValue(UnActiveTimeRangeProperty, value);
        }
        public static readonly DependencyProperty UnActiveTimeRangeProperty =
            DependencyProperty.Register("UnActiveTimeRange", typeof(TimeSpan), typeof(ConfigWindow));

        // --- New property: current system clock ---
        public DateTime CurrentClock
        {
            get => (DateTime)GetValue(CurrentClockProperty);
            set => SetValue(CurrentClockProperty, value);
        }
        public static readonly DependencyProperty CurrentClockProperty =
            DependencyProperty.Register("CurrentClock", typeof(DateTime), typeof(ConfigWindow));

        // ------------- Load / Save / Reset -------------

        private void LoadConfig()
        {
            var config = _bl.Admin.GetConfig();

            BossId = config.BossId;
            BossPassword = config.BossPassword ?? "";
            CompanyAddress = config.CompanyAddress ?? "";
            Latitude = config.Latitude ?? 0;
            Longitude = config.Longitude ?? 0;
            MaxAirDistance = config.MaxAirDistance ?? 0;
            AverageCarSpeed = config.AverageCarSpeed;
            AverageMCSpeed = config.AverageMCSpeed;
            AverageBCSpeed = config.AverageBCSpeed;
            AverageWalkSpeed = config.AverageWalkSpeed;
            MaxTimeSupplyRange = config.MaxTimeSupplyRange;
            RiskRange = config.RiskRange;
            UnActiveTimeRange = config.UnActiveTimeRange;
        }

        private void SaveConfig()
        {
            var config = new BO.Config
            {
                BossId = BossId,
                BossPassword = BossPassword,
                CompanyAddress = CompanyAddress,
                Latitude = Latitude,
                Longitude = Longitude,
                MaxAirDistance = MaxAirDistance,
                AverageCarSpeed = AverageCarSpeed,
                AverageMCSpeed = AverageMCSpeed,
                AverageBCSpeed = AverageBCSpeed,
                AverageWalkSpeed = AverageWalkSpeed,
                MaxTimeSupplyRange = MaxTimeSupplyRange,
                RiskRange = RiskRange,
                UnActiveTimeRange = UnActiveTimeRange
            };

            _bl.Admin.SetConfig(config);
        }

        // ------------- Event Handlers -------------

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveConfig();
                MessageBox.Show("Configuration saved successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving configuration:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadConfig();
                MessageBox.Show("Configuration reset to current values.", "Reset",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting configuration:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.PasswordBox pb)
                BossPassword = pb.Password;
        }

        // ----------- New clock control section -----------

        private void AddMinute_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _bl.Admin.ForwardClock(BO.TimeUnit.MINUTE);
                CurrentClock = _bl.Admin.GetClock();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error advancing clock:\n{ex.Message}", "Clock Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddHour_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _bl.Admin.ForwardClock(BO.TimeUnit.HOUR);
                CurrentClock = _bl.Admin.GetClock();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error advancing clock:\n{ex.Message}", "Clock Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddDay_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _bl.Admin.ForwardClock(BO.TimeUnit.DAY);
                CurrentClock = _bl.Admin.GetClock();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error advancing clock:\n{ex.Message}", "Clock Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
