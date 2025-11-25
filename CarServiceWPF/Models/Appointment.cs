using System;

namespace CarServiceWPF.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Запланирован";
        public string CarModel { get; set; }
        public string CarNumber { get; set; }
        public string Notes { get; set; }

        // Дополнительные свойства для отображения в интерфейсе
        public string ServiceName { get; set; }
        public string ServicePrice { get; set; }
        public string FormattedDate { get; set; }
        public string ClientUsername { get; set; }

        // Конструктор по умолчанию
        public Appointment() { }

        // Конструктор для удобного создания
        public Appointment(int clientId, int serviceId, DateTime appointmentDate,
                          string carModel, string carNumber, string notes = "")
        {
            ClientId = clientId;
            ServiceId = serviceId;
            AppointmentDate = appointmentDate;
            CarModel = carModel;
            CarNumber = carNumber;
            Notes = notes;
            Status = "Запланирован";
        }
    }
}