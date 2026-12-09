using System.Collections.Generic;
using OrdersReport.Application.Domain;

namespace OrdersReport.Application;

public interface IOrderRepository
{
    List<Order> GetAllOrders();
}
