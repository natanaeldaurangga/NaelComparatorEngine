using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NaelComparatorEngine.Exceptions
{
    public class NceFailedStringParsingException : Exception
    {
        public ScalarType TargetValueType {get;}

        public string StringToParse { get; }

        public NceFailedStringParsingException(
            ScalarType targetValueType, 
            string stringToParse) : base()
        {
            TargetValueType = targetValueType;
            StringToParse = stringToParse;
        }

        public NceFailedStringParsingException(
            ScalarType targetValueType, 
            string stringToParse,
            string? message) : base(message)
        {
            TargetValueType = targetValueType;
            StringToParse = stringToParse;
        }

        public NceFailedStringParsingException(
            ScalarType targetValueType, 
            string stringToParse,
            string? message,
            Exception? innerException) : base(message, innerException)
        {
            TargetValueType = targetValueType;
            StringToParse = stringToParse;
        }
    }
}