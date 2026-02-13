using ApplicationConnectSql.Validation;
using System.ComponentModel.DataAnnotations;

namespace ApplicationConnectSql.DTOs
{
    public class StudentQueryDto
    {
        public string? Search { get; set;  }
        //[Range(1,150,ErrorMessage ="MinAge must be greater than 0")]
        //[MinLessThanMax(nameof(MaxAge))]
        public int? MinAge { get; set;  }

        //[Range(1,150,ErrorMessage = "MaxAge must be bettwwen 1-150")]
        public int? MaxAge { get; set; }

        //[RegularExpression("(?i)^(Id|Name|Age)$",ErrorMessage ="Sort by must be Id, Name, Age")]
        //[ValidSortBy("Id","Name","Age")]
        public string? SortBy { get; set; } = "Id";
        public bool Desc { get; set; } = false;

        //[Range(1,int.MaxValue,ErrorMessage ="PageNumber must be >=1")]
        public int PageNumber { get; set; } = 1;
        //[Range(1,100,ErrorMessage ="Page size must be bet 1-100")]
        public int PageSize { get; set; } = 10;
    }
}
