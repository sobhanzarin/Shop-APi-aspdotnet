using System;

namespace Shop.Domain.OrderAgg
{
    public class OrderItem
    {
        public OrderItem(long inventoryId, int count, int price)
        {
            PriceGuard(price);
            CountGuard(count);

            InventoryId = inventoryId;
            Count = count;
            Price = price;
        }

        public long OrderId { get; internal set; }
        public long InventoryId { get; private set; }
        public int Count { get; private set; }
        public int Price { get; private set; }
        public int TotalPrice => Price * Count;

        public void ChangeCount(int count)
        {
            CountGuard(count);
            Count = count;
        }
        public void SetPrice(int price)
        {
            PriceGuard(price);
            Price = price;
        }

        // متد guard مبلغ
        public void PriceGuard(int price)
        {
            if (price < 1)
                throw new InvalidDataException("مبلغ کالا نا معتبر است.");
        }
        public void CountGuard(int count)
        {
            if (count < 1) throw new InvalidDataException();
        }
    }
}
