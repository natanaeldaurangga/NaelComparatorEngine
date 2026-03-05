

namespace NaelComparatorEngine.Exceptions;


public class NotMatchTypeToComparatorException : Exception
{

    public Comparator Comparator { get; }

    public ScalarType ScalarType { get; }
    
    public NotMatchTypeToComparatorException(Comparator comparator, ScalarType scalarType) : base()
    {
        Comparator = comparator;
        ScalarType = scalarType;
    }

    public NotMatchTypeToComparatorException(Comparator comparator, ScalarType scalarType, string? message) : base(message)
    {
        Comparator = comparator;
        ScalarType = scalarType;
    }

    public NotMatchTypeToComparatorException(Comparator comparator, ScalarType scalarType, string? message, Exception? innerException) : base(message, innerException)
    {
        Comparator = comparator;
        ScalarType = scalarType;
    }

}