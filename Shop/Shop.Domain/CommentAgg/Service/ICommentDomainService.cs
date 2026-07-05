using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.CommentAgg.Service
{
    public interface ICommentDomainService
    {
        bool UserExists(long userId);
        bool ProductExists(long productId);
    }
}
