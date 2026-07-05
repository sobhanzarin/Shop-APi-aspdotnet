using Common.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.UserAgg
{
    public class UserRole : BaseEntity
    {
        public long UserId { get; internal set; }
        public long RoleId { get; private set; }
    }
}
