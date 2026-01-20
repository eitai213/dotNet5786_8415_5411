using System.Windows;
using System.Windows.Controls;
using PL.Helpers;

namespace PL.CourierDashboard;

public partial class CourierHistoryWindow : Window
{
    private readonly int _courierId;
    private readonly BlApi.IBl _bl = BlApi.Factory.Get;
    private readonly ObserverMutex _historyMutex = new();
    private readonly Action _historyObserver;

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

    public Array StatusOptions { get; } = new[] { BO.OrderStatus.Delivered, BO.OrderStatus.CustomerRefused };
    #endregion

    public CourierHistoryWindow(int courierId)
    {
        InitializeComponent();
        _courierId = courierId;

        // create a stable observer delegate so we can add/remove the same instance
        _historyObserver = () => RefreshHistory(SelectedStatusFilterInComboBox);

        // wire Loaded/Closed to register/unregister the observer
        Loaded += Window_Loaded;
        Closed += Window_Closed;

        RefreshHistory();
    }


    private async void RefreshHistory(BO.OrderStatus? filter = null)
    {
        // stage 6a: throttle/serialize requests from background threads
        if (_historyMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

        await Dispatcher.BeginInvoke(new Func<System.Threading.Tasks.Task>(async () =>
        {
            try
            {
                try
                {
                    // call BL to get closed deliveries for this courier
                    HistoryList = await _bl.Order.GetClosedDeliveries(_courierId, _courierId, SelectedStatusFilterInComboBox);
                }
                catch (Exception ex)
                {
                    // show inner exception for debugging
                    string innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show($"Error: {innerMessage}", "Debug Info", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            finally
            {
                if (await _historyMutex.UnsetLoadInProgressAndCheckRestartRequested())
                {
                    // restart with the latest requested filter
                    RefreshHistory(SelectedStatusFilterInComboBox);
                }
            }
        })).Task;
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

    // Observer registration/unregistration
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            _bl.Order.AddObserver(_historyObserver);
        }
        catch (Exception)
        {
            // swallow or log — registration failure shouldn't crash the UI
        }
    }

    private void Window_Closed(object sender, EventArgs e)
    {
        try
        {
            _bl.Order.RemoveObserver(_historyObserver);
        }
        catch (Exception)
        {
            // swallow or log
        }
    }
}