using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using OrdersReport.Application;
using OrdersReport.Infrastructure;

ServiceCollection services = new ServiceCollection();

services.AddTransient<IOrderRepository, CsvOrderRepository>();
services.AddTransient<ReportService>();

using ServiceProvider serviceProvider = services.BuildServiceProvider();

ReportService reportService =
    serviceProvider.GetRequiredService<ReportService>();

var report = reportService.GetClientReport(1010);

Console.WriteLine("client_id\torders_sum\tfavorite_item_name");

Console.WriteLine(
    $"{report.ClientId}\t" +
    $"{report.OrdersSum.ToString("F2", CultureInfo.InvariantCulture)}\t" +
    $"{report.FavoriteItemName}"
);
