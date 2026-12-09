using System.Collections.Generic;
using System.Globalization;
using System.IO;
using OrdersReport.Application.Domain;

namespace OrdersReport.Infrastructure;

public class FileReportWriter
{
    public string Write(List<ClientReport> reports)
    {
        List<string> lines = new List<string>();

        lines.Add("client_id\torders_sum\tfavorite_item_name");

        foreach (ClientReport report in reports)
        {
            lines.Add(
                $"{report.ClientId}\t" +
                $"{report.OrdersSum.ToString("F2", CultureInfo.InvariantCulture)}\t" +
                $"{report.FavoriteItemName}"
            );
        }

        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "report.txt"
        );

        int number = 1;

        while (File.Exists(filePath))
        {
            filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                $"report_{number}.txt"
            );

            number++;
        }

        File.WriteAllLines(filePath, lines);

        return filePath;
    }
}
