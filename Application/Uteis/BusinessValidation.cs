using Abstractions.Interfaces;


namespace Application.Uteis
{
    public class BusinessValidation : IBusinessValidation
    {
        private readonly IServiceProvider _serviceProvider;
        public BusinessValidation(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public void ValidateIfEqual(object object1, object object2, string message)
        {
            if (object1.Equals(object2))
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfDifferent(object object1, object object2, string message)
        {
            if (!object1.Equals(object2))
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfDifferent(string pattern, string value, string message)
        {
            if (!pattern.Equals(value))
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateLength(string value, int maximum, string message)
        {
            if (value.Trim().Length > maximum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateLength(string value, int minimum, int maximum, string message)
        {
            int length = value.Trim().Length;
            if (length < minimum || length > maximum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfEmpty(string value, string message)
        {
            if (value == null || value.Trim().Length == 0)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfNull<T>(T? object1, string message)
        {
            if (object1 == null)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateMinMax(double value, double minimum, double maximum, string message)
        {
            if (value < minimum || value > maximum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateMinMax(float value, float minimum, float maximum, string message)
        {
            if (value < minimum || value > maximum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateMinMax(int value, int minimum, int maximum, string message)
        {
            if (value < minimum || value > maximum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateMinMax(long value, long minimum, long maximum, string message)
        {
            if (value < minimum || value > maximum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateMinMax(decimal value, decimal minimum, decimal maximum, string message)
        {
            if (value < minimum || value > maximum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfLessThan(long value, long minimum, string message)
        {
            if (value < minimum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfLessThan(double value, double minimum, string message)
        {
            if (value < minimum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfLessThan(decimal value, decimal minimum, string message)
        {
            if (value < minimum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfLessThan(int value, int minimum, string message)
        {
            if (value < minimum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfLessThan(DateTime value, DateTime minimum, string message)
        {
            if (value < minimum)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfFalse(bool boolValue, string message)
        {
            if (!boolValue)
            {
                throw new ApplicationException(message);
            }
        }

        public void ValidateIfTrue(bool boolValue, string message)
        {
            if (boolValue)
            {
                throw new ApplicationException(message);
            }
        }
    }
}
