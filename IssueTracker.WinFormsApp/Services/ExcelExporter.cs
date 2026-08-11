using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace IssueTracker.WinFormsApp.Services
{
    public static class ExcelExporter
    {
        public static void ExportToCsv(List<IssueViewModel> issues, string filePath)
        {
            var sb = new StringBuilder();
            
            // Header
            sb.AppendLine("Issue ID,Title,Status,Priority,Issue Type,Department,Owner,Created Date,Description");

            foreach (var issue in issues)
            {
                var line = $"{EscapeCsv(issue.IssueId.ToString())}," +
                           $"{EscapeCsv(issue.Title)}," +
                           $"{EscapeCsv(issue.StatusName)}," +
                           $"{EscapeCsv(issue.PriorityName)}," +
                           $"{EscapeCsv(issue.IssueTypeName)}," +
                           $"{EscapeCsv(issue.DepartmentName)}," +
                           $"{EscapeCsv(issue.IssueOwner ?? "")}," +
                           $"{EscapeCsv(issue.CreatedDate.ToString("yyyy-MM-dd HH:mm"))}," +
                           $"{EscapeCsv(issue.Description ?? "")}";
                sb.AppendLine(line);
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string EscapeCsv(string text)
        {
            if (string.IsNullOrEmpty(text)) return "\"\"";
            if (text.Contains(",") || text.Contains("\"") || text.Contains("\n") || text.Contains("\r"))
            {
                return $"\"{text.Replace("\"", "\"\"")}\"";
            }
            return text;
        }
    }
}
