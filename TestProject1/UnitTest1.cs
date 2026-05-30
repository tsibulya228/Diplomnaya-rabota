using kurs55.Model;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs55.Tests
{
    [TestFixture]
    public class Tests
    {
        private Mock<stroikaEntities1> _mockContext;
        private employee emp;
        private Role role;
        private Tovari tovar;
        private category category;
        private Postavschiki postavschik;
        private Client client;

        [SetUp]
        public void Setup()
        {
            _mockContext = new Mock<stroikaEntities1>();
            SetupTestData();
        }

        private void SetupTestData()
        {
            // Тестовые пользователи
            var testUsers = new List<employee>
            {
                new employee { id = 1, login = "admin", password = "12345678", role_id = 1 },
                new employee { id = 2, login = "user1", password = "12345678", role_id = 2 },
                new employee { id = 3, login = "user2", password = "12345678", role_id = 2 }
            }.AsQueryable();

            // Тестовые роли
            var testRoles = new List<Role>
            {
                new Role { id = 1, role_name = "admin" },
                new Role { id = 2, role_name = "user" }
            }.AsQueryable();

            // Тестовые товары
            var testTovari = new List<Tovari>
            {
                new Tovari { id = 1, name_tovar = "Кирпич", price = 100, count = 50 },
                new Tovari { id = 2, name_tovar = "Цемент", price = 200, count = 30 },
                new Tovari { id = 3, name_tovar = "Плитка", price = 300, count = 20 }
            }.AsQueryable();

            // Тестовые категории
            var testCategories = new List<category>
            {
                new category { id = 1, name = "Строительные материалы" },
                new category { id = 2, name = "Отделочные материалы" }
            }.AsQueryable();

            // Тестовые поставщики
            var testPostavschiki = new List<Postavschiki>
            {
                new Postavschiki { id = 1, name_company = "СтройМаркет" },
                new Postavschiki { id = 2, name_company = "СтройГород" }
            }.AsQueryable();

            // Тестовые клиенты
            var testClients = new List<Client>
            {
                new Client { id = 1, name = "Иван", surname = "Петров", phone = "79001234567", inn = "1234567890" },
                new Client { id = 2, name = "Мария", surname = "Иванова", phone = "79007654321", inn = "0987654321" }
            }.AsQueryable();

            // Тестовые заказы
            var testZakazi = new List<Zakazi>
            {
                new Zakazi { id = 1, id_client = 1, id_employee = 2, full_price = 1000, status_id = 1 }
            }.AsQueryable();

            // Тестовые статусы заказов
            var testOrderStatus = new List<OrderStatus>
            {
                new OrderStatus { id = 1, status_name = "Новый" },
                new OrderStatus { id = 2, status_name = "Оплачен" }
            }.AsQueryable();

            // Мокаем DbSet'ы
            MockDbSet(_mockContext, testUsers, c => c.employee);
            MockDbSet(_mockContext, testRoles, c => c.Role);
            MockDbSet(_mockContext, testTovari, c => c.Tovari);
            MockDbSet(_mockContext, testCategories, c => c.category);
            MockDbSet(_mockContext, testPostavschiki, c => c.Postavschiki);
            MockDbSet(_mockContext, testClients, c => c.Client);
            MockDbSet(_mockContext, testZakazi, c => c.Zakazi);
            MockDbSet(_mockContext, testOrderStatus, c => c.OrderStatus);
        }

        private void MockDbSet<T>(Mock<stroikaEntities1> context, IQueryable<T> data,
           System.Linq.Expressions.Expression<Func<stroikaEntities1, DbSet<T>>> expression) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            context.Setup(expression).Returns(mockSet.Object);
        }

        // ========== ТЕСТЫ ДЛЯ HashPass ==========
        [Test]
        public void TestHashPasswordAndNotVerify()
        {
            string password = "qwerty123";
            string hash = HashPass.HashPasswordWithBcrypt(password);
            bool isValid = HashPass.VerifyBcryptPassword("wrongpassword", hash);

            Assert.IsFalse(isValid);
        }

        [Test]
        public void Password_HashAndVerify_ShouldWork()
        {
            string password = "qwerty123";
            string hash = HashPass.HashPasswordWithBcrypt(password);
            bool isValid = HashPass.VerifyBcryptPassword(password, hash);

            Assert.IsTrue(isValid);
        }

        [Test]
        public void HashPassword_EmptyPassword_ShouldWork()
        {
            string password = "";
            string hash = HashPass.HashPasswordWithBcrypt(password);
            bool isValid = HashPass.VerifyBcryptPassword(password, hash);

            Assert.IsTrue(isValid);
        }

        // ========== ТЕСТЫ ДЛЯ ВАЛИДАЦИИ ПОЛЬЗОВАТЕЛЕЙ ==========
        [Test]
        public void CreateUserValidation_DuplicateLogin_ReturnsError()
        {
            var result = Validation.CreateUserValidation("admin", "12345678", _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Пользователь с таким логином уже существует!", result.error);
        }

        [Test]
        public void CreateUserValidation_ValidData_ReturnsSuccess()
        {
            var result = Validation.CreateUserValidation("newuser", "12345678", _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        [Test]
        public void CreateUserValidation_PasswordTooShort_ReturnsError()
        {
            var result = Validation.CreateUserValidation("newuser", "1234567", _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Должно быть не меньше 8 символов", result.error);
        }

        [Test]
        public void EditUserValidation_DuplicateLogin_ReturnsError()
        {
            emp = _mockContext.Object.employee.FirstOrDefault(e => e.login == "user1");
            role = _mockContext.Object.Role.FirstOrDefault(r => r.role_name == "user");
            var result = Validation.EditUserValidation("user2", "12345678", role, emp, _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Пользователь с таким логином уже существует!", result.error);
        }

        [Test]
        public void EditUserValidation_ChangeAdminRole_ReturnsError()
        {
            emp = _mockContext.Object.employee.FirstOrDefault(e => e.login == "admin");
            role = _mockContext.Object.Role.FirstOrDefault(r => r.role_name == "user");
            var result = Validation.EditUserValidation("admin", "12345678", role, emp, _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Вы не можете менять роль админа!", result.error);
        }

        [Test]
        public void EditUserValidation_ValidData_ReturnsSuccess()
        {
            emp = _mockContext.Object.employee.FirstOrDefault(e => e.login == "user1");
            role = _mockContext.Object.Role.FirstOrDefault(r => r.role_name == "user");
            var result = Validation.EditUserValidation("user1_updated", "12345678", role, emp, _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        // ========== ТЕСТЫ ДЛЯ ВАЛИДАЦИИ ТОВАРОВ ==========
        [Test]
        public void CreateTovarValidation_DuplicateName_ReturnsError()
        {
            var result = Validation.CreateTovarValidation("Кирпич", _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Товар с таким названием уже существует!", result.error);
        }

        [Test]
        public void CreateTovarValidation_ValidData_ReturnsSuccess()
        {
            var result = Validation.CreateTovarValidation("Новый товар", _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        [Test]
        public void EditTovarValidation_DuplicateName_ReturnsError()
        {
            tovar = _mockContext.Object.Tovari.FirstOrDefault(t => t.name_tovar == "Цемент");
            var result = Validation.EditTovarValidation("Кирпич", tovar, _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Товар с таким названием уже существует!", result.error);
        }

        [Test]
        public void EditTovarValidation_ValidData_ReturnsSuccess()
        {
            tovar = _mockContext.Object.Tovari.FirstOrDefault(t => t.name_tovar == "Цемент");
            var result = Validation.EditTovarValidation("Цемент обновленный", tovar, _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        // ========== ТЕСТЫ ДЛЯ ВАЛИДАЦИИ КАТЕГОРИЙ ==========
        [Test]
        public void CreateCategoryValidation_DuplicateName_ReturnsError()
        {
            var result = Validation.CreateCategoryValidation("Строительные материалы", _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Категория с таким названием уже существует!", result.error);
        }

        [Test]
        public void CreateCategoryValidation_ValidData_ReturnsSuccess()
        {
            var result = Validation.CreateCategoryValidation("Новая категория", _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        [Test]
        public void EditCategoryValidation_DuplicateName_ReturnsError()
        {
            category = _mockContext.Object.category.FirstOrDefault(c => c.name == "Отделочные материалы");
            var result = Validation.EditCategoryValidation("Строительные материалы", category, _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Категория с таким названием уже существует!", result.error);
        }

        [Test]
        public void EditCategoryValidation_ValidData_ReturnsSuccess()
        {
            category = _mockContext.Object.category.FirstOrDefault(c => c.name == "Отделочные материалы");
            var result = Validation.EditCategoryValidation("Отделочные материалы обновленные", category, _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        // ========== ТЕСТЫ ДЛЯ ВАЛИДАЦИИ ПОСТАВЩИКОВ ==========
        [Test]
        public void CreatePostavValidation_DuplicateName_ReturnsError()
        {
            var result = Validation.CreatePostavValidation("СтройМаркет", _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Поставщик с таким названием уже существует!", result.error);
        }

        [Test]
        public void CreatePostavValidation_ValidData_ReturnsSuccess()
        {
            var result = Validation.CreatePostavValidation("Новый поставщик", _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        [Test]
        public void EditPostavValidation_DuplicateName_ReturnsError()
        {
            postavschik = _mockContext.Object.Postavschiki.FirstOrDefault(p => p.name_company == "СтройГород");
            var result = Validation.EditPostavValidation("СтройМаркет", postavschik, _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Поставщик с таким названием уже существует!", result.error);
        }

        [Test]
        public void EditPostavValidation_ValidData_ReturnsSuccess()
        {
            postavschik = _mockContext.Object.Postavschiki.FirstOrDefault(p => p.name_company == "СтройГород");
            var result = Validation.EditPostavValidation("СтройГород обновленный", postavschik, _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        // ========== ТЕСТЫ ДЛЯ ВАЛИДАЦИИ КЛИЕНТОВ ==========
        [Test]
        public void CreateClientValidation_DuplicatePhone_ReturnsError()
        {
            var result = Validation.CreateClientValidation("79001234567", "1111111111", _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Клиент с таким номером телефона уже существует!", result.error);
        }

        [Test]
        public void CreateClientValidation_DuplicateINN_ReturnsError()
        {
            var result = Validation.CreateClientValidation("79009998877", "1234567890", _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Клиент с таким ИНН уже существует!", result.error);
        }

        [Test]
        public void CreateClientValidation_ValidData_ReturnsSuccess()
        {
            var result = Validation.CreateClientValidation("79001112233", "5555555555", _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }

        [Test]
        public void EditClientValidation_DuplicatePhone_ReturnsError()
        {
            client = _mockContext.Object.Client.FirstOrDefault(c => c.name == "Иван");
            var result = Validation.EditClientValidation("79007654321", "1234567890", client, _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Клиент с таким номером телефона уже существует!", result.error);
        }

        [Test]
        public void EditClientValidation_DuplicateINN_ReturnsError()
        {
            client = _mockContext.Object.Client.FirstOrDefault(c => c.name == "Иван");
            var result = Validation.EditClientValidation("79001234567", "0987654321", client, _mockContext.Object);

            Assert.IsFalse(result.isValid);
            Assert.AreEqual("Клиент с таким ИНН уже существует!", result.error);
        }

        [Test]
        public void EditClientValidation_ValidData_ReturnsSuccess()
        {
            client = _mockContext.Object.Client.FirstOrDefault(c => c.name == "Иван");
            var result = Validation.EditClientValidation("79009998877", "1234567890", client, _mockContext.Object);

            Assert.IsTrue(result.isValid);
            Assert.AreEqual("", result.error);
        }
    }
}
