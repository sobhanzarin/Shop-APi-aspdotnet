using Common.Domain;

namespace Shop.Domain.SellerAgg
{
    // موجودی فروشنده 
    public class SellerInventory : BaseEntity
    {
        public SellerInventory()
        {}
        public SellerInventory(long productId, int count, int price)
        {
            ProductId = productId;
            Count = count;
            Price = price;
        }

        public long SellerId { get; set; }
        public long ProductId { get; set; }
        public int Count { get; set; }
        public int Price { get; set; }

    }
}
