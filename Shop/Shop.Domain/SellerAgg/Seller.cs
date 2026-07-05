using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.SellerAgg.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.SellerAgg
{
    // فروشنده
    public class Seller : AggregateRoot
    {
        public long UserId { get; private set; }
        public string ShopName { get; private set; }
        public string NationalCode { get; private set; }
        public SellerStatus Status { get; private set; }
        public DateTime? LastUpdate { get; internal set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<SellerInventory> _inventories = new List<SellerInventory>();
        public IReadOnlyList<SellerInventory> Inventories => _inventories.AsReadOnly();

        public Seller()
        { }
        public Seller(long userId, string shopName, string nationalCode)
        {
            Guard(shopName, nationalCode);
            UserId = userId;
            ShopName = shopName;
            NationalCode = nationalCode;
            CreatedAt = DateTime.Now;
        }


        public void ChangeStatus(SellerStatus status)
        {
            Status = status; 
            LastUpdate = DateTime.Now;
        }
        public void Edit(string shopName, string nationalCode)
        {
            Guard(shopName, nationalCode);
            ShopName = shopName;
            NationalCode = nationalCode;
        }
        public void AddInventory(SellerInventory inventory)
        {
            if (inventory == null)
                throw new ArgumentNullException(nameof(inventory));

            if (_inventories.Any(x => x.ProductId == inventory.ProductId))
                throw new InvalidDomainDataException("این محصول از قبل ثبت شده است");

            _inventories.Add(inventory);
            LastUpdate = DateTime.Now;
        }
        public void EditInventory(SellerInventory inventory)
        {
            var existInventory = Inventories.FirstOrDefault(x => x.Id == inventory.Id);

            _inventories.Add(inventory);
        }
        public void RemoveInventory(long inventoryId)
        {
            var inventory = _inventories.FirstOrDefault(x => x.Id == inventoryId);
            if (inventory == null)
                throw new InvalidDomainDataException("موجودی یافت نشد.");

            _inventories.Remove(inventory);
            LastUpdate = DateTime.Now;
        }

        public void UpdateInventoryCount(long inventoryId, int newCount)
        {
            var inventory = _inventories.FirstOrDefault(x => x.Id == inventoryId);
            if (inventory == null)
                throw new InvalidDomainDataException("موجودی یافت نشد.");

        }

        public void Guard(string shopName, string nationalCode)
        {
            NullOrEmptyDomainDataException.CheckString(shopName, nameof(shopName));
            NullOrEmptyDomainDataException.CheckString(nationalCode, nameof(nationalCode));
            if (IranianNationalCodeChecker.IisValid(nationalCode) == false)
                throw new InvalidDomainDataException("کد ملی نامعتبر است");
        }
    }
}
