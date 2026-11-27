using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public interface ICsvExportService
{
    Task ExportShipmentsAsync(string filePath, IEnumerable<Shipment> shipments);
}

public class CsvExportService : ICsvExportService
{
    public async Task ExportShipmentsAsync(string filePath, IEnumerable<Shipment> shipments)
    {
        var sb = new StringBuilder();
        sb.AppendLine("TrackingNumber,Origin,Destination,Status,LastUpdatedUtc");

        foreach (var s in shipments)
        {
            var line = string.Join(",",
                EscapeCsv(s.TrackingNumber),
                EscapeCsv(s.Origin),
                EscapeCsv(s.Destination),
                EscapeCsv(s.Status),
                EscapeCsv(s.LastUpdatedUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"))
            );
            sb.AppendLine(line);
        }

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        bool mustQuote = value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
        if (mustQuote)
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}