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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace kurs55
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private stroikaEntities1 context => Modeldb.GetContext();
        private employee emp;

        public MainWindow()
        {
            InitializeComponent();
            CreateDefaultAdmin();
            LoadRememberedCredentials();
        }
        private void LoadRememberedCredentials()
        {
            try
            {
                var (savedLogin, savedPassword) = RememberMe.LoadCredentials();
                if (!string.IsNullOrEmpty(savedLogin) && !string.IsNullOrEmpty(savedPassword))
                {
                    login_txt.Text = savedLogin;
                    password_txt.Text = savedPassword;
                    chkRememberMe.IsChecked = true;
                }
            }
            catch {/*и так сойдет*/ }
        }
        private void CreateDefaultAdmin()
        {
            bool isEmpty = !context.employee.Any(e => e.role_id == 1);
            if (isEmpty)
            {
                emp = new employee();
                emp.emp_name = "Иван"; emp.emp_surname = "Иванов"; emp.emp_otchestvo = "Иванович";
                string defaultpass = "12345678";
                emp.password = HashPass.HashPasswordWithBcrypt(defaultpass);
                emp.role_id = 1; emp.login = "admin";
                context.employee.Add(emp);
                context.SaveChanges();
                MessageBox.Show("Пользователи admin отсутствуют в базе! Создан стандартный пользователь admin.");
            }
            else
            {
                return;
            }
        }
        private void Button_voiti_Click(object sender, RoutedEventArgs e)
        {
            var user = context.employee.FirstOrDefault(emp => emp.login == login_txt.Text);
            if (user != null && HashPass.VerifyBcryptPassword(password_txt.Text, user.password))
            {
                if (chkRememberMe.IsChecked == true)
                {
                    RememberMe.SaveCredentials(login_txt.Text, password_txt.Text);
                }
                else
                {
                    RememberMe.ClearCredentials();
                }

                if (user.role_id == 1)
                {
                    AdminWindow adminWindow = new AdminWindow(user)
                    {
                        WindowStartupLocation = WindowStartupLocation,
                        Left = Left,
                        Top = Top
                    };
                    adminWindow.Show();
                    this.Close();
                }
                else
                {
                    UserWindow userWindow = new UserWindow(user)
                    {
                        WindowStartupLocation = WindowStartupLocation,
                        Left = Left,
                        Top = Top
                    };
                    userWindow.Show();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Ошибка в логине или пароле! Пользователь не существует!");
            }
        }
    }
}
