using Common.Domain;
using Shop.Domain.OrderAgg.Enums;
using Shop.Domain.OrderAgg.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.OrderAgg
{
    public class Order : AggregateRoot
    {
        private Order()
        { }
        public Order(long userId)
        {
            UserId = userId;
            Status = OrderStatusType.Pending;
            Items = new List<OrderItem>();
        }

        public long UserId { get; private set; }
        public OrderStatusType Status { get; private set; }
        public OrderDiscount? Discount { get; private set; }
        public OrderAddress? Address { get; private set; }
        public List<OrderItem>  Items { get; private set; }
        public int TotalPrice => Items.Sum(s => s.TotalPrice);
        public int ItemCount => Items.Count;

        // متد اضافه کردن ایتم های Order
        public void AddItem(OrderItem orderItem)
        {
            Items.Add(orderItem);
        }
        // 
        
    }
}
