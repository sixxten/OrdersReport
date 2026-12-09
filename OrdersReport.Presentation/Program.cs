
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using OrdersReport.Application;
using OrdersReport.Application.Exceptions;
using OrdersReport.Infrastructure;

if (args.Length < 2)
{
    Console.WriteLine("Укажите режим работы и ID клиента.");
    return;
}

string mode = args[0].ToLowerInvariant();

if (mode != "console")
{
    Console.WriteLine("Неверный режим работы.");
    return;
}

List<long> clientIds = new List<long>();

for (int i = 1; i < args.Length; i++)
{
    if (long.TryParse(args[i], out long clientId))
    {
        clientIds.Add(clientId);
    }
    else
    {
        Console.WriteLine($"Неверный ID клиента: {args[i]}");
        return;
    }
}

ServiceCollection services = new ServiceCollection();

services.AddTransient<IOrderRepository, CsvOrderRepository>();
services.AddTransient<ReportService>();

using ServiceProvider serviceProvider = services.BuildServiceProvider();

ReportService reportService =
    serviceProvider.GetRequiredService<ReportService>();

Console.WriteLine("client_id\torders_sum\tfavorite_item_name");

foreach (long clientId in clientIds)
{
    try
    {
        var report = reportService.GetClientReport(clientId);

        Console.WriteLine(
            $"{report.ClientId}\t" +
            $"{report.OrdersSum.ToString("F2", CultureInfo.InvariantCulture)}\t" +
            $"{report.FavoriteItemName}"
        );
    }
    catch (ClientNotFoundException exception)
    {
        Console.WriteLine(exception.Message);
    }
}
