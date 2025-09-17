using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalamTech.Core.Entities
{
    public class PostBlog
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        [Column(TypeName = "nvarchar(max)")]
        public string? Description { get; set; }
        public string? HeroImageUrl { get; set; }
        public int BlogId { get; set; }
        public virtual ICollection<PostSection> Sections { get; set; } = new List<PostSection>();
    }
}
