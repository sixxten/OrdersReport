using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using OrdersReport.Application;
using OrdersReport.Application.Domain;
using OrdersReport.Application.Exceptions;
using OrdersReport.Infrastructure;
using OrdersReport.Presentation;

if (args.Length < 2)
{
    Console.WriteLine("Укажите режим работы и ID клиента.");
    return;
}

string mode = args[0].ToLowerInvariant();

if (mode != "console" && mode != "file")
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
services.AddTransient<ConsoleReportWriter>();
services.AddTransient<FileReportWriter>();

using ServiceProvider serviceProvider = services.BuildServiceProvider();

ReportService reportService =
    serviceProvider.GetRequiredService<ReportService>();

ConsoleReportWriter consoleReportWriter =
    serviceProvider.GetRequiredService<ConsoleReportWriter>();

List<ClientReport> reports = new List<ClientReport>();
List<string> errors = new List<string>();

foreach (long clientId in clientIds)
{
    try
    {
        ClientReport report = reportService.GetClientReport(clientId);
        reports.Add(report);
    }
    catch (ClientNotFoundException exception)
    {
        errors.Add(exception.Message);
    }
}

if (mode == "console")
{
    consoleReportWriter.Write(reports);
}
else
{
    if (reports.Count > 0)
    {
        FileReportWriter fileReportWriter =
            serviceProvider.GetRequiredService<FileReportWriter>();

        string filePath = fileReportWriter.Write(reports);

        Console.WriteLine($"Отчет сохранен: {filePath}");
    }
}

foreach (string error in errors)
{
    consoleReportWriter.WriteError(error);
}
