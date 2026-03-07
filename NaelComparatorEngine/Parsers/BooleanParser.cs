using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NaelComparatorEngine.Exceptions;

namespace NaelComparatorEngine.Parsers
{
    public class BooleanParser : IStringValueParser<bool>
    {
        public ScalarType ScalarType => ScalarType.Boolean;

        public bool Get(string value)
        {
            if (!bool.TryParse(value, out bool result)) throw new NceFailedStringParsingException(ScalarType, value);
            return result;
        }
    }
}