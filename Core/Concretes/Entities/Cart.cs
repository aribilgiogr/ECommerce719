using Core.Abstracts.Bases;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.Entities
{
    public class Cart : BaseEntity
    {
        public string CustomerId { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;

        public virtual ICollection<CartItem> Items { get; set; } = [];
    }
}
