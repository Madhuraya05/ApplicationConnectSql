using System.ComponentModel.DataAnnotations;

namespace ApplicationConnectSql.Validation
{
    public class ValidSortByAttribute : ValidationAttribute
    {
        private readonly string[] allowedValues;

        public ValidSortByAttribute(params string[] allowedValues)
        {
            this.allowedValues = allowedValues;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var input = value.ToString();
            if (allowedValues.Any(v => string.Equals(v, input, StringComparison.OrdinalIgnoreCase)))
            {
                return ValidationResult.Success;
            }
            return new ValidationResult($"SortBy must be one of: {string.Join(", ", allowedValues)}");
        }
    }
}
