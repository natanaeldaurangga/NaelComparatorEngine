using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NaelComparatorEngine.Parsers;

public interface IStringValueParser<TOut>
{
    ScalarType ScalarType { get; }

    TOut Get(string value);
}