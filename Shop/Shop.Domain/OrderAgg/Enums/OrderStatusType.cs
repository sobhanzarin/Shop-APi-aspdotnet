using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.OrderAgg.Enums
{
    public enum OrderStatusType
    {
        Pending = 0, // در انتظار پرداخت
        Proccessing = 1, // در حال پردازش
        Completed = 2, // تکمیل شده
        Canceled = 3, // کنسل شده
        Refunded = 4, // مبلغ به مشتری برگشته 
        Failed = 5, // پرداخت ناموفق بوده

    }
}
