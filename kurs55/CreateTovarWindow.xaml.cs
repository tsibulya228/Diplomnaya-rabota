using kurs55.Model;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для CreateTovarWindow.xaml
    /// </summary>
    public partial class CreateTovarWindow : Window
    {
        private stroikaEntities1 context => Modeldb.GetContext();
        UserWindow _parentWindow;
        Tovari new_tovar = null;
        public CreateTovarWindow(UserWindow parentWindow)
        {
            InitializeComponent();
            _parentWindow = parentWindow;
            LoadComboBoxes();
        }
        public CreateTovarWindow(Tovari tovar, UserWindow parentWindow) : this(parentWindow)
        {
            new_tovar = tovar;
            tovarHeader.Text = "Редактирование товара";
            tovarName_txt.Text = new_tovar.name_tovar;
            tovarPrice_txt.Text = new_tovar.price.ToString();
            tovarCount_txt.Text = new_tovar.count.ToString();
            tovarDescription_txt.Text = new_tovar.description;
            tovarCategory_txt.SelectedValue = new_tovar.id_category;
            tovarPostav_txt.SelectedValue = new_tovar.id_postavschika;
            Create_btn.Content = "Сохранить";
        }
        private void LoadComboBoxes()
        {
            tovarCategory_txt.ItemsSource = context.category.ToList();
            tovarPostav_txt.ItemsSource = context.Postavschiki.ToList();
        }
        private void buttonCreateClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tovarName_txt.Text) ||
                string.IsNullOrWhiteSpace(tovarPrice_txt.Text) ||
                string.IsNullOrWhiteSpace(tovarCount_txt.Text) ||
                tovarCategory_txt.SelectedItem == null ||
                tovarPostav_txt.SelectedItem == null)
            {
                MessageBox.Show("Не все поля заполнены!");
                return;
            }
            if (!int.TryParse(tovarPrice_txt.Text, out int price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть положительным числом!");
                return;
            }
            if (!decimal.TryParse(tovarCount_txt.Text, out decimal count) || count < 0)
            {
                MessageBox.Show("Количество должно быть неотрицательным числом!");
                return;
            }
            string tovar_name = tovarName_txt.Text.Trim();
            if (new_tovar != null)
            {
                var result = Validation.EditTovarValidation(tovar_name, new_tovar);
                if (!result.isValid)
                {
                    MessageBox.Show(result.error);
                    return;
                }
            }
            else
            {
                var result = Validation.CreateTovarValidation(tovar_name);
                if (!result.isValid)
                {
                    MessageBox.Show(result.error);
                    return;
                }
                new_tovar = new Tovari();
                context.Tovari.Add(new_tovar);
            }
            new_tovar.name_tovar = tovarName_txt.Text;
            new_tovar.price = price;
            new_tovar.count = count;
            new_tovar.description = tovarDescription_txt.Text;
            new_tovar.id_category = (int)tovarCategory_txt.SelectedValue;
            new_tovar.id_postavschika = (int)tovarPostav_txt.SelectedValue;

            context.SaveChanges();
            EdDelRep newrep = new EdDelRep();
            newrep.user_id = _parentWindow.current_emp.id;
            if (Create_btn.Content.ToString() == "Сохранить") { newrep.deistv_name = "отредактировал"; }
            else { newrep.deistv_name = "добавил"; }
            newrep.table_name = "товар";
            newrep.date_update = DateTime.Now;
            context.EdDelRep.Add(newrep);
            context.SaveChanges();
            _parentWindow.RefreshData();
            this.Close();
        }
        private void tovarPrice_txt_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }
        private void tovarCount_txt_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (!(Char.IsDigit(e.Text, 0) || (e.Text == ".")
               && (!textBox.Text.Contains(".")
               && textBox.Text.Length != 0)))
            {
                e.Handled = true;
            }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
