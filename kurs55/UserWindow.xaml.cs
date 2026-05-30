using kurs55.Model;
using Microsoft.Win32;
using OfficeOpenXml;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace kurs55
{
    /// <summary>
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        private stroikaEntities1 context => Modeldb.GetContext();
        internal employee current_emp;
        private List<Tovari> tovaris;
        private List<Postavschiki> postavschikis;
        private List<category> categories;
        private List<Client> clientss;
        private int? selectedCategoryId = null;
        private int? selectedPostavId = null;
        private List<dynamic> currentOrderItems = new List<dynamic>();
        public UserWindow(employee emp)
        {
            InitializeComponent();
            current_emp = emp;
            title_user.Text += " " + current_emp.emp_name + " " + current_emp.emp_surname;
            var clients = context.Client.ToList();
            orderClient.ItemsSource = clients.Select(c => new {
                id = c.id,
                FullName = $"{c.surname} {c.name}"
            }).ToList();
            name_tovar.ItemsSource = context.Tovari.Where(t => t.count > 0).ToList();
            //поставщики
            postavschikis = context.Postavschiki.ToList();
            PostavData.ItemsSource = postavschikis;
            // категории
            categories = context.category.ToList();
            CategoriesData.ItemsSource = categories;
            // товары
            tovaris = context.Tovari.Include(t => t.category).Include(t => t.Postavschiki).ToList();
            TovarsData.ItemsSource = tovaris;
            // фильтры
            filterCategory.ItemsSource = context.category.ToList();
            filterPostav.ItemsSource = context.Postavschiki.ToList();
            //клиенты
            clientss = context.Client.ToList();
            clientsData.ItemsSource = clientss;
            //заказы
            LoadOrders();
        }
        public void buttonExitClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите выйти из аккаунта?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );
            if (result == MessageBoxResult.Yes)
            {
                MainWindow mv = new MainWindow() { WindowStartupLocation = WindowStartupLocation, Left = Left, Top = Top };
                mv.Show();
                this.Close();
            }
        }
        public void RefreshData()
        {
            postavschikis = context.Postavschiki.ToList();
            PostavData.ItemsSource = postavschikis;
            clientss = context.Client.ToList();
            clientsData.ItemsSource = clientss;
            tovaris = context.Tovari.Include(t => t.category).Include(t => t.Postavschiki).ToList();
            TovarsData.ItemsSource = tovaris;
            categories = context.category.ToList();
            CategoriesData.ItemsSource = categories;
            var clients = context.Client.ToList();
            orderClient.ItemsSource = clients.Select(c => new {
                id = c.id,
                FullName = $"{c.surname} {c.name}"
            }).ToList();
            name_tovar.ItemsSource = context.Tovari.Where(t => t.count > 0).ToList();
            filterCategory.ItemsSource = context.category.ToList();
            filterPostav.ItemsSource = context.Postavschiki.ToList();
            LoadOrders();
        }
        //поставщики
        private void buttonAddPostavschikClick(object sender, RoutedEventArgs e)
        {
            CreatePostavWindow cpw = new CreatePostavWindow(this);
            cpw.ShowDialog();
        }
        private void buttonEditPostavschikClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = PostavData.SelectedItem as Postavschiki;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите поставщика для редактирования");
                return;
            }
            CreatePostavWindow cpw = new CreatePostavWindow(selectedItem, this);
            cpw.ShowDialog();
        }
        private void buttonDeletePostavschikClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = PostavData.SelectedItem as Postavschiki;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите поставщика для удаления");
                return;
            }
            var usedInProducts = context.Tovari.Any(t => t.id_postavschika == selectedItem.id);
            if (usedInProducts)
            {
                MessageBox.Show("Нельзя удалить поставщика, так как есть товары от этого поставщика.");
                return;
            }
            MessageBoxResult result = MessageBox.Show(
                $"Удалить поставщика '{selectedItem.name_company}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                context.Postavschiki.Remove(selectedItem);
                context.SaveChanges();
                MessageBox.Show("Поставщик удален");
                EdDelRep newrep = new EdDelRep();
                newrep.user_id = current_emp.id;
                newrep.deistv_name = "удалил";
                newrep.table_name = "поставщика";
                newrep.date_update = DateTime.Now;
                context.EdDelRep.Add(newrep);
                context.SaveChanges();
                RefreshData();
            }
        }
        private void searchPostavtextChanged(object sender, TextChangedEventArgs e)
        {
            List<Postavschiki> searchPost = context.Postavschiki.Where(p => p.name_company.Contains(searchPostav.Text)).ToList();
            PostavData.ItemsSource = searchPost;
        }
        //категории товаров
        private void buttonAddCategoryClick(object sender, RoutedEventArgs e)
        {
            CreateCategoryWindow ccw = new CreateCategoryWindow(this);
            ccw.ShowDialog();
        }
        private void buttonEditCategoryClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = CategoriesData.SelectedItem as category;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите категорию для редактирования");
                return;
            }
            CreateCategoryWindow ccw = new CreateCategoryWindow(selectedItem, this);
            ccw.ShowDialog();
        }
        private void buttonDeleteCategoryClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = CategoriesData.SelectedItem as category;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите категорию для удаления");
                return;
            }
            var usedInProducts = context.Tovari.Any(t => t.id_category == selectedItem.id);
            if (usedInProducts)
            {
                MessageBox.Show("Нельзя удалить категорию, так как есть товары в этой категории.");
                return;
            }
            MessageBoxResult result = MessageBox.Show(
                $"Удалить категорию '{selectedItem.name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                context.category.Remove(selectedItem);
                context.SaveChanges();
                MessageBox.Show("Категория удалена");
                EdDelRep newrep = new EdDelRep();
                newrep.user_id = current_emp.id;
                newrep.deistv_name = "удалил";
                newrep.table_name = "категорию товара";
                newrep.date_update = DateTime.Now;
                context.EdDelRep.Add(newrep);
                context.SaveChanges();
                RefreshData();
            }
        }
        private void searchCategory_TextChanged(object sender, TextChangedEventArgs e)
        {
            List<category> searchCat = context.category
                .Where(c => c.name.Contains(searchCategory.Text))
                .ToList();
            CategoriesData.ItemsSource = searchCat;
        }
        //товары
        private void buttonAddTovarClick(object sender, RoutedEventArgs e)
        {
            CreateTovarWindow ctw = new CreateTovarWindow(this);
            ctw.ShowDialog();
        }
        private void buttonEditTovarClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = TovarsData.SelectedItem as Tovari;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите товар для редактирования");
                return;
            }
            CreateTovarWindow ctw = new CreateTovarWindow(selectedItem, this);
            ctw.ShowDialog();
        }
        private void buttonDeleteTovarClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = TovarsData.SelectedItem as Tovari;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления");
                return;
            }
            var usedInOrders = context.Zakaz_items.Any(z => z.id_tovar == selectedItem.id);
            if (usedInOrders)
            {
                MessageBox.Show("Нельзя удалить товар, так как он есть в заказах.");
                return;
            }
            MessageBoxResult result = MessageBox.Show(
                $"Удалить товар '{selectedItem.name_tovar}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                context.Tovari.Remove(selectedItem);
                context.SaveChanges();
                MessageBox.Show("Товар удален");
                EdDelRep newrep = new EdDelRep();
                newrep.user_id = current_emp.id;
                newrep.deistv_name = "удалил";
                newrep.table_name = "товар";
                newrep.date_update = DateTime.Now;
                context.EdDelRep.Add(newrep);
                context.SaveChanges();
                RefreshData();
            }
        }
        private void searchTovar_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyTovarFilters();
        }
        private void filterCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedCategoryId = filterCategory.SelectedValue as int?;
            ApplyTovarFilters();
        }
        private void filterPostav_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedPostavId = filterPostav.SelectedValue as int?;
            ApplyTovarFilters();
        }
        private void resetFilters_Click(object sender, RoutedEventArgs e)
        {
            searchTovar.Text = "";
            filterCategory.SelectedIndex = -1; // сброс выбора
            filterCategory.Text = "Категория"; // текст по умолчанию
            filterPostav.SelectedIndex = -1;   // сброс выбора
            filterPostav.Text = "Поставщик";   // текст по умолчанию
            selectedCategoryId = null;
            selectedPostavId = null;
            ApplyTovarFilters();
        }
        private void ApplyTovarFilters()
        {
            var filtered = context.Tovari.Include(t => t.category).Include(t => t.Postavschiki).AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTovar.Text))
                filtered = filtered.Where(t => t.name_tovar.Contains(searchTovar.Text));
            if (selectedCategoryId.HasValue)
                filtered = filtered.Where(t => t.id_category == selectedCategoryId.Value);
            if (selectedPostavId.HasValue)
                filtered = filtered.Where(t => t.id_postavschika == selectedPostavId.Value);
            TovarsData.ItemsSource = filtered.ToList();
        }
        //клиенты
        private void buttonAddClientClick(object sender, RoutedEventArgs e)
        {
            CreateClientWindow ccw = new CreateClientWindow(this);
            ccw.ShowDialog();
        }
        private void buttonEditClientClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = clientsData.SelectedItem as Client;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите клиента для редактирования");
                return;
            }
            CreateClientWindow ccw = new CreateClientWindow(selectedItem, this);
            ccw.ShowDialog();
        }
        private void buttonDeleteClientClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = clientsData.SelectedItem as Client;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите клиента для удаления");
                return;
            }
            var usedInOrders = context.Zakazi.Any(z => z.id_client == selectedItem.id);
            if (usedInOrders)
            {
                MessageBox.Show("Нельзя удалить клиента, так как у него есть заказы.");
                return;
            }
            MessageBoxResult result = MessageBox.Show(
                $"Удалить клиента '{selectedItem.surname} {selectedItem.name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                context.Client.Remove(selectedItem);
                context.SaveChanges();
                MessageBox.Show("Клиент удален");
                EdDelRep newrep = new EdDelRep();
                newrep.user_id = current_emp.id;
                newrep.deistv_name = "удалил";
                newrep.table_name = "клиента";
                newrep.date_update = DateTime.Now;
                context.EdDelRep.Add(newrep);
                context.SaveChanges();
                RefreshData();
            }
        }
        private void searchClientTextChanged(object sender, TextChangedEventArgs e)
        {
            List<Client> searchCl = context.Client
                .Where(cl => cl.phone.Contains(searchClient.Text) ||
                            cl.inn.Contains(searchClient.Text) ||
                            cl.surname.Contains(searchClient.Text))
                .ToList();
            clientsData.ItemsSource = searchCl;
        }
        //заказ и все заказы
        private void AddProductToOrder_Click(object sender, RoutedEventArgs e)
        {
            if (orderClient.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите клиента!");
                return;
            }

            if (name_tovar.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            if (!int.TryParse(orderQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите правильное количество!");
                return;
            }

            var product = name_tovar.SelectedItem as Tovari;

            if (product.count < quantity)
            {
                MessageBox.Show($"Не хватает товара! На складе: {product.count}");
                return;
            }
            currentOrderItems.Add(new
            {
                ProductId = product.id, 
                ProductName = product.name_tovar,
                Price = product.price ?? 0,
                Quantity = quantity,
                Total = (product.price ?? 0) * quantity
            });

            orderItemsGrid.ItemsSource = null;
            orderItemsGrid.ItemsSource = currentOrderItems;
            UpdateOrderTotal();
        }
        private void RemoveProductFromOrder_Click(object sender, RoutedEventArgs e)
        {
            if (orderItemsGrid.SelectedItem != null)
            {
                currentOrderItems.Remove(orderItemsGrid.SelectedItem);
                orderItemsGrid.ItemsSource = null;
                orderItemsGrid.ItemsSource = currentOrderItems;
                UpdateOrderTotal();
            }
        }
        private void UpdateOrderTotal()
        {
            decimal total = 0;
            foreach (var item in currentOrderItems)
            {
                total += item.Total;
            }
            orderTotalText.Text = $"Итого: {total} руб";
        }

        private void CreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (orderClient.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

            if (currentOrderItems.Count == 0)
            {
                MessageBox.Show("Добавьте товары в заказ!");
                return;
            }
            try
            {
                var newOrder = new Zakazi
                {
                    id_client = (int)orderClient.SelectedValue,
                    id_employee = current_emp.id,
                    full_price = currentOrderItems.Sum(item => (decimal)item.Total),
                    date_zakaz = DateTime.Now,
                    status_id = 1 
                };
                context.Zakazi.Add(newOrder);
                context.SaveChanges();
                foreach (var item in currentOrderItems)
                {
                    var orderItem = new Zakaz_items
                    {
                        id_zakaz = newOrder.id,
                        id_tovar = item.ProductId,//(name_tovar.SelectedItem as Tovari).id,
                        count_tovar = item.Quantity
                    };
                    context.Zakaz_items.Add(orderItem);
                    var product = context.Tovari.Find(item.ProductId);//context.Tovari.Find((name_tovar.SelectedItem as Tovari).id);
                    product.count -= item.Quantity;
                }
                context.SaveChanges();
                MessageBox.Show("Заказ успешно создан!");
                currentOrderItems.Clear();
                orderItemsGrid.ItemsSource = null;
                orderQuantity.Text = "1";
                UpdateOrderTotal();
                name_tovar.ItemsSource = context.Tovari.Where(t => t.count > 0).ToList();
                LoadOrders();
                All.IsSelected = true;
                EdDelRep newrep = new EdDelRep();
                newrep.user_id = current_emp.id;
                newrep.deistv_name = "создал";
                newrep.table_name = "заказ";
                newrep.date_update = DateTime.Now;
                context.EdDelRep.Add(newrep);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        public void LoadOrders()
        {
            var orders = context.Zakazi
                .Include(z => z.Client)
                .Include(z => z.employee)
                .Include(z => z.OrderStatus)
                .ToList();

            ordersGrid.ItemsSource = orders;
        }

        private void searchOrder_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = searchOrder.Text;
            var filteredOrders = context.Zakazi
                .Include(z => z.Client)
                .Include(z => z.employee)
                .Include(z => z.OrderStatus)
                .Where(z => z.Client.surname.Contains(searchText) ||
                           z.Client.name.Contains(searchText))
                .ToList();
            ordersGrid.ItemsSource = filteredOrders;
        }

        private void filterOrderStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (filterOrderStatus.SelectedItem is ComboBoxItem item)
            {
                string status = item.Content.ToString();
                if (status == "Все")
                {
                    LoadOrders();
                }
                else
                {
                    var filteredOrders = context.Zakazi
                        .Include(z => z.Client)
                        .Include(z => z.employee)
                        .Include(z => z.OrderStatus)
                        .Where(z => z.OrderStatus.status_name == status)
                        .ToList();

                    ordersGrid.ItemsSource = filteredOrders;
                }
            }
        }
        private void resetOrderFilters_Click(object sender, RoutedEventArgs e)
        {
            searchOrder.Text = "";
            filterOrderStatus.SelectedIndex = -1;
            filterOrderStatus.Text = "Статус";
            ordersGrid.SelectedIndex = -1;
            ordersGrid.SelectedItem = null;
            LoadOrders();
        }
        private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            if (ordersGrid.SelectedItem is Zakazi order)
            {
                var detailsWindow = new OrderDetailsWindow(order, this);
                detailsWindow.Owner = this;
                detailsWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заказ для просмотра деталей!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void ChangeOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            if (ordersGrid.SelectedItem is Zakazi order)
            {
                int newStatusId = order.status_id == 1 ? 2 : 1;
                order.status_id = newStatusId;
                context.SaveChanges();
                LoadOrders();
                MessageBox.Show("Статус заказа изменен!");
                EdDelRep newrep = new EdDelRep();
                newrep.user_id = current_emp.id;
                newrep.deistv_name = "изменил";
                newrep.table_name = "статус заказа";
                newrep.date_update = DateTime.Now;
                context.EdDelRep.Add(newrep);
                context.SaveChanges();
            }
        }
        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (ordersGrid.SelectedItem is Zakazi order)
            {
                var result = MessageBox.Show("Удалить этот заказ?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    context.Zakazi.Remove(order);
                    context.SaveChanges();
                    LoadOrders();
                    MessageBox.Show("Заказ удален!");
                    EdDelRep newrep = new EdDelRep();
                    newrep.user_id = current_emp.id;
                    newrep.deistv_name = "удалил";
                    newrep.table_name = "заказ";
                    newrep.date_update = DateTime.Now;
                    context.EdDelRep.Add(newrep);
                    context.SaveChanges();
                }
            }
        }
        // Отчет по заказам
        private void GenerateOrdersReport_Click(object sender, RoutedEventArgs e)
        {
            if (!startDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите начальную дату!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!endDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите конечную дату!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DateTime startDate = startDatePicker.SelectedDate.Value;
            DateTime endDate = endDatePicker.SelectedDate.Value;
            endDate = endDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            startDate = startDate.Date;
            var orders = context.Zakazi
                .Include(z => z.Client)
                .Include(z => z.employee)
                .Include(z => z.OrderStatus)
                .Where(z => z.date_zakaz >= startDate && z.date_zakaz <= endDate)
                .ToList();
            if (orders.Count == 0)
            {
                MessageBox.Show($"Нет заказов за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}",
                              "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel файлы|*.xlsx";
            saveDialog.DefaultExt = "xlsx";
            saveDialog.FileName = $"Отчет_по_заказам_{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.xlsx";

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    ExcelPackage.License.SetNonCommercialPersonal("Пользователь");
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Заказы");
                        worksheet.Cells[1, 1].Value = "ОТЧЕТ ПО ЗАКАЗАМ";
                        worksheet.Cells[1, 1, 1, 6].Merge = true;
                        worksheet.Cells[1, 1].Style.Font.Size = 16;
                        worksheet.Cells[1, 1].Style.Font.Bold = true;
                        worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[2, 1].Value = $"Период: с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                        worksheet.Cells[2, 1, 2, 6].Merge = true;
                        worksheet.Cells[2, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[4, 1].Value = "№ заказа";
                        worksheet.Cells[4, 2].Value = "Клиент";
                        worksheet.Cells[4, 3].Value = "Дата";
                        worksheet.Cells[4, 4].Value = "Сумма, руб";
                        worksheet.Cells[4, 5].Value = "Статус";
                        worksheet.Cells[4, 6].Value = "Сотрудник";
                        for (int i = 1; i <= 6; i++)
                        {
                            worksheet.Cells[4, i].Style.Font.Bold = true;
                            worksheet.Cells[4, i].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }
                        int row = 5;
                        decimal totalSum = 0;
                        foreach (var order in orders)
                        {
                            worksheet.Cells[row, 1].Value = order.id;
                            worksheet.Cells[row, 2].Value = $"{order.Client?.surname} {order.Client?.name}";
                            worksheet.Cells[row, 3].Value = order.date_zakaz?.ToString("dd.MM.yyyy");
                            worksheet.Cells[row, 4].Value = order.full_price;
                            worksheet.Cells[row, 5].Value = order.OrderStatus?.status_name;
                            worksheet.Cells[row, 6].Value = order.employee?.login;
                            worksheet.Cells[row, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                            totalSum += order.full_price ?? 0;
                            row++;
                        }
                        worksheet.Cells[row + 1, 3].Value = "ИТОГО:";
                        worksheet.Cells[row + 1, 3].Style.Font.Bold = true;
                        worksheet.Cells[row + 1, 4].Value = totalSum;
                        worksheet.Cells[row + 1, 4].Style.Font.Bold = true;
                        worksheet.Cells[row + 1, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveDialog.FileName));
                    }
                    MessageBox.Show($"Отчет успешно сохранен!\n{saveDialog.FileName}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании отчета: {ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Отчет по товарам
        private void GenerateProductsReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var products = context.Tovari
                    .Include(t => t.category)
                    .Include(t => t.Postavschiki)
                    .ToList();

                if (products.Count == 0)
                {
                    MessageBox.Show("Нет товаров в базе!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel файлы|*.xlsx";
                saveDialog.DefaultExt = "xlsx";
                saveDialog.FileName = $"Отчет_по_товарам_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (saveDialog.ShowDialog() == true)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("Пользователь");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Товары");
                        worksheet.Cells[1, 1].Value = "ОТЧЕТ ПО ТОВАРАМ";
                        worksheet.Cells[1, 1, 1, 6].Merge = true;
                        worksheet.Cells[1, 1].Style.Font.Size = 16;
                        worksheet.Cells[1, 1].Style.Font.Bold = true;
                        worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[2, 1].Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";
                        worksheet.Cells[2, 1, 2, 6].Merge = true;
                        worksheet.Cells[2, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[4, 1].Value = "№";
                        worksheet.Cells[4, 2].Value = "Товар";
                        worksheet.Cells[4, 3].Value = "Категория";
                        worksheet.Cells[4, 4].Value = "Поставщик";
                        worksheet.Cells[4, 5].Value = "Цена, руб";
                        worksheet.Cells[4, 6].Value = "Остаток, шт";
                        for (int i = 1; i <= 6; i++)
                        {
                            worksheet.Cells[4, i].Style.Font.Bold = true;
                            worksheet.Cells[4, i].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }
                        int row = 5;
                        int counter = 1;
                        foreach (var product in products)
                        {
                            worksheet.Cells[row, 1].Value = counter++;
                            worksheet.Cells[row, 2].Value = product.name_tovar;
                            worksheet.Cells[row, 3].Value = product.category?.name;
                            worksheet.Cells[row, 4].Value = product.Postavschiki?.name_company;
                            worksheet.Cells[row, 5].Value = product.price;
                            worksheet.Cells[row, 6].Value = product.count;

                            worksheet.Cells[row, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                            worksheet.Cells[row, 6].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;

                            row++;
                        }
                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(saveDialog.FileName));
                    }

                    MessageBox.Show($"Отчет по товарам успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        //графики
        private PlotModel currentPlotModel;
        private void MonthlySalesChart_Click(object sender, RoutedEventArgs e)
        {
            CreateMonthlySalesChart();
            infoText.Text = "Динамика продаж по месяцам (последние 12 месяцев) - отображается выручка в рублях";
        }
        private void TopProductsChart_Click(object sender, RoutedEventArgs e)
        {
            CreateTopProductsChart();
            infoText.Text = "Топ-10 самых продаваемых товаров - отображается количество проданных единиц";
        }
        private void TopClientsChart_Click(object sender, RoutedEventArgs e)
        {
            CreateTopClientsChart();
            infoText.Text = "Топ-10 клиентов по сумме заказов - отображается общая сумма покупок в рублях";
        }
        private void ChartsTab_Loaded(object sender, RoutedEventArgs e)
        {
            CreateMonthlySalesChart();
            infoText.Text = "Динамика продаж по месяцам (последние 12 месяцев)";
        }
        private void CreateMonthlySalesChart()
        {
            try
            {
                currentPlotModel = new PlotModel
                {
                    Title = "Продажи по месяцам",
                    Background = OxyColors.White,
                    PlotAreaBackground = OxyColors.WhiteSmoke,
                    TextColor = OxyColor.Parse("#1F2937"),
                    TitleColor = OxyColor.Parse("#2563EB"),     
                    TitleFontSize = 14,
                    TitleFontWeight = OxyPlot.FontWeights.Bold
                };
                var startDate = DateTime.Now.AddMonths(-11);
                var rawData = context.Zakazi
                    .Where(z => z.date_zakaz >= startDate)
                    .Select(z => new { z.date_zakaz, z.full_price })
                    .ToList();
                var monthlySales = rawData
                    .Where(z => z.date_zakaz.HasValue)
                    .GroupBy(z => new { z.date_zakaz.Value.Year, z.date_zakaz.Value.Month })
                    .Select(g => new
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        Total = g.Sum(z => z.full_price) ?? 0
                    })
                    .OrderBy(g => g.Year)
                    .ThenBy(g => g.Month)
                    .ToList();

                if (monthlySales.Count == 0)
                {
                    currentPlotModel.Title = "Нет данных для отображения";
                    plotView.Model = currentPlotModel;
                    return;
                }
                var lineSeries = new LineSeries
                {
                    Title = "Выручка",
                    MarkerType = MarkerType.Circle,
                    MarkerSize = 4,
                    MarkerStroke = OxyColor.Parse("#2563EB"),    
                    MarkerFill = OxyColor.Parse("#2563EB"),       
                    Color = OxyColor.Parse("#2563EB"),            
                    StrokeThickness = 2
                };
                for (int i = 0; i < monthlySales.Count; i++)
                {
                    lineSeries.Points.Add(new DataPoint(i, (double)monthlySales[i].Total));
                }
                currentPlotModel.Series.Add(lineSeries);
                var axisX = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Месяц",

                    TicklineColor = OxyColor.Parse("#FBCFE8"),
                    TextColor = OxyColor.Parse("#1F2937"),
                    TitleColor = OxyColor.Parse("#2563EB"),
                };
                foreach (var item in monthlySales)
                {
                    string monthName = new DateTime(item.Year, item.Month, 1).ToString("MMM yyyy");
                    axisX.Labels.Add(monthName);
                }
                currentPlotModel.Axes.Add(axisX);

                currentPlotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Сумма продаж (руб)",
                    TicklineColor = OxyColor.Parse("#FBCFE8"),
                    TextColor = OxyColor.Parse("#1F2937"),
                    TitleColor = OxyColor.Parse("#2563EB"),
                    StringFormat = "N0"
                });
                plotView.Model = currentPlotModel;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании графика: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void CreateTopProductsChart()
        {
            try
            {
                currentPlotModel = new PlotModel
                {
                    Title = "Топ-10 самых продаваемых товаров",
                    Background = OxyColors.White,
                    PlotAreaBackground = OxyColors.WhiteSmoke,
                    TextColor = OxyColor.Parse("#1F2937"),
                    TitleColor = OxyColor.Parse("#2563EB"),
                    TitleFontSize = 14,
                    TitleFontWeight = OxyPlot.FontWeights.Bold
                };

                var rawData = context.Zakaz_items
                    .Select(zi => new { zi.count_tovar, zi.Tovari.name_tovar })
                    .ToList();

                var topProducts = rawData
                    .Where(zi => zi.name_tovar != null)
                    .GroupBy(zi => zi.name_tovar)
                    .Select(g => new
                    {
                        ProductName = g.Key,
                        TotalCount = g.Sum(zi => zi.count_tovar) ?? 0
                    })
                    .OrderByDescending(g => g.TotalCount)
                    .Take(10)
                    .ToList();

                if (topProducts.Count == 0)
                {
                    currentPlotModel.Title = "Нет данных для отображения";
                    plotView.Model = currentPlotModel;
                    return;
                }
                var barSeries = new BarSeries
                {
                    Title = "Количество продаж",
                    FillColor = OxyColor.Parse("#2563EB"),        
                    StrokeColor = OxyColor.Parse("#1E40AF"),
                    StrokeThickness = 1
                };
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Товары",
                    TicklineColor = OxyColor.Parse("#FBCFE8"),
                    TextColor = OxyColor.Parse("#1F2937"),
                    TitleColor = OxyColor.Parse("#2563EB"),
                    FontSize = 10
                };
                foreach (var item in topProducts)
                {
                    string shortName = item.ProductName.Length > 20 ? item.ProductName.Substring(0, 20) + "..." : item.ProductName;
                    categoryAxis.Labels.Add(shortName);
                    barSeries.Items.Add(new BarItem { Value = item.TotalCount });
                }

                currentPlotModel.Series.Add(barSeries);
                currentPlotModel.Axes.Add(categoryAxis);
                currentPlotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Количество (шт)",
                    TicklineColor = OxyColor.Parse("#FBCFE8"),
                    TextColor = OxyColor.Parse("#1F2937"),
                    TitleColor = OxyColor.Parse("#2563EB"),
                });

                plotView.Model = currentPlotModel;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании графика: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void CreateTopClientsChart()
        {
            try
            {
                currentPlotModel = new PlotModel
                {
                    Title = "Топ-10 клиентов по сумме заказов",
                    Background = OxyColors.White,
                    PlotAreaBackground = OxyColors.WhiteSmoke,
                    TextColor = OxyColor.Parse("#1F2937"),
                    TitleColor = OxyColor.Parse("#2563EB"),
                    TitleFontSize = 14,
                    TitleFontWeight = OxyPlot.FontWeights.Bold
                };

                var rawData = context.Zakazi
                    .Select(z => new { z.full_price, z.Client.surname, z.Client.name })
                    .ToList();

                var topClients = rawData
                    .Where(z => z.surname != null)
                    .GroupBy(z => new { z.surname, z.name })
                    .Select(g => new
                    {
                        ClientName = $"{g.Key.surname} {g.Key.name}",
                        TotalAmount = g.Sum(z => z.full_price) ?? 0
                    })
                    .OrderByDescending(g => g.TotalAmount)
                    .Take(10)
                    .ToList();

                if (topClients.Count == 0)
                {
                    currentPlotModel.Title = "Нет данных для отображения";
                    plotView.Model = currentPlotModel;
                    return;
                }

                var pieSeries = new PieSeries
                {
                    StrokeThickness = 1,
                    InsideLabelPosition = 0.8,
                    AngleSpan = 360,
                    StartAngle = 0,
                    InsideLabelFormat = "{1:0} руб",
                    OutsideLabelFormat = ""
                };

                var colors = new[] {"#2563EB", "#3B82F6", "#60A5FA", "#1E40AF", "#1D4ED8",
                     "#2563EB", "#3B82F6", "#60A5FA", "#93C5FD", "#BFDBFE"};

                for (int i = 0; i < topClients.Count; i++)
                {
                    string shortName = topClients[i].ClientName.Length > 15 ?
                        topClients[i].ClientName.Substring(0, 15) + "..." :
                        topClients[i].ClientName;

                    var slice = new PieSlice(shortName, (double)topClients[i].TotalAmount);
                    slice.Fill = OxyColor.Parse(colors[i % colors.Length]);
                    pieSeries.Slices.Add(slice);
                }

                currentPlotModel.Series.Add(pieSeries);
                plotView.Model = currentPlotModel;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании графика: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
