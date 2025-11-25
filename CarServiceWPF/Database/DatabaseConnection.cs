using System;
using System.Data.SqlClient;
using System.Windows;

namespace CarServiceWPF.Database
{
    public class DatabaseConnection
    {
        private string connectionString;
        private string databaseName = "AutoMaster";

        public DatabaseConnection()
        {
            // Используем локальный SQL Server (SSMS)
            connectionString = $@"Server=.;Database={databaseName};Integrated Security=True;";

            // Создаем базу и таблицы
            CreateDatabaseAndTables();
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private void CreateDatabaseAndTables()
        {
            try
            {
                // Сначала подключаемся к базе master
                string masterConnectionString = @"Server=.;Database=master;Integrated Security=True;";

                using (var masterConnection = new SqlConnection(masterConnectionString))
                {
                    masterConnection.Open();

                    // Создаем базу если не существует
                    string createDbSql = $@"
                        IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{databaseName}')
                        BEGIN
                            CREATE DATABASE {databaseName};
                            PRINT 'База данных {databaseName} создана';
                        END";

                    using (var command = new SqlCommand(createDbSql, masterConnection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // Теперь подключаемся к нашей базе и создаем таблицы
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Создаем таблицы
                    CreateTables(connection);

                    // Заполняем начальными данными
                    InsertDefaultData(connection);
                }

                MessageBox.Show("База данных AutoMaster готова к работе в SQL Server!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации базы: {ex.Message}\n\nУбедитесь, что:\n1. SQL Server запущен\n2. Используется проверка подлинности Windows", "Ошибка");
            }
        }

        private void CreateTables(SqlConnection connection)
        {
            string[] tables = {
                // Таблица Users
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(50) NOT NULL UNIQUE,
                    Password NVARCHAR(100) NOT NULL,
                    Email NVARCHAR(100) NOT NULL,
                    Role NVARCHAR(20) NOT NULL,
                    LastName NVARCHAR(50),
                    FirstName NVARCHAR(50),
                    MiddleName NVARCHAR(50),
                    Phone NVARCHAR(20),
                    CreatedAt DATETIME DEFAULT GETDATE()
                )",

                // Таблица Services
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Services' AND xtype='U')
                CREATE TABLE Services (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Description NVARCHAR(500),
                    Price DECIMAL(10,2) NOT NULL,
                    Duration INT NOT NULL,
                    Category NVARCHAR(50) NOT NULL,
                    Icon NVARCHAR(10)
                )",

                // Таблица Appointments
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Appointments' AND xtype='U')
                CREATE TABLE Appointments (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ClientId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
                    ServiceId INT NOT NULL FOREIGN KEY REFERENCES Services(Id),
                    AppointmentDate DATETIME NOT NULL,
                    Status NVARCHAR(20) DEFAULT 'Запланирован',
                    CarModel NVARCHAR(50),
                    CarNumber NVARCHAR(20),
                    Notes NVARCHAR(500)
                )"
            };

            foreach (var table in tables)
            {
                using (var command = new SqlCommand(table, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private void InsertDefaultData(SqlConnection connection)
        {
            // Проверяем, есть ли уже пользователи
            string checkUsersSql = "SELECT COUNT(*) FROM Users";
            using (var checkCmd = new SqlCommand(checkUsersSql, connection))
            {
                int userCount = (int)checkCmd.ExecuteScalar();
                if (userCount == 0)
                {
                    // Добавляем пользователей
                    string[] users = {
                        "INSERT INTO Users (Username, Password, Email, Role, LastName, FirstName, MiddleName, Phone) VALUES ('admin', 'admin123', 'admin@autopro.ru', 'Admin', N'Иванов', N'Алексей', N'Сергеевич', '+7 (999) 123-45-67')",
                        "INSERT INTO Users (Username, Password, Email, Role, LastName, FirstName, MiddleName, Phone) VALUES ('mechanic', 'mech123', 'mech@autopro.ru', 'Worker', N'Петров', N'Сергей', N'Владимирович', '+7 (999) 234-56-78')",
                        "INSERT INTO Users (Username, Password, Email, Role, LastName, FirstName, MiddleName, Phone) VALUES ('client', 'client123', 'client@mail.ru', 'Client', N'Сидорова', N'Мария', N'Игоревна', '+7 (999) 345-67-89')"
                    };

                    foreach (var user in users)
                    {
                        using (var command = new SqlCommand(user, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }

            // Проверяем, есть ли уже услуги
            string checkServicesSql = "SELECT COUNT(*) FROM Services";
            using (var checkCmd = new SqlCommand(checkServicesSql, connection))
            {
                int serviceCount = (int)checkCmd.ExecuteScalar();
                if (serviceCount == 0)
                {
                    // Добавляем услуги (без эмодзи для надежности)
                    string[] services = {
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Замена масла', N'Полная замена моторного масла и фильтра', 2500, 60, N'Техобслуживание', N'')",
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Замена тормозов', N'Замена тормозных колодок и дисков', 8500, 120, N'Тормозная система', N'')",
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Развал-схождения', N'Компьютерная регулировка углов колес', 3000, 90, N'Ходовая часть', N'')",
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Диагностика', N'Полная компьютерная диагностика', 2000, 45, N'Диагностика', N'')",
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Шиномонтаж', N'Сезонная замена и балансировка колес', 1500, 60, N'Колеса', N'')",
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Чистка кондиционера', N'Очистка и заправка кондиционера', 4000, 75, N'Кондиционер', N'')",
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Химчистка', N'Полная химчистка салона', 12000, 180, N'Кузов', N'')",
                        "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Полировка', N'Полировка и защита кузова', 8000, 150, N'Кузов', N'')"
                    };

                    foreach (var service in services)
                    {
                        using (var command = new SqlCommand(service, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}