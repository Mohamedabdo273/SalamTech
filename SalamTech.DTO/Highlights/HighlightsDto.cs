using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class HighlightDto
    {

        public string Title { get; set; }
        public string Details { get; set; }
        public bool inactive { get; set; }
        public bool IsHighlight { get; set; }
        public List<string> ReferenceLink { get; set; }
    }
    public class CreateHighlightDto: HighlightDto
    {
    }
    public class GetHighlightDto 
    {
        public int id { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public string ImageURL { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool IsHighlight { get; set; }
        public List<string> ReferenceLink { get; set; }

        

    }
    public class GetBlogDto
    {
        public int id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string image { get; set; }
        public bool inactive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool isVideo { get; set; }
        public int TypeID { get; set; }
        public List<string> Links { get; set; }

    }
    public class CreateBlog
    {
        public string Title { get; set; }
        public string Description { get; set; }
        //public string image { get; set; }
        public bool inactive { get; set; }
        //public DateTime? CreatedDate { get; set; }
        public bool isVideo { get; set; }
        public int TypeID { get; set; }
        public List<string> Links { get; set; }

    }

    public class UpdateHighlightDto : HighlightDto
    {
        [Required]
        public int Id { get; set; }
    }
    public class GetDate
    {
        public string dateNow { set; get; }
        public string ClientDate { set; get; }

    }
    public class GetNameDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }


}
