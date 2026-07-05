using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Domain.Exceptions
{
    public class DomainStateException : BaseDomainException
    {
        public DomainStateException() { }
        public DomainStateException(string message) : base(message) { }
    }
}
