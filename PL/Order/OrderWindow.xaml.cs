using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BO;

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

            BurgerTypes = Enum.GetValues(typeof(BurgerOrderType)).Cast<BurgerOrderType>().ToList();

            if (_orderId.HasValue)
                LoadOrder(_orderId.Value);
            else
                ResetFields();
        }

        // ---------------- Dependency Properties ----------------

        public int Id { get => (int)GetValue(IdProperty); set => SetValue(IdProperty, value); }
        public static readonly DependencyProperty IdProperty =
            DependencyProperty.Register("Id", typeof(int), typeof(OrderWindow));

        public string CustomerName { get => (string)GetValue(CustomerNameProperty); set => SetValue(CustomerNameProperty, value); }
        public static readonly DependencyProperty CustomerNameProperty =
            DependencyProperty.Register("CustomerName", typeof(string), typeof(OrderWindow), new PropertyMetadata(string.Empty));

        public string CustomerPhone { get => (string)GetValue(CustomerPhoneProperty); set => SetValue(CustomerPhoneProperty, value); }
        public static readonly DependencyProperty CustomerPhoneProperty =
            DependencyProperty.Register("CustomerPhone", typeof(string), typeof(OrderWindow), new PropertyMetadata(string.Empty));

        public BurgerOrderType BurgerOrderType { get => (BurgerOrderType)GetValue(BurgerOrderTypeProperty); set => SetValue(BurgerOrderTypeProperty, value); }
        public static readonly DependencyProperty BurgerOrderTypeProperty =
            DependencyProperty.Register("BurgerOrderType", typeof(BurgerOrderType), typeof(OrderWindow));

        public List<BurgerOrderType> BurgerTypes
        {
            get => (List<BurgerOrderType>)GetValue(BurgerTypesProperty);
            set => SetValue(BurgerTypesProperty, value);
        }
        public static readonly DependencyProperty BurgerTypesProperty =
            DependencyProperty.Register("BurgerTypes", typeof(List<BurgerOrderType>), typeof(OrderWindow));

        public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.Register("Description", typeof(string), typeof(OrderWindow), new PropertyMetadata(string.Empty));

        public string DeliveryAddress { get => (string)GetValue(DeliveryAddressProperty); set => SetValue(DeliveryAddressProperty, value); }
        public static readonly DependencyProperty DeliveryAddressProperty =
            DependencyProperty.Register("DeliveryAddress", typeof(string), typeof(OrderWindow), new PropertyMetadata(string.Empty));

        public double Latitude { get => (double)GetValue(LatitudeProperty); set => SetValue(LatitudeProperty, value); }
        public static readonly DependencyProperty LatitudeProperty =
            DependencyProperty.Register("Latitude", typeof(double), typeof(OrderWindow));

        public double Longitude { get => (double)GetValue(LongitudeProperty); set => SetValue(LongitudeProperty, value); }
        public static readonly DependencyProperty LongitudeProperty =
            DependencyProperty.Register("Longitude", typeof(double), typeof(OrderWindow));

        public double WeightOfDelivery { get => (double)GetValue(WeightOfDeliveryProperty); set => SetValue(WeightOfDeliveryProperty, value); }
        public static readonly DependencyProperty WeightOfDeliveryProperty =
            DependencyProperty.Register("WeightOfDelivery", typeof(double), typeof(OrderWindow));

        public OrderStatus CurrentStatus { get => (OrderStatus)GetValue(CurrentStatusProperty); set => SetValue(CurrentStatusProperty, value); }
        public static readonly DependencyProperty CurrentStatusProperty =
            DependencyProperty.Register("CurrentStatus", typeof(OrderStatus), typeof(OrderWindow));

        public ScheduleStatus ScheduleStatus { get => (ScheduleStatus)GetValue(ScheduleStatusProperty); set => SetValue(ScheduleStatusProperty, value); }
        public static readonly DependencyProperty ScheduleStatusProperty =
            DependencyProperty.Register("ScheduleStatus", typeof(ScheduleStatus), typeof(OrderWindow));

        // ---------------- Methods ----------------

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
                Latitude = order.Latitude;
                Longitude = order.Longitude;
                WeightOfDelivery = order.WeightOfDelivery;
                CurrentStatus = order.CurrentStatus;
                ScheduleStatus = order.ScheduleStatus;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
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
            Latitude = 0;
            Longitude = 0;
            WeightOfDelivery = 0.5;
            CurrentStatus = OrderStatus.Open;
            ScheduleStatus = ScheduleStatus.OnTime;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var order = new BO.Order
                {
                    Id = Id,
                    CustomerName = CustomerName,
                    CustomerPhone = CustomerPhone,
                    BurgerOrderType = BurgerOrderType,
                    Description = Description,
                    DeliveryAddress = DeliveryAddress,
                    Latitude = Latitude,
                    Longitude = Longitude,
                    WeightOfDelivery = WeightOfDelivery,
                    OrderCreationTime = DateTime.Now,
                    CurrentStatus = CurrentStatus,
                    ScheduleStatus = ScheduleStatus
                };

                if (Id == 0)
                {
                    _bl.Order.AddOrder(_managerId, order);
                    MessageBox.Show("Order added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _bl.Order.UpdateOrder(_managerId, order);
                    MessageBox.Show("Order updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving order:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            if (_orderId.HasValue)
                LoadOrder(_orderId.Value);
            else
                ResetFields();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
