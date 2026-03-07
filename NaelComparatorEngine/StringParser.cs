using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using NaelComparatorEngine.Exceptions;

namespace NaelComparatorEngine;
public static class StringParser
{

    public static int ToInt(string value)
    {
        if (!int.TryParse(value, out int result)) throw new NceFailedStringParsingException(ScalarType.Integer, value);
        return result;
    }

    public static int[] ToIntArray(string[] values)
    {
        int[] result = new int[values.Length];
        for(int i = 0 ; i < values.Length ; i++)
        {
            result[i] = ToInt(values[i]);
        }
        
        return result;
    }

    public static decimal ToDecimal(string value)
    {
        if (!decimal.TryParse(value, out decimal result)) throw new NceFailedStringParsingException(ScalarType.Decimal, value);
        return result;
    }

    public static decimal[] ToDecimalArray(string[] values)
    {
        var result = new decimal[values.Length];
        for(int i = 0 ; i < values.Length ; i++)
        {
            result[i] = ToDecimal(values[i]);
        }

        return result;
    }

    public static bool ToBoolean(string value)
    {
        if (!bool.TryParse(value, out bool result)) throw new NceFailedStringParsingException(ScalarType.Boolean, value);
        return result;
    }

    public static DateTime ToDateTime(string value, string? format = null)
    {
        string formatInUse;
        if (format is not null)
        {
            formatInUse = format;
        }
        else
        {
            formatInUse = "yyyy-MM-dd HH:mm:ss";
        }

        bool success = DateTime.TryParseExact(
            value,
            formatInUse,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime result
        );

        if (!success) throw new NceFailedStringParsingException(ScalarType.DateTime, value);
        return result;
    }

    public static TimeOnly ToTime(string value, string? format = null)
    {
        string formatInUse;
        if (format is not null)
        {
            formatInUse = format;
        }
        else
        {
            formatInUse = "HH:mm";
        }

        bool success = TimeOnly.TryParseExact(
            value,
            formatInUse,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out TimeOnly result
        );

        if (!success) throw new NceFailedStringParsingException(ScalarType.Time, value);
        return result;
    }


}