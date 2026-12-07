namespace SmtOrders.Domain.Entities;

public class Order : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public ICollection<Board> Boards { get; set; } = new List<Board>();
}
