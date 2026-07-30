using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.LTPLayer.PropertyContext
{
    internal class PropertyContextValidator
    {
        private PropertyContextReaderWriter _propertyContext;

        public PropertyContextValidator(PropertyContextReaderWriter propertyContext):this(propertyContext,new ValidationResults())
        {
            
        }

        public PropertyContextValidator(PropertyContextReaderWriter propertyContext,ValidationResults validationResults)
        {
            _propertyContext = propertyContext;
            ValidationResults = validationResults;
            Prevalidate = true;
        }

        public bool Prevalidate { get; set; }

        public ValidationResults ValidationResults { get; private set; }
    }
}
