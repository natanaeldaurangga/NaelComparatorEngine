using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using NaelComparatorEngine.Exceptions;

namespace NaelComparatorEngine.Parsers
{
    public class TimeParser : IStringValueParser<TimeOnly>
    {
        public ScalarType ScalarType => ScalarType.Time;

        private string? format;

        public void SetFormat(string dateFormat)
        {
            format = dateFormat;
        }

        public TimeOnly Get(string value)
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
}