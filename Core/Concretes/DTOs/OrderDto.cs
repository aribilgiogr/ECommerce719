using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.DTOs
{
    public class OrderDto
    {
        public string OrderId { get; set; } = null!;
        public int ProductCount => Items.Count();
        public decimal TotalPrice => Items.Any() ? Items.Sum(i => i.UnitTotalPrice) : 0;
        public DateTime OrderedAt { get; set; }
        public OrderStatus Status { get; set; }
        public IEnumerable<OrderItemDto> Items { get; set; } = [];
    }
}
