using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.DTOs
{
    public class ProductListItemDto
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public decimal Price { get; set; }
        public bool StockStatus { get; set; }
        public string Brand { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string Store { get; set; } = null!;
        public string? CoverImageUrl { get; set; }
    }
}
