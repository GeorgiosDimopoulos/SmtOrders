namespace SmtOrders.Domain.Entities;

public class Component : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;
}
