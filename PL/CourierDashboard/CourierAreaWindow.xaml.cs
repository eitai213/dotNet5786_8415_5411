using System.Windows;

namespace PL.CourierDashboard
{
    public partial class CourierAreaWindow : Window
    {
        public int CourierId { get; }

        public CourierAreaWindow(int courierId)
        {
            CourierId = courierId;
            InitializeComponent();
        }
    }
}
