namespace OrderEase.Domain.Entities;

public class OrderDetail : Auditable
{
    public long OrderId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Navigation properties
    public Order Order { get; set; }
    public Product Product { get; set; }
}