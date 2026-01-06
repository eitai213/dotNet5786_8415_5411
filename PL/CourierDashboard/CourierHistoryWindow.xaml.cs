using System.Windows;
using System.Windows.Controls;

namespace PL.CourierDashboard;

public partial class CourierHistoryWindow : Window
{
    private readonly int _courierId;
    private readonly BlApi.IBl _bl = BlApi.Factory.Get  ;

    #region Dependency Properties
    public IEnumerable<BO.ClosedDeliveryInList> HistoryList
    {
        get { return (IEnumerable<BO.ClosedDeliveryInList>)GetValue(HistoryListProperty); }
        set { SetValue(HistoryListProperty, value); }
    }
    public static readonly DependencyProperty HistoryListProperty =
        DependencyProperty.Register("HistoryList", typeof(IEnumerable<BO.ClosedDeliveryInList>), typeof(CourierHistoryWindow));

    public static BO.OrderStatus? SelectedStatusFilterInComboBox
    {
        get { return (BO.OrderStatus?)Application.Current.Properties["SelectedStatusFilterInComboBox"]; }
        set { Application.Current.Properties["SelectedStatusFilterInComboBox"] = value; }
    }

    public Array StatusOptions { get; } = new[] { BO.OrderStatus.Delivered, BO.OrderStatus.Cancelled, BO.OrderStatus.CustomerRefused };
    #endregion

    public CourierHistoryWindow(int courierId)
    {
        InitializeComponent();
        _courierId = courierId;
        RefreshHistory();
    }


    private void RefreshHistory(BO.OrderStatus? filter = null)
    {
        try
        {
            // קריאה למתודה החדשה ב-BL
            HistoryList = _bl.Order.GetClosedDeliveries(_courierId, _courierId, SelectedStatusFilterInComboBox);
        }
        catch (Exception ex)
        {
            // הצגת ה-InnerException תגלה לך בדיוק איזה שדה גרם לקריסה
            string innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            MessageBox.Show($"Error: {innerMessage}", "Debug Info", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SelectedStatusFilterInComboBox is BO.OrderStatus selected)
        {
            RefreshHistory(selected);
        }
    }

    private void ClearFilter_Click(object sender, RoutedEventArgs e)
    {
        SelectedStatusFilterInComboBox = null;
        RefreshHistory();
    }
}