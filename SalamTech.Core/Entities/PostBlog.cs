using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SalamTech.Core.Entities
{
    public class PostBlog
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? HeroImageUrl { get; set; }
        public int BlogId { get; set; }
        public virtual ICollection<PostSection> Sections { get; set; } = new List<PostSection>();
    }
}
