using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Abstracts.Bases
{
    public abstract class BaseEntity
    {
        // Sample Guid: 1234-ABCD-4567-1234-ABCD
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Active { get; set; } = true;
        public bool Deleted { get; set; } = false;
        public DateTime? UpdatedAt { get; set; }
    }
}
