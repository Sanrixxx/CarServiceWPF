public class Service
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Duration { get; set; }
    public string Category { get; set; }
    public string Icon { get; set; }

    // Для отображения в интерфейсе
    public string FormattedPrice => $"{Price:N0} ₽";
    public string FormattedDuration => $"{Duration} мин";
}