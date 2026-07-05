using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.ProductAgg
{
    public class ProductImage : BaseEntity
    {
        public ProductImage(string imageName, int sequesnce)
        {
            NullOrEmptyDomainDataException.CheckString(imageName, nameof(imageName));
            ImageName = imageName;
            Sequesnce = sequesnce;
        }

        public long ProductId { get; internal set; }
        public string ImageName { get; private set; }
        public int Sequesnce { get; private set; }
    }
}
