using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using LendingSystem.Models;

namespace LendingSystem.Forms.Cashier
{
    internal sealed class CashierDailyReportPrintDocument : PrintDocument
    {
        private readonly List<string> _lines;
        private int _lineIndex;
        private int _pageNumber;

        public CashierDailyReportPrintDocument(CashierDailyReportSnapshot report)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            _lines = BuildLines(report);
            DefaultPageSettings.Landscape = true;
            DefaultPageSettings.Margins = new Margins(48, 48, 48, 48);
            BeginPrint += (sender, e) =>
            {
                _lineIndex = 0;
                _pageNumber = 0;
            };
            PrintPage += PrintPageContent;
        }

        private void PrintPageContent(object sender, PrintPageEventArgs e)
        {
            _pageNumber++;
            using (Font titleFont = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (Font bodyFont = new Font("Consolas", 8.5F, FontStyle.Regular))
            using (Font continuedFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.Black))
            {
                float y = e.MarginBounds.Top;
                if (_pageNumber == 1)
                {
                    e.Graphics.DrawString("Daily Cashier Report", titleFont, textBrush,
                        e.MarginBounds.Left, y);
                    y += titleFont.GetHeight(e.Graphics) + 8F;
                }
                else
                {
                    e.Graphics.DrawString("Daily Cashier Report (continued)",
                        continuedFont, textBrush, e.MarginBounds.Left, y);
                    y += continuedFont.GetHeight(e.Graphics) + 8F;
                }

                float lineHeight = bodyFont.GetHeight(e.Graphics) + 4F;
                while (_lineIndex < _lines.Count &&
                       y + lineHeight <= e.MarginBounds.Bottom)
                {
                    e.Graphics.DrawString(
                        _lines[_lineIndex], bodyFont, textBrush,
                        new RectangleF(e.MarginBounds.Left, y,
                            e.MarginBounds.Width, lineHeight));
                    y += lineHeight;
                    _lineIndex++;
                }

                e.HasMorePages = _lineIndex < _lines.Count;
            }
        }

        private static List<string> BuildLines(CashierDailyReportSnapshot report)
        {
            List<string> lines = new List<string>
            {
                "Cashier: " + (report.CashierName ?? "Unavailable"),
                "Report date: " + report.ReportDate.ToString("MMMM d, yyyy", CultureInfo.CurrentCulture),
                string.Empty,
                "SUMMARY",
                "Total collections: " + FormatPeso(report.TotalCollections),
                "Total releases (gross principal): " + FormatPeso(report.TotalReleases),
                "Payments received: " + report.PaymentCount.ToString("N0", CultureInfo.CurrentCulture),
                "Loans released: " + report.ReleasedLoanCount.ToString("N0", CultureInfo.CurrentCulture),
                "Cash loan releases: " + FormatPeso(report.CashReleaseAmount),
                string.Empty,
                "METHOD BREAKDOWN",
                "Method                         Payments   Collections          Releases   Released principal"
            };

            foreach (CashierDailyReportMethodBreakdown method in report.MethodBreakdown)
            {
                lines.Add(string.Format(
                    CultureInfo.CurrentCulture,
                    "{0,-30} {1,8:N0}   {2,16}   {3,8:N0}   {4,18}",
                    Trim(method.Method, 30),
                    method.PaymentCount,
                    FormatPeso(method.CollectionAmount),
                    method.ReleasedLoanCount,
                    FormatPeso(method.ReleaseAmount)));
            }

            lines.Add(string.Empty);
            lines.Add("TRANSACTIONS");
            lines.Add("Date and time        ID          Borrower                   Type          Method                    Amount");

            if (report.Transactions.Count == 0)
            {
                lines.Add("No transactions were recorded for this cashier on this date.");
            }
            else
            {
                foreach (CashierDashboardTransaction transaction in report.Transactions)
                {
                    lines.Add(string.Format(
                        CultureInfo.CurrentCulture,
                        "{0,-20} {1,-11} {2,-26} {3,-13} {4,-24} {5,16}",
                        transaction.TransactionDate.ToString("MMM d, yyyy h:mm tt", CultureInfo.CurrentCulture),
                        Trim(transaction.TransactionId, 11),
                        Trim(transaction.BorrowerName, 26),
                        Trim(transaction.TransactionType, 13),
                        Trim(transaction.PaymentMethod, 24),
                        FormatPeso(transaction.Amount)));
                }
            }

            lines.Add(string.Empty);
            lines.Add("Unknown-method loan releases: " + report.UnclassifiedReleaseCount.ToString("N0", CultureInfo.CurrentCulture) +
                " (" + FormatPeso(report.UnclassifiedReleaseAmount) + ")");
            lines.Add(report.UnclassifiedReleaseCount == 0
                ? "Cash reconciliation is available when opening and actual drawer cash are entered."
                : "Cash reconciliation is unavailable until unknown release methods are reviewed.");
            return lines;
        }

        private static string Trim(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
                return value ?? string.Empty;

            return value.Substring(0, maxLength - 1) + "…";
        }

        private static string FormatPeso(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
