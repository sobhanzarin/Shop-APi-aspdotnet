using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Domain.Exceptions
{
    public class NullOrEmptyDomainDataException : BaseDomainException
    {
        public NullOrEmptyDomainDataException()
        {
            
        }
        public NullOrEmptyDomainDataException(string message) 
            : base(message) 
        {
            
        }

        // متد چک کردن خالی یا null بودن یک string
        public static void CheckString(string value, string nameOfField)
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new NullOrEmptyDomainDataException($"{nameOfField} is null or empty");
        }
    }
}
