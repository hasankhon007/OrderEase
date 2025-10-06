using OrderEase.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderEase.Domain.Entities;

public class Order : Auditable
{
    public long CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }

    // Navigation properties
    public Customer Customer { get; set; }
    public List<OrderDetail> OrderItems { get; set; }
}
