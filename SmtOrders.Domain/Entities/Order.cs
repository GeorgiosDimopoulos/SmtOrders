namespace SmtOrders.Domain.Entities;

public class Order : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public ICollection<Board> Boards { get; set; } = new List<Board>();
}
