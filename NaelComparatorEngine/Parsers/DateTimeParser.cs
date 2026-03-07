using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using NaelComparatorEngine.Exceptions;

namespace NaelComparatorEngine.Parsers
{
    public class DateTimeParser : IStringValueParser<DateTime>
    {
        public ScalarType ScalarType => ScalarType.DateTime;

        private string? format;

        public void SetFormat(string dateFormat)
        {
            format = dateFormat;
        }

        public DateTime Get(string value)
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
    }
}