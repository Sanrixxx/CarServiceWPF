using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using CarServiceWPF.Models;

namespace CarServiceWPF.Database
{
    public class DatabaseManager
    {
        private DatabaseConnection dbConnection;

        public DatabaseManager()
        {
            dbConnection = new DatabaseConnection();
        }

        

        private void CreateTables()
        {
            string[] tables = {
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

            // Добавляем проверку и добавление столбцов для существующей таблицы Users
            string[] alterTables = {
        @"IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'LastName')
        ALTER TABLE Users ADD LastName NVARCHAR(50)",

        @"IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'FirstName')
        ALTER TABLE Users ADD FirstName NVARCHAR(50)",

        @"IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'MiddleName')
        ALTER TABLE Users ADD MiddleName NVARCHAR(50)",

        @"IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'Phone')
        ALTER TABLE Users ADD Phone NVARCHAR(20)"
    };

            using (var connection = dbConnection.GetConnection())
            {
                connection.Open();

                // Создаем таблицы если их нет
                foreach (var table in tables)
                {
                    using (var command = new SqlCommand(table, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // Добавляем недостающие столбцы
                foreach (var alter in alterTables)
                {
                    using (var command = new SqlCommand(alter, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        public void ForceDatabaseUpdate()
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();

                    // Удаляем и пересоздаем таблицы
                    string[] dropTables = {
                "IF EXISTS (SELECT * FROM sysobjects WHERE name='Appointments' AND xtype='U') DROP TABLE Appointments",
                "IF EXISTS (SELECT * FROM sysobjects WHERE name='Services' AND xtype='U') DROP TABLE Services",
                "IF EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U') DROP TABLE Users"
            };

                    foreach (var drop in dropTables)
                    {
                        using (var command = new SqlCommand(drop, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }

                    // Пересоздаем таблицы
                    CreateTables();
                    InsertDefaultData();

                    MessageBox.Show("База данных успешно обновлена!", "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления базы: {ex.Message}", "Ошибка");
            }
        }
        private void InsertDefaultData()
        {
            using (var connection = dbConnection.GetConnection())
            {
                connection.Open();

                // Проверяем и обновляем структуру пользователей
                string checkUsersSql = "SELECT COUNT(*) FROM Users";
                using (var checkCmd = new SqlCommand(checkUsersSql, connection))
                {
                    int userCount = (int)checkCmd.ExecuteScalar();
                    if (userCount == 0)
                    {
                        // Добавляем пользователей с разделенными ФИО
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

                // Проверяем и добавляем услуги
                string checkServicesSql = "SELECT COUNT(*) FROM Services";
                using (var checkCmd = new SqlCommand(checkServicesSql, connection))
                {
                    int serviceCount = (int)checkCmd.ExecuteScalar();
                    if (serviceCount == 0)
                    {
                        // Очищаем таблицу если есть старые данные
                        string clearSql = "DELETE FROM Services";
                        using (var clearCmd = new SqlCommand(clearSql, connection))
                        {
                            clearCmd.ExecuteNonQuery();
                        }

                        // Добавляем услуги с корректными иконками
                        string[] services = {
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Замена масла', N'Полная замена моторного масла и фильтра', 2500, 60, N'Техобслуживание', N'🛢️')",
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Замена тормозов', N'Замена тормозных колодок и дисков', 8500, 120, N'Тормозная система', N'🛑')",
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Развал-схождения', N'Компьютерная регулировка углов колес', 3000, 90, N'Ходовая часть', N'🎯')",
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Диагностика', N'Полная компьютерная диагностика', 2000, 45, N'Диагностика', N'🔍')",
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Шиномонтаж', N'Сезонная замена и балансировка колес', 1500, 60, N'Колеса', N'🌀')",
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Чистка кондиционера', N'Очистка и заправка кондиционера', 4000, 75, N'Кондиционер', N'❄️')",
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Химчистка', N'Полная химчистка салона', 12000, 180, N'Кузов', N'🧽')",
                    "INSERT INTO Services (Name, Description, Price, Duration, Category, Icon) VALUES (N'Полировка', N'Полировка и защита кузова', 8000, 150, N'Кузов', N'✨')"
                };

                        foreach (var service in services)
                        {
                            using (var command = new SqlCommand(service, connection))
                            {
                                try
                                {
                                    command.ExecuteNonQuery();
                                }
                                catch (Exception ex)
                                {
                                    // Если есть проблема с эмодзи, вставляем без них
                                    string safeService = service.Replace("N'🛢️'", "N'🛢️'")
                                                               .Replace("N'🛑'", "N'🛑'")
                                                               .Replace("N'🎯'", "N'🎯'")
                                                               .Replace("N'🔍'", "N'🔍'")
                                                               .Replace("N'🌀'", "N'🌀'")
                                                               .Replace("N'❄️'", "N'❄️'")
                                                               .Replace("N'🧽'", "N'🧽'")
                                                               .Replace("N'✨'", "N'✨'");
                                    using (var safeCommand = new SqlCommand(safeService, connection))
                                    {
                                        safeCommand.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public User AuthenticateUser(string username, string password)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = @"SELECT Id, Username, Password, Email, Role, LastName, FirstName, MiddleName, Phone 
                                  FROM Users WHERE Username = @username AND Password = @password";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Password = reader.GetString(2),
                                    Email = reader.GetString(3),
                                    Role = reader.GetString(4),
                                    LastName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                    FirstName = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                    MiddleName = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                    Phone = reader.IsDBNull(8) ? "" : reader.GetString(8)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}", "Ошибка");
            }
            return null;
        }

        public bool RegisterUser(string lastName, string firstName, string middleName, string phone, string email, string username, string password)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();

                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = @username OR Email = @email";
                    using (var checkCmd = new SqlCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);
                        checkCmd.Parameters.AddWithValue("@email", email);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином или email уже существует!", "Ошибка");
                            return false;
                        }
                    }

                    string insertSql = @"
                        INSERT INTO Users (Username, Password, Email, Role, LastName, FirstName, MiddleName, Phone)
                        VALUES (@username, @password, @email, 'Client', @lastName, @firstName, @middleName, @phone)";

                    using (var insertCmd = new SqlCommand(insertSql, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@username", username);
                        insertCmd.Parameters.AddWithValue("@password", password);
                        insertCmd.Parameters.AddWithValue("@email", email);
                        insertCmd.Parameters.AddWithValue("@lastName", lastName);
                        insertCmd.Parameters.AddWithValue("@firstName", firstName);
                        insertCmd.Parameters.AddWithValue("@middleName", middleName ?? "");
                        insertCmd.Parameters.AddWithValue("@phone", phone);

                        int rowsAffected = insertCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Регистрация прошла успешно!", "Успех");
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка");
            }
            return false;
        }

        public List<Service> GetServices()
        {
            var services = new List<Service>();
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM Services ORDER BY Category, Name";

                    using (var command = new SqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            services.Add(new Service
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Price = reader.GetDecimal(3),
                                Duration = reader.GetInt32(4),
                                Category = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Icon = reader.IsDBNull(6) ? "" : reader.GetString(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка");
            }
            return services;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM Users ORDER BY Role, Username";

                    using (var command = new SqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Password = reader.GetString(2),
                                Email = reader.GetString(3),
                                Role = reader.GetString(4),
                                LastName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                FirstName = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                MiddleName = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                Phone = reader.IsDBNull(8) ? "" : reader.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения пользователей: {ex.Message}", "Ошибка");
            }
            return users;
        }

        public bool AddService(Service service)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = @"
                        INSERT INTO Services (Name, Description, Price, Duration, Category, Icon)
                        VALUES (@name, @description, @price, @duration, @category, @icon)";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", service.Name);
                        command.Parameters.AddWithValue("@description", service.Description);
                        command.Parameters.AddWithValue("@price", service.Price);
                        command.Parameters.AddWithValue("@duration", service.Duration);
                        command.Parameters.AddWithValue("@category", service.Category);
                        command.Parameters.AddWithValue("@icon", service.Icon);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления услуги: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public bool DeleteService(int serviceId)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();

                    string checkSql = "SELECT COUNT(*) FROM Appointments WHERE ServiceId = @serviceId";
                    using (var checkCmd = new SqlCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@serviceId", serviceId);
                        int appointmentCount = (int)checkCmd.ExecuteScalar();

                        if (appointmentCount > 0)
                        {
                            MessageBox.Show("Нельзя удалить услугу, на которую есть записи!", "Ошибка");
                            return false;
                        }
                    }

                    string deleteSql = "DELETE FROM Services WHERE Id = @id";
                    using (var command = new SqlCommand(deleteSql, connection))
                    {
                        command.Parameters.AddWithValue("@id", serviceId);
                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления услуги: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public bool UpdateService(Service service)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = @"
                        UPDATE Services
                        SET Name = @name, Description = @description, Price = @price,
                            Duration = @duration, Category = @category, Icon = @icon
                        WHERE Id = @id";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", service.Name);
                        command.Parameters.AddWithValue("@description", service.Description);
                        command.Parameters.AddWithValue("@price", service.Price);
                        command.Parameters.AddWithValue("@duration", service.Duration);
                        command.Parameters.AddWithValue("@category", service.Category);
                        command.Parameters.AddWithValue("@icon", service.Icon);
                        command.Parameters.AddWithValue("@id", service.Id);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления услуги: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public bool AddUser(User user)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();

                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = @username OR Email = @email";
                    using (var checkCmd = new SqlCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@username", user.Username);
                        checkCmd.Parameters.AddWithValue("@email", user.Email);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином или email уже существует!", "Ошибка");
                            return false;
                        }
                    }

                    string insertSql = @"
                        INSERT INTO Users (Username, Password, Email, Role, LastName, FirstName, MiddleName, Phone)
                        VALUES (@username, @password, @email, @role, @lastName, @firstName, @middleName, @phone)";

                    using (var command = new SqlCommand(insertSql, connection))
                    {
                        command.Parameters.AddWithValue("@username", user.Username);
                        command.Parameters.AddWithValue("@password", user.Password);
                        command.Parameters.AddWithValue("@email", user.Email);
                        command.Parameters.AddWithValue("@role", user.Role);
                        command.Parameters.AddWithValue("@lastName", user.LastName);
                        command.Parameters.AddWithValue("@firstName", user.FirstName);
                        command.Parameters.AddWithValue("@middleName", user.MiddleName ?? "");
                        command.Parameters.AddWithValue("@phone", user.Phone);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления пользователя: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();

                    string checkSql = "SELECT COUNT(*) FROM Appointments WHERE ClientId = @userId";
                    using (var checkCmd = new SqlCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@userId", userId);
                        int appointmentCount = (int)checkCmd.ExecuteScalar();

                        if (appointmentCount > 0)
                        {
                            MessageBox.Show("Нельзя удалить пользователя, у которого есть записи!", "Ошибка");
                            return false;
                        }
                    }

                    string checkAdminSql = "SELECT COUNT(*) FROM Users WHERE Role = 'Admin'";
                    using (var checkAdminCmd = new SqlCommand(checkAdminSql, connection))
                    {
                        int adminCount = (int)checkAdminCmd.ExecuteScalar();
                        if (adminCount <= 1)
                        {
                            var user = GetUserById(userId);
                            if (user?.Role == "Admin")
                            {
                                MessageBox.Show("Нельзя удалить последнего администратора!", "Ошибка");
                                return false;
                            }
                        }
                    }

                    string deleteSql = "DELETE FROM Users WHERE Id = @id";
                    using (var command = new SqlCommand(deleteSql, connection))
                    {
                        command.Parameters.AddWithValue("@id", userId);
                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления пользователя: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public User GetUserById(int userId)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM Users WHERE Id = @id";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", userId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Password = reader.GetString(2),
                                    Email = reader.GetString(3),
                                    Role = reader.GetString(4),
                                    LastName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                    FirstName = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                    MiddleName = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                    Phone = reader.IsDBNull(8) ? "" : reader.GetString(8)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения пользователя: {ex.Message}", "Ошибка");
            }
            return null;
        }

        public bool CreateAppointment(int clientId, int serviceId, DateTime date, string carModel, string carNumber, string notes)
        {
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = @"
                        INSERT INTO Appointments (ClientId, ServiceId, AppointmentDate, CarModel, CarNumber, Notes)
                        VALUES (@clientId, @serviceId, @date, @carModel, @carNumber, @notes)";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@clientId", clientId);
                        command.Parameters.AddWithValue("@serviceId", serviceId);
                        command.Parameters.AddWithValue("@date", date);
                        command.Parameters.AddWithValue("@carModel", carModel ?? "");
                        command.Parameters.AddWithValue("@carNumber", carNumber ?? "");
                        command.Parameters.AddWithValue("@notes", notes ?? "");

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания записи: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public List<Appointment> GetClientAppointments(int clientId)
        {
            var appointments = new List<Appointment>();
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = @"
                SELECT a.*, s.Name as ServiceName, s.Price as ServicePrice
                FROM Appointments a
                JOIN Services s ON a.ServiceId = s.Id
                WHERE a.ClientId = @clientId
                ORDER BY a.AppointmentDate DESC";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@clientId", clientId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var date = reader.GetDateTime(3);
                                appointments.Add(new Appointment
                                {
                                    Id = reader.GetInt32(0),
                                    ClientId = reader.GetInt32(1),
                                    ServiceId = reader.GetInt32(2),
                                    AppointmentDate = date,
                                    Status = reader.IsDBNull(4) ? "Запланирован" : reader.GetString(4),
                                    CarModel = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                    CarNumber = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                    Notes = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                    ServiceName = reader.GetString(8),
                                    ServicePrice = $"{reader.GetDecimal(9):N0} ₽", // Преобразуем decimal в string
                                    FormattedDate = date.ToString("dd.MM.yyyy HH:mm")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка");
            }
            return appointments;
        }

        public List<Appointment> GetAllAppointments()
        {
            var appointments = new List<Appointment>();
            try
            {
                using (var connection = dbConnection.GetConnection())
                {
                    connection.Open();
                    string sql = @"
                SELECT a.*, s.Name as ServiceName, s.Price as ServicePrice, u.Username as ClientUsername
                FROM Appointments a
                JOIN Services s ON a.ServiceId = s.Id
                JOIN Users u ON a.ClientId = u.Id
                ORDER BY a.AppointmentDate DESC";

                    using (var command = new SqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var date = reader.GetDateTime(3);
                            appointments.Add(new Appointment
                            {
                                Id = reader.GetInt32(0),
                                ClientId = reader.GetInt32(1),
                                ServiceId = reader.GetInt32(2),
                                AppointmentDate = date,
                                Status = reader.IsDBNull(4) ? "Запланирован" : reader.GetString(4),
                                CarModel = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                CarNumber = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                Notes = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                ServiceName = reader.GetString(8),
                                ServicePrice = $"{reader.GetDecimal(9):N0} ₽", // Преобразуем decimal в string
                                FormattedDate = date.ToString("dd.MM.yyyy HH:mm"),
                                ClientUsername = reader.GetString(10)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка");
            }
            return appointments;
        }
    }
}