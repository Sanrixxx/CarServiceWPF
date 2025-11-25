using System.Linq;

namespace CarServiceWPF.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        // Разделенные поля ФИО
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }

        // Вычисляемое свойство только для чтения
        public string FullName
        {
            get
            {
                var parts = new[] { LastName, FirstName, MiddleName };
                return string.Join(" ", parts.Where(p => !string.IsNullOrEmpty(p))).Trim();
            }
        }

        public string Phone { get; set; }
    }
}