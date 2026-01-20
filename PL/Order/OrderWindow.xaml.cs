using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BO;
using System.Threading.Tasks;

namespace PL.Order
{
    public partial class OrderWindow : Window
    {
        private readonly BlApi.IBl _bl = BlApi.Factory.Get;
        private readonly int _managerId;
        private readonly int? _orderId;

        public OrderWindow(int? orderId = null)
        {
            InitializeComponent();
            _managerId = _bl.Admin.GetConfig().BossId;
            _orderId = orderId;

            // אתחול רשימת ה-Enums עבור ה-ComboBox
            BurgerTypes = Enum.GetValues(typeof(BurgerOrderType)).Cast<BurgerOrderType>().ToList();

            if (_orderId.HasValue)
                LoadOrder(_orderId.Value);
            else
                ResetFields();
        }

        #region Dependency Properties
        public int Id { get => (int)GetValue(IdProperty); set => SetValue(IdProperty, value); }
        public static readonly DependencyProperty IdProperty = DependencyProperty.Register("Id", typeof(int), typeof(OrderWindow));

        public string CustomerName { get => (string)GetValue(CustomerNameProperty); set => SetValue(CustomerNameProperty, value); }
        public static readonly DependencyProperty CustomerNameProperty = DependencyProperty.Register("CustomerName", typeof(string), typeof(OrderWindow), new PropertyMetadata(string.Empty));

        public string CustomerPhone { get => (string)GetValue(CustomerPhoneProperty); set => SetValue(CustomerPhoneProperty, value); }
        public static readonly DependencyProperty CustomerPhoneProperty = DependencyProperty.Register("CustomerPhone", typeof(string), typeof(OrderWindow), new PropertyMetadata(string.Empty));

        public BurgerOrderType BurgerOrderType { get => (BurgerOrderType)GetValue(BurgerOrderTypeProperty); set => SetValue(BurgerOrderTypeProperty, value); }
        public static readonly DependencyProperty BurgerOrderTypeProperty = DependencyProperty.Register("BurgerOrderType", typeof(BurgerOrderType), typeof(OrderWindow));

        public List<BurgerOrderType> BurgerTypes { get => (List<BurgerOrderType>)GetValue(BurgerTypesProperty); set => SetValue(BurgerTypesProperty, value); }
        public static readonly DependencyProperty BurgerTypesProperty = DependencyProperty.Register("BurgerTypes", typeof(List<BurgerOrderType>), typeof(OrderWindow));

        public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register("Description", typeof(string), typeof(OrderWindow));

        public string DeliveryAddress { get => (string)GetValue(DeliveryAddressProperty); set => SetValue(DeliveryAddressProperty, value); }
        public static readonly DependencyProperty DeliveryAddressProperty = DependencyProperty.Register("DeliveryAddress", typeof(string), typeof(OrderWindow));

        public OrderStatus CurrentStatus { get => (OrderStatus)GetValue(CurrentStatusProperty); set => SetValue(CurrentStatusProperty, value); }
        public static readonly DependencyProperty CurrentStatusProperty = DependencyProperty.Register("CurrentStatus", typeof(OrderStatus), typeof(OrderWindow));

        public ScheduleStatus ScheduleStatus { get => (ScheduleStatus)GetValue(ScheduleStatusProperty); set => SetValue(ScheduleStatusProperty, value); }
        public static readonly DependencyProperty ScheduleStatusProperty = DependencyProperty.Register("ScheduleStatus", typeof(ScheduleStatus), typeof(OrderWindow));

        // המאפיין עבור רשימת המשלוחים בטבלה
        public IEnumerable<BO.DeliveryPerOrderInList> OrderDeliveries { get => (IEnumerable<BO.DeliveryPerOrderInList>)GetValue(OrderDeliveriesProperty); set => SetValue(OrderDeliveriesProperty, value); }
        public static readonly DependencyProperty OrderDeliveriesProperty = DependencyProperty.Register("OrderDeliveries", typeof(IEnumerable<BO.DeliveryPerOrderInList>), typeof(OrderWindow));
        #endregion

        private void LoadOrder(int id)
        {
            try
            {
                var order = _bl.Order.GetOrder(_managerId, id);
                Id = order.Id;
                CustomerName = order.CustomerName;
                CustomerPhone = order.CustomerPhone;
                BurgerOrderType = order.BurgerOrderType;
                Description = order.Description;
                DeliveryAddress = order.DeliveryAddress;
                CurrentStatus = order.CurrentStatus;
                ScheduleStatus = order.ScheduleStatus;

                // עדכון רשימת המשלוחים מהאובייקט שחזר מה-BL
                OrderDeliveries = order.Deliveries;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת הזמנה: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetFields()
        {
            Id = 0;
            CustomerName = "";
            CustomerPhone = "";
            BurgerOrderType = BurgerOrderType.NotChosen;
            Description = "";
            DeliveryAddress = "";
            CurrentStatus = OrderStatus.Open;
            ScheduleStatus = ScheduleStatus.OnTime;
            OrderDeliveries = new List<BO.DeliveryPerOrderInList>();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // בדיקות קלט בסיסיות (Regex)
                if (string.IsNullOrWhiteSpace(CustomerName) || !System.Text.RegularExpressions.Regex.IsMatch(CustomerName, @"^[a-zA-Zא-ת\s]+$"))
                {
                    MessageBox.Show("שם לא תקין", "קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var coords = await _bl.Order.GetCoordinatesFromAddressAsync(DeliveryAddress);
                if (coords == null)
                {
                    MessageBox.Show("כתובת לא נמצאה", "מפה", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (BurgerOrderType == BurgerOrderType.NotChosen)
                {
                    MessageBox.Show("יש לבחור סוג המבורגר", "קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // בדיקת קלט של טלפון להיות 10 ספרות ולהתחיל ב-05
                if (string.IsNullOrWhiteSpace(CustomerPhone) || !System.Text.RegularExpressions.Regex.IsMatch(CustomerPhone, @"^05\d{8}$"))
                {
                    MessageBox.Show("מספר הטלפון חייב להיות בן 10 ספרות ולהתחיל ב-05.", "שגיאת קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var order = new BO.Order
                {
                    Id = Id,
                    CustomerName = CustomerName,
                    CustomerPhone = CustomerPhone,
                    BurgerOrderType = BurgerOrderType,
                    Description = Description,
                    DeliveryAddress = DeliveryAddress,
                    Latitude = coords.Value.lat,
                    Longitude = coords.Value.lon,
                    OrderCreationTime = _bl.Admin.GetClock(),
                    CurrentStatus = CurrentStatus
                };

                if (Id == 0) await _bl.Order.AddOrder(_managerId, order);
                else await _bl.Order.UpdateOrder(_managerId, order);

                MessageBox.Show("נשמר בהצלחה!");
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e) => LoadOrder(_orderId ?? 0);
        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }


}
