namespace Abstractions.Interfaces;

public interface IBusinessValidation
{
    void ValidateIfEqual(object object1, object object2, string message);

    void ValidateIfDifferent(object object1, object object2, string message);

    void ValidateIfDifferent(string pattern, string value, string message);

    void ValidateLength(string value, int maximum, string message);

    void ValidateLength(string value, int minimum, int maximum, string message);

    void ValidateIfEmpty(string value, string message);

    void ValidateIfNull<T>(T? object1, string message);

    void ValidateMinMax(double value, double minimum, double maximum, string message);

    void ValidateMinMax(float value, float minimum, float maximum, string message);

    void ValidateMinMax(int value, int minimum, int maximum, string message);

    void ValidateMinMax(long value, long minimum, long maximum, string message);

    void ValidateMinMax(decimal value, decimal minimum, decimal maximum, string message);

    void ValidateIfLessThan(long value, long minimum, string message);

    void ValidateIfLessThan(double value, double minimum, string message);

    void ValidateIfLessThan(decimal value, decimal minimum, string message);

    void ValidateIfLessThan(int value, int minimum, string message);

    void ValidateIfLessThan(DateTime value, DateTime minimum, string message);

    void ValidateIfFalse(bool boolValue, string message);

    void ValidateIfTrue(bool boolValue, string message);

}
