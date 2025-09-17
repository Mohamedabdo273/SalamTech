using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class PostSection
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public virtual PostBlog Post { get; set; }
        public string SubTitle { get; set; } = string.Empty;
        public string Paragraph { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int? Order { get; set; }
    }
}
