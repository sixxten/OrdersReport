using System.Collections.Generic;
using System.Globalization;
using System.IO;
using OrdersReport.Application;
using OrdersReport.Application.Domain;

namespace OrdersReport.Infrastructure;

public class CsvOrderRepository : IOrderRepository
{
    public List<Order> GetAllOrders()
    {
        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "orders_log.csv"
        );

        string[] lines = File.ReadAllLines(filePath);

        List<Order> orders = new List<Order>();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            Order order = new Order
            {
                ClientId = long.Parse(values[0]),
                OrderId = long.Parse(values[1]),
                ItemName = values[2],
                ItemQuantity = int.Parse(values[3]),
                ItemPrice = float.Parse(
                    values[4],
                    CultureInfo.InvariantCulture
                )
            };

            orders.Add(order);
        }

        return orders;
    }
}
