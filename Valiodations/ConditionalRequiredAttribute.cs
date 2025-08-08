using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Performance_Management.Valiodations
{
    public class ConditionalRequiredAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string _dependentProperty;
        private readonly object _targetValue;

        public ConditionalRequiredAttribute(string dependentProperty, object targetValue)
        {
            _dependentProperty = dependentProperty;
            _targetValue = targetValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var dependentPropertyInfo = validationContext.ObjectType.GetProperty(_dependentProperty);
            if (dependentPropertyInfo == null)
            {
                return new ValidationResult($"Property {_dependentProperty} not found");
            }

            var dependentValue = dependentPropertyInfo.GetValue(validationContext.ObjectInstance);

            // If the dependent property matches the target value, then this field is required
            if (Equals(dependentValue, _targetValue))
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} is required");
                }
            }

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.Add("data-val", "true");
            context.Attributes.Add("data-val-conditionalrequired", ErrorMessage ?? $"{context.ModelMetadata.DisplayName} is required");
            context.Attributes.Add("data-val-conditionalrequired-dependentproperty", _dependentProperty);
            context.Attributes.Add("data-val-conditionalrequired-targetvalue", _targetValue?.ToString() ?? "");
        }
    }
}
