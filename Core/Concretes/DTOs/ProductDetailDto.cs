using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.DTOs
{
    public class ProductDetailDto
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Slug { get; set; } = null!;
        public decimal Price { get; set; }
        public bool StockStatus => StockQuantity > 0;
        public int StockQuantity { get; set; }
        public string Sku { get; set; } = null!;
        public string BrandId { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public string CategoryId { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string Store { get; set; } = null!;
        public string? CoverImageUrl { get; set; }
        public Dictionary<string, string> Features { get; set; } = [];
        public IEnumerable<string> Images { get; set; } = [];
        public int ReviewCount { get; set; }
        public int Rating { get; set; }
    }
}
