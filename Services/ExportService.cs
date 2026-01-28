using JournalApp.Models;
using System.Text;
using JEntry = JournalApp.Models.Entry;

namespace JournalApp.Services
{
    /// <summary>
    /// Service for exporting journal entries to PDF
    /// Note: For full PDF generation, consider using libraries like QuestPDF or iTextSharp
    /// This implementation provides the foundation and HTML export as an alternative
    /// </summary>
    public class ExportService
    {
        private readonly DatabaseService _databaseService;

        public ExportService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// Export entries to HTML format (which can be printed to PDF)
        /// </summary>
        public async Task<string> ExportToHtmlAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            var entries = await _databaseService.GetEntriesByDateRangeAsync(startDate, endDate);
            
            var html = GenerateHtml(entries, startDate, endDate);
            
            await File.WriteAllTextAsync(filePath, html);
            
            return filePath;
        }

        /// <summary>
        /// Export entries to Markdown format
        /// </summary>
        public async Task<string> ExportToMarkdownAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            var entries = await _databaseService.GetEntriesByDateRangeAsync(startDate, endDate);
            
            var markdown = GenerateMarkdown(entries, startDate, endDate);
            
            await File.WriteAllTextAsync(filePath, markdown);
            
            return filePath;
        }

        /// <summary>
        /// Export entries to plain text format
        /// </summary>
        public async Task<string> ExportToTextAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            var entries = await _databaseService.GetEntriesByDateRangeAsync(startDate, endDate);
            
            var text = GenerateText(entries, startDate, endDate);
            
            await File.WriteAllTextAsync(filePath, text);
            
            return filePath;
        }

        /// <summary>
        /// Generate HTML content for export
        /// </summary>
        private string GenerateHtml(List<JEntry> entries, DateTime startDate, DateTime endDate)
        {
            var sb = new StringBuilder();
            
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("    <meta charset='UTF-8'>");
            sb.AppendLine("    <title>Journal Export</title>");
            sb.AppendLine("    <style>");
            sb.AppendLine("        body { font-family: 'Segoe UI', Arial, sans-serif; margin: 40px; line-height: 1.6; }");
            sb.AppendLine("        .header { text-align: center; margin-bottom: 40px; border-bottom: 2px solid #333; padding-bottom: 20px; }");
            sb.AppendLine("        .entry { margin-bottom: 40px; page-break-inside: avoid; }");
            sb.AppendLine("        .entry-header { background: #f5f5f5; padding: 15px; border-left: 4px solid #3b82f6; margin-bottom: 15px; }");
            sb.AppendLine("        .entry-title { font-size: 24px; font-weight: bold; margin: 0; color: #1f2937; }");
            sb.AppendLine("        .entry-date { color: #6b7280; font-size: 14px; margin-top: 5px; }");
            sb.AppendLine("        .entry-meta { margin: 10px 0; font-size: 14px; }");
            sb.AppendLine("        .mood-badge { display: inline-block; background: #dbeafe; color: #1e40af; padding: 4px 12px; border-radius: 12px; margin-right: 5px; font-size: 12px; }");
            sb.AppendLine("        .tag-badge { display: inline-block; background: #f3f4f6; color: #374151; padding: 4px 12px; border-radius: 12px; margin-right: 5px; font-size: 12px; }");
            sb.AppendLine("        .entry-content { padding: 20px 0; white-space: pre-wrap; }");
            sb.AppendLine("        .stats { background: #fef3c7; padding: 15px; border-radius: 8px; margin-top: 10px; }");
            sb.AppendLine("        @media print { .entry { page-break-inside: avoid; } }");
            sb.AppendLine("    </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            
            // Header
            sb.AppendLine("    <div class='header'>");
            sb.AppendLine("        <h1>Personal Journal Export</h1>");
            sb.AppendLine($"        <p>Export Date: {DateTime.Now:MMMM dd, yyyy}</p>");
            sb.AppendLine($"        <p>Date Range: {startDate:MMMM dd, yyyy} - {endDate:MMMM dd, yyyy}</p>");
            sb.AppendLine($"        <p>Total Entries: {entries.Count}</p>");
            sb.AppendLine("    </div>");
            
            // Entries
            foreach (var entry in entries.OrderBy(e => e.EntryDate))
            {
                sb.AppendLine("    <div class='entry'>");
                
                // Entry header
                sb.AppendLine("        <div class='entry-header'>");
                sb.AppendLine($"            <div class='entry-title'>{EscapeHtml(entry.Title)}</div>");
                sb.AppendLine($"            <div class='entry-date'>{entry.EntryDate:dddd, MMMM dd, yyyy}</div>");
                sb.AppendLine("        </div>");
                
                // Metadata
                sb.AppendLine("        <div class='entry-meta'>");
                
                // Moods
                sb.AppendLine("            <div>");
                sb.AppendLine("                <strong>Mood:</strong> ");
                sb.AppendLine($"                <span class='mood-badge'>{EscapeHtml(entry.PrimaryMood)}</span>");
                if (!string.IsNullOrEmpty(entry.SecondaryMood1))
                    sb.AppendLine($"                <span class='mood-badge'>{EscapeHtml(entry.SecondaryMood1)}</span>");
                if (!string.IsNullOrEmpty(entry.SecondaryMood2))
                    sb.AppendLine($"                <span class='mood-badge'>{EscapeHtml(entry.SecondaryMood2)}</span>");
                sb.AppendLine("            </div>");
                
                // Tags
                if (!string.IsNullOrEmpty(entry.Tags))
                {
                    sb.AppendLine("            <div style='margin-top: 5px;'>");
                    sb.AppendLine("                <strong>Tags:</strong> ");
                    foreach (var tag in entry.TagList)
                    {
                        sb.AppendLine($"                <span class='tag-badge'>{EscapeHtml(tag)}</span>");
                    }
                    sb.AppendLine("            </div>");
                }
                
                sb.AppendLine("        </div>");
                
                // Content
                sb.AppendLine("        <div class='entry-content'>");
                sb.AppendLine($"            {EscapeHtml(entry.Content)}");
                sb.AppendLine("        </div>");
                
                // Stats
                sb.AppendLine("        <div class='stats'>");
                sb.AppendLine($"            <small>Word Count: {entry.WordCount} | Created: {entry.CreatedAt:g} | Updated: {entry.UpdatedAt:g}</small>");
                sb.AppendLine("        </div>");
                
                sb.AppendLine("    </div>");
            }
            
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");
            
            return sb.ToString();
        }

        /// <summary>
        /// Generate Markdown content for export
        /// </summary>
        private string GenerateMarkdown(List<JEntry> entries, DateTime startDate, DateTime endDate)
        {
            var sb = new StringBuilder();
            
            sb.AppendLine("# Personal Journal Export");
            sb.AppendLine();
            sb.AppendLine($"**Export Date:** {DateTime.Now:MMMM dd, yyyy}");
            sb.AppendLine($"**Date Range:** {startDate:MMMM dd, yyyy} - {endDate:MMMM dd, yyyy}");
            sb.AppendLine($"**Total Entries:** {entries.Count}");
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
            
            foreach (var entry in entries.OrderBy(e => e.EntryDate))
            {
                sb.AppendLine($"## {entry.Title}");
                sb.AppendLine();
                sb.AppendLine($"**Date:** {entry.EntryDate:dddd, MMMM dd, yyyy}");
                sb.AppendLine();
                sb.AppendLine($"**Mood:** {entry.PrimaryMood}");
                if (!string.IsNullOrEmpty(entry.SecondaryMood1) || !string.IsNullOrEmpty(entry.SecondaryMood2))
                {
                    sb.Append(" (");
                    if (!string.IsNullOrEmpty(entry.SecondaryMood1)) sb.Append(entry.SecondaryMood1);
                    if (!string.IsNullOrEmpty(entry.SecondaryMood2)) sb.Append($", {entry.SecondaryMood2}");
                    sb.AppendLine(")");
                }
                else
                {
                    sb.AppendLine();
                }
                
                if (!string.IsNullOrEmpty(entry.Tags))
                {
                    sb.AppendLine($"**Tags:** {entry.Tags}");
                }
                
                sb.AppendLine();
                sb.AppendLine(entry.Content);
                sb.AppendLine();
                sb.AppendLine($"*Word Count: {entry.WordCount} | Created: {entry.CreatedAt:g} | Updated: {entry.UpdatedAt:g}*");
                sb.AppendLine();
                sb.AppendLine("---");
                sb.AppendLine();
            }
            
            return sb.ToString();
        }

        /// <summary>
        /// Generate plain text content for export
        /// </summary>
        private string GenerateText(List<JEntry> entries, DateTime startDate, DateTime endDate)
        {
            var sb = new StringBuilder();
            
            sb.AppendLine("PERSONAL JOURNAL EXPORT");
            sb.AppendLine("======================");
            sb.AppendLine();
            sb.AppendLine($"Export Date: {DateTime.Now:MMMM dd, yyyy}");
            sb.AppendLine($"Date Range: {startDate:MMMM dd, yyyy} - {endDate:MMMM dd, yyyy}");
            sb.AppendLine($"Total Entries: {entries.Count}");
            sb.AppendLine();
            sb.AppendLine("======================");
            sb.AppendLine();
            
            foreach (var entry in entries.OrderBy(e => e.EntryDate))
            {
                sb.AppendLine(entry.Title.ToUpper());
                sb.AppendLine(new string('-', entry.Title.Length));
                sb.AppendLine();
                sb.AppendLine($"Date: {entry.EntryDate:dddd, MMMM dd, yyyy}");
                sb.AppendLine($"Mood: {entry.PrimaryMood}");
                if (!string.IsNullOrEmpty(entry.SecondaryMood1) || !string.IsNullOrEmpty(entry.SecondaryMood2))
                {
                    sb.Append("Secondary Moods: ");
                    if (!string.IsNullOrEmpty(entry.SecondaryMood1)) sb.Append(entry.SecondaryMood1);
                    if (!string.IsNullOrEmpty(entry.SecondaryMood2)) sb.Append($", {entry.SecondaryMood2}");
                    sb.AppendLine();
                }
                if (!string.IsNullOrEmpty(entry.Tags))
                {
                    sb.AppendLine($"Tags: {entry.Tags}");
                }
                sb.AppendLine();
                sb.AppendLine(entry.Content);
                sb.AppendLine();
                sb.AppendLine($"[Word Count: {entry.WordCount} | Created: {entry.CreatedAt:g} | Updated: {entry.UpdatedAt:g}]");
                sb.AppendLine();
                sb.AppendLine("======================");
                sb.AppendLine();
            }
            
            return sb.ToString();
        }

        /// <summary>
        /// Escape HTML special characters
        /// </summary>
        private string EscapeHtml(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            
            return text
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }

        /// <summary>
        /// Get suggested filename for export
        /// </summary>
        public string GetExportFileName(string format, DateTime startDate, DateTime endDate)
        {
            var dateRange = $"{startDate:yyyy-MM-dd}_to_{endDate:yyyy-MM-dd}";
            return $"Journal_Export_{dateRange}.{format.ToLower()}";
        }
    }
}
