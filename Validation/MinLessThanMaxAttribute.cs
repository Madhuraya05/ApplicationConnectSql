using System.ComponentModel.DataAnnotations;

namespace ApplicationConnectSql.Validation
{
    public class MinLessThanMaxAttribute: ValidationAttribute
    {
        private readonly string maxPropertyName;

        public MinLessThanMaxAttribute(string maxPropertyName)
        {
            this.maxPropertyName = maxPropertyName;
        }

        protected override ValidationResult? IsValid(object? value,ValidationContext context)
        {
            var minValue = value as int?;
            var maxProperty= context.ObjectType
                .GetProperty(maxPropertyName);

            if (maxProperty == null)
            {
                return ValidationResult.Success;
            }

            var maxValue = maxProperty.GetValue(context.ObjectInstance) as int?;

            if (minValue.HasValue && maxValue.HasValue && minValue > maxValue)
            {
                return new ValidationResult("Minvalue is greater than max age");
            }

            return ValidationResult.Success;
        }
    }
}
