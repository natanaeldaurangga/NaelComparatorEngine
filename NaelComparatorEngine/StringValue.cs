

using System.Linq.Expressions;

namespace NaelComparatorEngine;

public class StringValue
{
    
    public string? Value { get; }

    public ValueStructure ValueStructure { get; }

    public ScalarType ScalarType { get; }

    public StringValue(string? value, ValueStructure valueStructure, ScalarType scalarType)
    {
        Value = value;
        ValueStructure = valueStructure;
        ScalarType = scalarType;
    }
    
    public string[] GetAsArray()
    {
        var values = Value?.Split(",");
        if (values is null) return [];
        return values;
    }

}
