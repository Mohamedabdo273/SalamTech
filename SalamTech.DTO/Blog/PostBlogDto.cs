using System.Collections.Generic;

namespace SalamTech.DTO.Blog
{
    public class PostBlogDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string HeroImageUrl { get; set; }
        public int BlogId { get; set; }
        public List<PostSectionDto> Sections { get; set; } = new List<PostSectionDto>();
    }

    public class CreatePostBlogDto 
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public int BlogId { get; set; }
    }

    public class UpdatePostBlogDto 
    { 
        public string Title { get; set; }
        public string Description { get; set; }

    }
}
