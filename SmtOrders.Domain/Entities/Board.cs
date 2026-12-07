namespace SmtOrders.Domain.Entities;

public class Board : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public int Length { get; set; }
    public int Width { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public ICollection<Component> Components { get; set; } = new List<Component>();    
}