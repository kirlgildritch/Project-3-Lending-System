using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;

namespace LendingSystem.Forms
{
    internal sealed class LoanDisbursementVoucherPrintDocument : PrintDocument
    {
        private readonly Loan _loan;
        private readonly Customer _customer;
        private readonly LoanApplication _application;
        private readonly User _releasedBy;
        private readonly List<PaymentSchedule> _schedules;
        private int _printScheduleIndex;
        private int _printPageNumber;

        public LoanDisbursementVoucherPrintDocument(
            Loan loan,
            Customer customer,
            LoanApplication application,
            User releasedBy,
            IEnumerable<PaymentSchedule> schedules)
        {
            _loan = loan ?? throw new ArgumentNullException(nameof(loan));
            _customer = customer;
            _application = application;
            _releasedBy = releasedBy;
            _schedules = schedules == null
                ? new List<PaymentSchedule>()
                : schedules.OrderBy(schedule => schedule.DueDate)
                    .ThenBy(schedule => schedule.InstallmentNumber)
                    .ToList();

            if (!_loan.DisbursementDate.HasValue || !_loan.DisbursedBy.HasValue)
                throw new ArgumentException("The selected loan has no completed disbursement.");

            DocumentName = "Loan Disbursement Voucher - Loan #" +
                _loan.LoanId.ToString(CultureInfo.CurrentCulture);
            OriginAtMargins = true;
            DefaultPageSettings.Landscape = false;
            DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);
            BeginPrint += (sender, args) =>
            {
                _printScheduleIndex = 0;
                _printPageNumber = 0;
            };
            PrintPage += PrintVoucherPage;
        }

