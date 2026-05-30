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
    /// Логика взаимодействия для CreatePostavWindow.xaml
    /// </summary>
    public partial class CreatePostavWindow : Window
    {
        private stroikaEntities1 context => Modeldb.GetContext();
        UserWindow _parentWindow;
        Postavschiki new_postav = null;

        public CreatePostavWindow(UserWindow parentWindow)
        {
            InitializeComponent();
            _parentWindow = parentWindow;
        }

        public CreatePostavWindow(Postavschiki postav, UserWindow parentWindow)
        {
            InitializeComponent();
            _parentWindow = parentWindow;
            new_postav = postav;
            postavHeader.Text = "Редактирование поставщика";
            postavName_txt.Text = new_postav.name_company;
            postavAddress_txt.Text = new_postav.adress;
            postavOpisanie_txt.Text = new_postav.opisanie;
            Create_btn.Content = "Сохранить";
        }

        private void buttonCreateClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(postavName_txt.Text) ||
                string.IsNullOrWhiteSpace(postavAddress_txt.Text))
            {
                MessageBox.Show("Не все поля заполнены!");
                return;
            }

            string postav_name = postavName_txt.Text.Trim();

            if (new_postav != null)
            {
                var result = Validation.EditPostavValidation(postav_name, new_postav);
                if (!result.isValid)
                {
                    MessageBox.Show(result.error);
                    return;
                }
            }
            else
            {
                var result = Validation.CreatePostavValidation(postav_name);
                if (!result.isValid)
                {
                    MessageBox.Show(result.error);
                    return;
                }
                new_postav = new Postavschiki();
                context.Postavschiki.Add(new_postav);
            }

            new_postav.name_company = postavName_txt.Text;
            new_postav.adress = postavAddress_txt.Text;
            new_postav.opisanie = postavOpisanie_txt.Text;

            context.SaveChanges();
            EdDelRep newrep = new EdDelRep();
            newrep.user_id = _parentWindow.current_emp.id;
            if (Create_btn.Content.ToString() == "Сохранить") { newrep.deistv_name = "отредактировал"; }
            else { newrep.deistv_name = "добавил"; }
            newrep.table_name = "поставщика";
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
