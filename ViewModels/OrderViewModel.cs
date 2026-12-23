using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using FlowerDelivery.Commands;
using FlowerDelivery.Data;
using FlowerDelivery.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowerDelivery.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private AppDbContext _context;
        private ObservableCollection<Order> _orders;
        private Order _selectedOrder;
        private string _newCustomerName;
        private string _newCustomerPhone;
        private string _newCustomerAddress;
        private string _newBouquetName;
        private string _newBouquetPrice;

        public ObservableCollection<Order> Orders
        {
            get { return _orders; }
            set { SetProperty(ref _orders, value, nameof(Orders)); }
        }

        public Order SelectedOrder
        {
            get { return _selectedOrder; }
            set { SetProperty(ref _selectedOrder, value, nameof(SelectedOrder)); }
        }

        public string NewCustomerName
        {
            get { return _newCustomerName; }
            set { SetProperty(ref _newCustomerName, value, nameof(NewCustomerName)); }
        }

        public string NewCustomerPhone
        {
            get { return _newCustomerPhone; }
            set { SetProperty(ref _newCustomerPhone, value, nameof(NewCustomerPhone)); }
        }

        public string NewCustomerAddress
        {
            get { return _newCustomerAddress; }
            set { SetProperty(ref _newCustomerAddress, value, nameof(NewCustomerAddress)); }
        }

        public string NewBouquetName
        {
            get { return _newBouquetName; }
            set { SetProperty(ref _newBouquetName, value, nameof(NewBouquetName)); }
        }

        public string NewBouquetPrice
        {
            get { return _newBouquetPrice; }
            set { SetProperty(ref _newBouquetPrice, value, nameof(NewBouquetPrice)); }
        }

        public ICommand LoadOrdersCommand { get; }
        public ICommand AddOrderCommand { get; }
        public ICommand DeleteOrderCommand { get; }

        public OrderViewModel()
        {
            _context = new AppDbContext();
            _orders = new ObservableCollection<Order>();

            LoadOrdersCommand = new RelayCommand(LoadOrders);
            AddOrderCommand = new RelayCommand(AddOrder);
            DeleteOrderCommand = new RelayCommand(DeleteOrder, CanDeleteOrder);
            LoadOrders(null);
        }

        private bool CanDeleteOrder(object parameter)
        {
            if (SelectedOrder != null)
            {
                return true;
            }
            return false;
        }

        private void LoadOrders(object parameter)
        {
            var ordersFromDb = _context.Orders
                .Include(order => order.Customer)
                .Include(order => order.Bouquet)
                .ToList();

            Orders = new ObservableCollection<Order>(ordersFromDb);
        }

        private void AddOrder(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NewCustomerName) ||
                string.IsNullOrWhiteSpace(NewBouquetName) ||
                string.IsNullOrWhiteSpace(NewBouquetPrice))
            {
                MessageBox.Show("Пожалуйста, заполните ФИО клиента, название букета и его цену.");
                return;
            }

            decimal price;
            if (!decimal.TryParse(NewBouquetPrice, out price))
            {
                MessageBox.Show("Цена должна быть числом.");
                return;
            }

            var customer = new Customer
            {
                FullName = NewCustomerName,
                Phone = NewCustomerPhone,
                Address = NewCustomerAddress
            };

            var bouquet = new Bouquet
            {
                Name = NewBouquetName,
                Price = price
            };

            var newOrder = new Order
            {
                Customer = customer,
                Bouquet = bouquet,
                OrderDate = DateTime.Now,
                DeliveryAddress = NewCustomerAddress
            };

            _context.Orders.Add(newOrder);
            _context.SaveChanges();

            LoadOrders(null);

            NewCustomerName = string.Empty;
            NewCustomerPhone = string.Empty;
            NewCustomerAddress = string.Empty;
            NewBouquetName = string.Empty;
            NewBouquetPrice = string.Empty;
        }

        private void DeleteOrder(object parameter)
        {
            if (SelectedOrder != null)
            {
                _context.Orders.Remove(SelectedOrder);
                _context.SaveChanges();
                LoadOrders(null);
                SelectedOrder = null;
            }
        }
    }
}