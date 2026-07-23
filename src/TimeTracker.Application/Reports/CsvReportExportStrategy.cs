using System.Text;
using TimeTracker.Application.Contracts;

namespace TimeTracker.Application.Reports;

public sealed class CsvReportExportStrategy : IReportExportStrategy
{
    public string ContentType => "text/csv; charset=utf-8";

    public string Export(ReportDocument document)
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(',', document.Columns.Select(Escape)));

        foreach (var row in document.Rows)
        {
            builder.AppendLine(string.Join(',', document.Columns.Select(column => Escape(row.Values.GetValueOrDefault(column, string.Empty)))));
        }

        return builder.ToString();
    }

    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
