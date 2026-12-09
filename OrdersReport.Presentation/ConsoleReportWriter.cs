using System;
using System.Collections.Generic;
using System.Globalization;
using OrdersReport.Application.Domain;

namespace OrdersReport.Presentation;

public class ConsoleReportWriter
{
    public void Write(List<ClientReport> reports)
    {
        Console.WriteLine("client_id\torders_sum\tfavorite_item_name");

        foreach (ClientReport report in reports)
        {
            Console.WriteLine(
                $"{report.ClientId}\t" +
                $"{report.OrdersSum.ToString("F2", CultureInfo.InvariantCulture)}\t" +
                $"{report.FavoriteItemName}"
            );
        }
    }

    public void WriteError(string message)
    {
        Console.WriteLine(message);
    }
}