        private void PrintVoucherPage(object sender, PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rectangle bounds = e.MarginBounds;
            float x = bounds.Left;
            float y = bounds.Top;
            float width = bounds.Width;

            using (var titleFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (var headingFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (var labelFont = new Font("Segoe UI", 8F))
            using (var valueFont = new Font("Segoe UI", 9F))
            using (var smallFont = new Font("Segoe UI", 7.5F))
            using (var textBrush = new SolidBrush(ThemeColors.TextPrimary))
            using (var mutedBrush = new SolidBrush(ThemeColors.TextSecondary))
            using (var accentBrush = new SolidBrush(ThemeColors.Primary))
            using (var accentPen = new Pen(ThemeColors.Primary, 2F))
            using (var borderPen = new Pen(ThemeColors.Border))
            using (var rightAligned = new StringFormat { Alignment = StringAlignment.Far })
            {
                graphics.DrawString(
                    _printPageNumber == 0 ? "LOAN DISBURSEMENT VOUCHER" : "DISBURSEMENT VOUCHER · CONTINUED",
                    titleFont,
                    textBrush,
                    new RectangleF(x, y, width, 32));
                y += 36;
                graphics.DrawString(
                    "Completed loan release · Loan #" + _loan.LoanId.ToString(CultureInfo.CurrentCulture),
                    valueFont,
                    mutedBrush,
                    x,
                    y);
                y += 20;
                graphics.DrawLine(accentPen, x, y, x + width, y);
                y += 14;

                if (_printPageNumber == 0)
                {
                    y = DrawSectionTitle(graphics, "Transaction and borrower", x, y, width, headingFont, accentBrush);
                    y = DrawPrintPair(graphics, "Borrower", Display(_customer?.Fullname, "Customer record unavailable"),
                        "Contact number", Display(_customer?.ContactNumber), x, y, width, labelFont, valueFont, mutedBrush, textBrush);
                    y = DrawPrintPair(graphics, "Loan product", Display(_application?.LoanProductName, "Product name unavailable"),
                        "Loan term", _loan.TermMonths.ToString(CultureInfo.CurrentCulture) + " months",
                        x, y, width, labelFont, valueFont, mutedBrush, textBrush);
                    y = DrawPrintPair(graphics, "Application", "Application #" + _loan.ApplicationId.ToString(CultureInfo.CurrentCulture),
                        "Loan status", Display(_loan.LoanStatus),
                        x, y, width, labelFont, valueFont, mutedBrush, textBrush);
                    y = DrawPrintPair(graphics, "Disbursement date",
                        _loan.DisbursementDate.Value.ToString("MMM dd, yyyy · h:mm tt", CultureInfo.CurrentCulture),
                        "Release method", Display(_loan.ReleaseMethod, "Not recorded (legacy release)"),
                        x, y, width, labelFont, valueFont, mutedBrush, textBrush);

                    y += DrawPrintField(graphics, "Transaction reference", Display(_loan.DisbursementReference),
                        x, y, width, labelFont, valueFont, mutedBrush, textBrush) + 4;
                    if (!string.IsNullOrWhiteSpace(_loan.DisbursementRemarks))
                    {
                        string remarks = string.Join(" ", _loan.DisbursementRemarks.Split(
                            (char[])null, StringSplitOptions.RemoveEmptyEntries));
                        y += DrawPrintField(graphics, "Disbursement remarks", remarks, x, y, width,
                            labelFont, valueFont, mutedBrush, textBrush) + 4;
                    }

                    y += 4;
                    y = DrawSectionTitle(graphics, "Financial breakdown", x, y, width, headingFont, accentBrush);
                    y = DrawMoneyLine(graphics, "Loan principal", _loan.LoanAmount, x, y, width, valueFont, textBrush, rightAligned);
                    y = DrawMoneyLine(graphics, "Total interest", _loan.TotalInterest, x, y, width, valueFont, textBrush, rightAligned);
                    y = DrawMoneyLine(graphics, "Service charge", _loan.ServiceCharge, x, y, width, valueFont, textBrush, rightAligned);
                    y = DrawMoneyLine(graphics, "Gross principal recorded as released", _loan.LoanAmount,
                        x, y, width, headingFont, accentBrush, rightAligned);
                    y = DrawMoneyLine(graphics, "Total payable at release", _loan.TotalPayable,
                        x, y, width, headingFont, textBrush, rightAligned);

                    y += 4;
                    y = DrawSectionTitle(graphics, "Repayment information", x, y, width, headingFont, accentBrush);
                    PaymentSchedule first = _schedules.FirstOrDefault();
                    PaymentSchedule last = _schedules.LastOrDefault();
                    y = DrawPrintPair(graphics, "First payment date",
                        first == null ? "No payment schedule recorded" : first.DueDate.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture),
                        "Maturity date",
                        _loan.MaturityDate?.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture)
                            ?? last?.DueDate.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture)
                            ?? "Unavailable",
                        x, y, width, labelFont, valueFont, mutedBrush, textBrush);
                    y = DrawPrintPair(graphics, "Monthly amortization", FormatMoney(_loan.MonthlyAmortization),
                        "Repayment frequency", "Monthly", x, y, width, labelFont, valueFont, mutedBrush, textBrush);

                    if (!string.IsNullOrWhiteSpace(_loan.Remarks))
                    {
                        y += 4;
                        y = DrawSectionTitle(graphics, "Loan remarks", x, y, width, headingFont, accentBrush);
                        y += DrawWrappedText(graphics, _loan.Remarks, valueFont, textBrush,
                            new RectangleF(x, y, width, 90));
                        y += 6;
                    }

                    y += 14;

                    float signatureWidth = (width - 36) / 2;
                    graphics.DrawLine(borderPen, x, y + 28, x + signatureWidth, y + 28);
                    graphics.DrawLine(borderPen, x + signatureWidth + 36, y + 28, x + width, y + 28);
                    graphics.DrawString("Borrower / recipient acknowledgment", smallFont, mutedBrush, x, y + 32);
                    graphics.DrawString("Authorized staff", smallFont, mutedBrush, x + signatureWidth + 36, y + 32);
                    y += 54;

                    y = DrawSectionTitle(graphics, "Repayment schedule", x, y, width, headingFont, accentBrush);
                    if (_schedules.Count == 0)
                    {
                        graphics.DrawString("No repayment schedule recorded.", valueFont, mutedBrush, x, y);
                        y += 22;
                    }
                    else
                    {
                        DrawScheduleHeader(graphics, x, y, width, labelFont, textBrush, borderPen);
                        y += 24;
                    }
                }
                else if (_schedules.Count > 0)
                {
                    y = DrawSectionTitle(graphics, "Repayment schedule · continued", x, y, width, headingFont, accentBrush);
                    DrawScheduleHeader(graphics, x, y, width, labelFont, textBrush, borderPen);
                    y += 24;
                }

                while (_printScheduleIndex < _schedules.Count && y + 24 <= bounds.Bottom)
                {
                    DrawScheduleRow(graphics, _schedules[_printScheduleIndex], x, y, width, smallFont, textBrush, borderPen);
                    y += 24;
                    _printScheduleIndex++;
                }

                _printPageNumber++;
                e.HasMorePages = _printScheduleIndex < _schedules.Count;
            }
        }

        private static float DrawSectionTitle(Graphics graphics, string title, float x, float y,
            float width, Font font, Brush brush)
        {
            graphics.DrawString(title, font, brush, x, y);
            return y + 22;
        }

        private static float DrawPrintPair(Graphics graphics, string label1, string value1,
            string label2, string value2, float x, float y, float width,
            Font labelFont, Font valueFont, Brush mutedBrush, Brush valueBrush)
        {
            float columnWidth = (width - 24) / 2;
            float firstHeight = DrawPrintField(graphics, label1, value1, x, y, columnWidth,
                labelFont, valueFont, mutedBrush, valueBrush);
            float secondHeight = DrawPrintField(graphics, label2, value2, x + columnWidth + 24, y, columnWidth,
                labelFont, valueFont, mutedBrush, valueBrush);
            return y + Math.Max(firstHeight, secondHeight) + 8;
        }

        private static float DrawPrintField(Graphics graphics, string label, string value,
            float x, float y, float width, Font labelFont, Font valueFont, Brush mutedBrush, Brush valueBrush)
        {
            graphics.DrawString(label, labelFont, mutedBrush, x, y);
            SizeF valueSize = graphics.MeasureString(value, valueFont, (int)width);
            graphics.DrawString(value, valueFont, valueBrush, new RectangleF(x, y + 12, width, valueSize.Height + 2));
            return 14 + valueSize.Height;
        }

        private static float DrawMoneyLine(Graphics graphics, string label, decimal? amount,
            float x, float y, float width, Font font, Brush brush, StringFormat rightAligned)
        {
            graphics.DrawString(label, font, brush, x, y);
            graphics.DrawString(amount.HasValue ? FormatMoney(amount.Value) : "Not recorded",
                font, brush, new RectangleF(x, y, width, font.GetHeight(graphics) + 3), rightAligned);
            return y + font.GetHeight(graphics) + 7;
        }

        private static float DrawWrappedText(Graphics graphics, string text, Font font, Brush brush, RectangleF bounds)
        {
            SizeF size = graphics.MeasureString(text, font, (int)bounds.Width);
            graphics.DrawString(text, font, brush, bounds);
            return size.Height;
        }

        private static void DrawScheduleHeader(Graphics graphics, float x, float y, float width,
            Font font, Brush brush, Pen pen)
        {
            string[] labels = { "#", "Due date", "Principal", "Interest", "Service", "Total due", "Paid" };
            float[] weights = { 0.05F, 0.17F, 0.14F, 0.13F, 0.16F, 0.18F, 0.12F };
            using (var rightAligned = new StringFormat { Alignment = StringAlignment.Far })
            {
                float left = x;
                for (int i = 0; i < labels.Length; i++)
                {
                    float cellWidth = width * weights[i];
                    graphics.DrawString(labels[i], font, brush,
                        new RectangleF(left + 2, y, cellWidth - 4, 20),
                        i == 1 ? StringFormat.GenericDefault : rightAligned);
                    left += cellWidth;
                }
            }
            graphics.DrawLine(pen, x, y + 21, x + width, y + 21);
        }

        private static void DrawScheduleRow(Graphics graphics, PaymentSchedule schedule,
            float x, float y, float width, Font font, Brush brush, Pen pen)
        {
            string[] values =
            {
                schedule.InstallmentNumber.ToString(CultureInfo.CurrentCulture),
                schedule.DueDate.ToString("MMM dd, yy", CultureInfo.CurrentCulture),
                schedule.PrincipalDue.ToString("N2", CultureInfo.CurrentCulture),
                schedule.InterestDue.ToString("N2", CultureInfo.CurrentCulture),
                schedule.ServiceChargeDue.ToString("N2", CultureInfo.CurrentCulture),
                schedule.TotalDue.ToString("N2", CultureInfo.CurrentCulture),
                schedule.AmountPaid.ToString("N2", CultureInfo.CurrentCulture)
            };
            float[] weights = { 0.05F, 0.17F, 0.14F, 0.13F, 0.16F, 0.18F, 0.12F };
            using (var rightAligned = new StringFormat { Alignment = StringAlignment.Far })
            {
                float left = x;
                for (int i = 0; i < values.Length; i++)
                {
                    float cellWidth = width * weights[i];
                    graphics.DrawString(values[i], font, brush,
                        new RectangleF(left + 2, y + 3, cellWidth - 4, 18),
                        i == 1 ? StringFormat.GenericDefault : rightAligned);
                    left += cellWidth;
                }
            }
            graphics.DrawLine(pen, x, y + 22, x + width, y + 22);
        }

        private static string FormatMoney(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private static string Display(string value, string fallback = "—")
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
    }
}
