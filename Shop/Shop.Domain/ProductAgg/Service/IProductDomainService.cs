using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.ProductAgg.Service
{
    public interface IProductDomainService
    {
        bool SlugIsExist(string slug);
    }
}
