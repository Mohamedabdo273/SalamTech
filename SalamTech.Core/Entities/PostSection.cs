using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalamTech.Core.Entities
{
    [Table("PostSection")]
    public class PostSection
    {
        public int Id { get; set; }
        public int BlogId { get; set; }
        public virtual Blog Blog { get; set; }
        public string SubTitle { get; set; } = string.Empty;
        public string Paragraph { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int? Order { get; set; }
    }
}
