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
    /// Логика взаимодействия для CreateCategoryWindow.xaml
    /// </summary>
    public partial class CreateCategoryWindow : Window
    {
        private stroikaEntities1 context => Modeldb.GetContext();
        UserWindow _parentWindow;
        category new_category = null;

        public CreateCategoryWindow(UserWindow parentWindow)
        {
            InitializeComponent();
            _parentWindow = parentWindow;
        }

        public CreateCategoryWindow(category cat, UserWindow parentWindow)
        {
            InitializeComponent();
            _parentWindow = parentWindow;
            new_category = cat;
            catHeader.Text = "Редактирование категории";
            catName_txt.Text = new_category.name;
            Create_btn.Content = "Сохранить";
        }

        private void buttonCreateClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(catName_txt.Text))
            {
                MessageBox.Show("Введите название категории!");
                return;
            }

            string category_name = catName_txt.Text.Trim();

            if (new_category != null)
            {
                var result = Validation.EditCategoryValidation(category_name, new_category);
                if (!result.isValid)
                {
                    MessageBox.Show(result.error);
                    return;
                }
            }
            else
            {
                var result = Validation.CreateCategoryValidation(category_name);
                if (!result.isValid)
                {
                    MessageBox.Show(result.error);
                    return;
                }
                new_category = new category();
                context.category.Add(new_category);
            }

            new_category.name = category_name;
            context.SaveChanges();
            EdDelRep newrep = new EdDelRep();
            newrep.user_id = _parentWindow.current_emp.id;
            if (Create_btn.Content.ToString() == "Сохранить") { newrep.deistv_name = "отредактировал"; }
            else { newrep.deistv_name = "добавил"; }
            newrep.table_name = "категорию";
            newrep.date_update = DateTime.Now;
            context.EdDelRep.Add(newrep);
            context.SaveChanges();
            _parentWindow.RefreshData();
            this.Close();
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
