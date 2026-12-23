using Core.Abstracts.Bases;
using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.Entities
{
    public class Order : BaseEntity
    {
        public string CustomerId { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public virtual ICollection<OrderItem> Items { get; set; } = [];
    }
}
