using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Domain.Exceptions
{
    public class SlugDuplicateException : BaseDomainException
    {
        public SlugDuplicateException() : base("slug تکراری است")
        {

        }
        public SlugDuplicateException(string message)
            : base(message)
        {

        }
    }
}
