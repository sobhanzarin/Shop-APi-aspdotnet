using Shop.Domain.RoleAgg.Enums;

namespace Shop.Domain.RoleAgg
{
    public class RolePermission
    {
        public long RoleId { get; set; }
        public Permission Permission { get; set; }
    }
}
