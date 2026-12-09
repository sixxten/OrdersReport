using System.Collections.Generic;
using OrdersReport.Application.Domain;
using OrdersReport.Application.Exceptions;

namespace OrdersReport.Application;

public class ReportService
{
    private readonly IOrderRepository _orderRepository;

    public ReportService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public ClientReport GetClientReport(long clientId)
    {
        List<Order> allOrders = _orderRepository.GetAllOrders();

        List<Order> clientOrders = new List<Order>();

        foreach (Order order in allOrders)
        {
            if (order.ClientId == clientId)
            {
                clientOrders.Add(order);
            }
        }

        if (clientOrders.Count == 0)
        {
            throw new ClientNotFoundException(clientId);
        }

        float ordersSum = 0;

        Dictionary<string, int> itemQuantities =
            new Dictionary<string, int>();

        foreach (Order order in clientOrders)
        {
            ordersSum += order.ItemQuantity * order.ItemPrice;

            if (itemQuantities.ContainsKey(order.ItemName))
            {
                itemQuantities[order.ItemName] += order.ItemQuantity;
            }
            else
            {
                itemQuantities.Add(order.ItemName, order.ItemQuantity);
            }
        }

        string favoriteItemName = string.Empty;
        int maxQuantity = 0;

        foreach (KeyValuePair<string, int> item in itemQuantities)
        {
            if (item.Value > maxQuantity)
            {
                maxQuantity = item.Value;
                favoriteItemName = item.Key;
            }
        }

        ClientReport report = new ClientReport
        {
            ClientId = clientId,
            OrdersSum = ordersSum,
            FavoriteItemName = favoriteItemName
        };

        return report;
    }
}
