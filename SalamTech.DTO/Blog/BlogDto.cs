using System;

namespace SalamTech.DTO.Blog
{
    public class BlogDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public bool Inactive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool IsVideo { get; set; }
        public bool NewBlog { get; set; }
        public int TypeId { get; set; }
    }

    public class CreateBlogDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public bool IsVideo { get; set; }
        public bool NewBlog { get; set; }
        public int TypeId { get; set; }
    }

    public class UpdateBlogDto : CreateBlog
    {
    }
}
