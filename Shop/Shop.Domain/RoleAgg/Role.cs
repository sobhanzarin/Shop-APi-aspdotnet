using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.RoleAgg
{
    public class Role : AggregateRoot
    {
        public string Name { get; set; }
        public List<RolePermission> Permissions { get; set; }
        public Role()
        {}
        public Role(string name)
        {
            NullOrEmptyDomainDataException.CheckString(name, nameof(name));
            Name = name;
            Permissions = new List<RolePermission>();
        }

        public Role(string name, List<RolePermission> permissions)
        {
            NullOrEmptyDomainDataException.CheckString(name, nameof(name));
            Name = name;
            Permissions = permissions;
        }

        /// <summary>
        /// متد های Role
        /// </summary>
        /// <param name="name"></param>
        public void Edit(string name)
        {
            NullOrEmptyDomainDataException.CheckString(name, nameof(name));
            Name = name;
        }
        public void SetPermission(List<RolePermission> permissions)
        {
            Permissions = permissions;
        }
    }
}
