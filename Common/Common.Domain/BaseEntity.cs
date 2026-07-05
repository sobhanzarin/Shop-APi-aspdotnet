using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Domain
{
    public class BaseEntity
    {
        public long Id { get; private set; }
        public DateTime CreationData { get; }

        public BaseEntity()
        {
            CreationData = DateTime.Now;
        }
    }
}
