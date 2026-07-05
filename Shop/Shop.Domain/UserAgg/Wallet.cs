using Common.Domain;
using Shop.Domain.UserAgg.Enums;

namespace Shop.Domain.UserAgg
{
    public class Wallet : BaseEntity
    {
        public Wallet(int price, string description, bool isFinaly, DateTime? finalyDate, WalletType type)
        {
            if (Price < 50000)
                throw new InvalidDataException();
            Price = price;
            Description = description;
            IsFinaly = isFinaly;
            FinalyDate = finalyDate;
            Type = type;
        }

        public long UserId { get; internal set; }
        public int Price { get; private set; }
        public string Description { get; private set; }
        public bool IsFinaly { get; private set; }
        public DateTime? FinalyDate { get; private set; }
        public WalletType Type { get; private set; }

        //
        public void Finaly(string refCode)
        {
            IsFinaly = true;
            FinalyDate = DateTime.Now;
            Description += $"کد پیگیری : {refCode}";
        }
        public void Finaly()
        {
            IsFinaly = true;
            FinalyDate = DateTime.Now;
        }
    }
}
