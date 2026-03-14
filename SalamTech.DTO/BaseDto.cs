using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO
{
    //public abstract class BaseDto : IDto
    //{
    //    [APIExcludeFromResponse]
    //    public IResponseDto Response { get; set; } = new ResponseDto();
    //}

    //internal class ResponseDto : IResponseDto
    //{
    //    public bool Success { get; set; } = true;

    //    public string Message { get; set; }
    //    public int StatusCode { get; set; } = 200;
    //}

    //public interface IResponseDto
    //{
    //    bool Success { get; set; }

    //    string Message { get; set; }

    //    int StatusCode { get; set; }
    //}

    public class OperationStatues
    {
        public bool Statues { get; set; }
        public DateTime? AnswerDate { get; set; }
    }
}
