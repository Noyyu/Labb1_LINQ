using System;
using System.Collections.Generic;
using System.Text;

namespace Labb1_LINQ.DTOs
{
    public record CustomerOrderDto(DateTime OrderDate, string OrderStatus, List<string> Items, decimal OrderValue, string CustomerName, string CustomerPhoneNumber);
}
