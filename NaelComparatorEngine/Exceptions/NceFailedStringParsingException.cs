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

        public static string GenerateDefaultMessage(ScalarType scalarType, string valueString)
        {
            return $"Failed to parse string value '{valueString}' to scalar type '{scalarType}'.";
        }

        public NceFailedStringParsingException(
            ScalarType targetValueType, 
            string stringToParse) : base(GenerateDefaultMessage(targetValueType, stringToParse))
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