using kurs55.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace kurs55
{
    public partial class OrderDetailsWindow : Window
    {
        private stroikaEntities1 context => Modeldb.GetContext();
        private Zakazi currentOrder;
        private UserWindow parentWindow;

        public class OrderItem
        {
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal Total { get; set; }
        }

        public OrderDetailsWindow(Zakazi order, UserWindow parent)
        {
            InitializeComponent();
            currentOrder = order;
            parentWindow = parent;
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            TitleText.Text = $"Заказ №{currentOrder.id}";
            ClientText.Text = $"{currentOrder.Client?.surname} {currentOrder.Client?.name} {currentOrder.Client?.otchestvo}";
            DateText.Text = currentOrder.date_zakaz?.ToString("dd.MM.yyyy HH:mm") ?? "Не указана";
            StatusText.Text = currentOrder.OrderStatus?.status_name ?? "Неизвестно";
            EmployeeText.Text = currentOrder.employee?.login ?? "Не указан";
            var items = context.Zakaz_items
                .Where(zi => zi.id_zakaz == currentOrder.id)
                .Include(zi => zi.Tovari)
                .ToList();

            var orderItems = new List<OrderItem>();
            decimal total = 0;

            foreach (var item in items)
            {
                decimal price = item.Tovari?.price ?? 0;
                int quantity = item.count_tovar ?? 0;
                decimal sum = price * quantity;
                total += sum;

                orderItems.Add(new OrderItem
                {
                    ProductName = item.Tovari?.name_tovar ?? "Неизвестно",
                    Quantity = quantity,
                    Price = price,
                    Total = sum
                });
            }

            ItemsGrid.ItemsSource = orderItems;
            TotalText.Text = $"{total:N2} руб";
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                $"Изменить статус заказа №{currentOrder.id} с '{currentOrder.OrderStatus?.status_name}' на '{(currentOrder.status_id == 1 ? "Оплачен" : "Не оплачен")}'?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                int newStatusId = currentOrder.status_id == 1 ? 2 : 1;
                currentOrder.status_id = newStatusId;
                context.SaveChanges();
                StatusText.Text = currentOrder.OrderStatus?.status_name;
                parentWindow.LoadOrders();
                var newrep = new EdDelRep
                {
                    user_id = parentWindow.current_emp.id,
                    deistv_name = "изменил",
                    table_name = "статус заказа",
                    date_update = DateTime.Now
                };
                context.EdDelRep.Add(newrep);
                context.SaveChanges();

                MessageBox.Show("Статус заказа изменен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}