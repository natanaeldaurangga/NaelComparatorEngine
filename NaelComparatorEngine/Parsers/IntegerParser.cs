using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NaelComparatorEngine.Exceptions;

namespace NaelComparatorEngine.Parsers
{
    public class IntegerParser : IStringValueParser<int>
    {
        public ScalarType ScalarType => ScalarType.Integer;

        public int Get(string value)
        {
            if (!int.TryParse(value, out int result)) throw new NceFailedStringParsingException(ScalarType, value);
            return result;
        }
    }
}