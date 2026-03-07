using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NaelComparatorEngine.Exceptions;

namespace NaelComparatorEngine.Parsers
{
    public class DecimalParser : IStringValueParser<decimal>
    {
        public ScalarType ScalarType => ScalarType.Decimal;

        public decimal Get(string value)
        {
            if (!decimal.TryParse(value, out decimal result)) throw new NceFailedStringParsingException(ScalarType, value);
            return result;
        }
    }
}