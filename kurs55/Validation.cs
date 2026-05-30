using kurs55.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs55
{
    public class Validation
    {
        // Для CreateUserWindow
        public static (bool isValid, string error) CreateUserValidation(string login, string pas, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.employee.Any(d => d.login == login))
                return (false, "Пользователь с таким логином уже существует!");
            if (pas.Length < 8)
            {
                return (false, "Должно быть не меньше 8 символов");
            }
            if (login.Length < 3) { return (false, "Логин слишком короткий"); }

            return (true, "");
        }
        public static (bool isValid, string error) EditUserValidation(string login, string pas, Role current_role, employee emp, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.employee.Any(d => d.login == login && d.id != emp.id))
                return (false, "Пользователь с таким логином уже существует!");
            if ((pas.Length < 8)&&pas.Length>0)
            {
                return (false, "Должно быть не меньше 8 символов");
            }

            if (emp.role_id == 1)
            {
                if (current_role.id != 1)
                    return (false, "Вы не можете менять роль админа!");
            }
            else
            {
                if (current_role.id == 1)
                    return (false, "Вы не можете сделать этого пользователя админом!");
            }
            return (true, "");
        }
        //для CreatePostavschikWindow
        public static (bool isValid, string error) CreatePostavValidation(string postavName, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.Postavschiki.Any(p => p.name_company == postavName))
                return (false, "Такой поставщик уже существует!");
            return (true, "");
        }
        public static (bool isValid, string error) EditPostavValidation(string postavName, Postavschiki postav, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.Postavschiki.Any(p => p.name_company == postavName && p.id != postav.id))
                return (false, "Такой поставщик уже существует!");
            return (true, "");
        }
        // Для CreateCategoryWindow
        public static (bool isValid, string error) CreateCategoryValidation(string categoryName, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.category.Any(c => c.name == categoryName))
                return (false, "Такая категория уже существует!");

            return (true, "");
        }
        public static (bool isValid, string error) EditCategoryValidation(string categoryName, category cat, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.category.Any(c => c.name == categoryName && c.id != cat.id))
                return (false, "Такая категория уже существует!");

            return (true, "");
        }
        // Для CreateTovarWindow
        public static (bool isValid, string error) CreateTovarValidation(string tovarName, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.Tovari.Any(t => t.name_tovar == tovarName))
                return (false, "Такой товар уже существует!");

            return (true, "");
        }
        public static (bool isValid, string error) EditTovarValidation(string tovarName, Tovari tovar, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.Tovari.Any(t => t.name_tovar == tovarName && t.id != tovar.id))
                return (false, "Такой товар уже существует!");

            return (true, "");
        }
        // Для CreateClientWindow
        public static (bool isValid, string error) CreateClientValidation(string clphone, string clinn, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.Client.Any(c => c.phone == clphone))
                return (false, "Клиент с таким номером телефона уже существует!");
            else if (context.Client.Any(c => c.inn == clinn))
                return (false, "Клиент с таким ИНН уже существует!");
            else
                return (true, "");
        }
        public static (bool isValid, string error) EditClientValidation(string clphone, string clinn, Client clientt, stroikaEntities1 context = null)
        {
            context = context ?? new stroikaEntities1();
            if (context.Client.Any(c => c.phone == clphone && c.id != clientt.id))
                return (false, "Клиент с таким номером телефона уже существует!");
            if (context.Client.Any(c => c.inn == clinn && c.id != clientt.id))
                return (false, "Клиент с таким ИНН уже существует!");
            return (true, "");
        }
    }
}
