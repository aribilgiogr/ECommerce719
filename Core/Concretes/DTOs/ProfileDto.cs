using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.DTOs
{
    public class ProfileDto
    {
        public string Id { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Dictionary<string, object>? MetaData { get; set; }
    }
}
