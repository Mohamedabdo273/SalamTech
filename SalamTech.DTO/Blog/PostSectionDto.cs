namespace SalamTech.DTO.Blog
{
    public class PostSectionDto
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public string SubTitle { get; set; } = string.Empty;
        public string Paragraph { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int Order { get; set; }
    }

    public class CreatePostSectionDto
    {
        public string SubTitle { get; set; } = string.Empty;
        public string Paragraph { get; set; } = string.Empty;
        public int PostId { get; set; }
    }

    public class UpdatePostSectionDto 
    {
        public string SubTitle { get; set; } = string.Empty;
        public string Paragraph { get; set; } = string.Empty;
    }
}
