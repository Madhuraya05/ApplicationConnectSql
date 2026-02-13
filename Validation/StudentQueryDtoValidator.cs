using ApplicationConnectSql.DTOs;
using FluentValidation;

namespace ApplicationConnectSql.Validation
{
    public class StudentQueryDtoValidator: AbstractValidator<StudentQueryDto>
    {
        public StudentQueryDtoValidator() 
        {
            RuleFor(x => x.MaxAge)
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(150)
                .When(x => x.MaxAge.HasValue)
                .WithErrorCode("MAX_AGE_RANGE")
                .WithMessage("Maxage between 1 to 150");

            RuleFor(x => x.MinAge)
                .LessThanOrEqualTo(x => x.MaxAge)
                .When(x => x.MinAge.HasValue && x.MaxAge.HasValue)
                .WithErrorCode("MIN_GREATER_THAN_MAX")
                .WithMessage("MinAge cannot be greater than MaxAge");

            RuleFor(x => x.SortBy)
                .Must(x => new[] { "id", "name", "age" }
                .Contains(x!.ToLower()))
                .WithErrorCode("INVALID_SORT")
                .WithMessage("SortBy must be Id, Name, or Age");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(100)
                .WithErrorCode("PAGE_SIZE")
                .WithMessage("Page size bet 1-100");

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithErrorCode("PAGE_NUMBER")
                .WithMessage("Page number from 1");

        }
    }
}
