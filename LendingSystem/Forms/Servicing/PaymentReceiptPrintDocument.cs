using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using LendingSystem.Models;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    internal sealed class PaymentReceiptPrintDocument : PrintDocument
    {
        private readonly Payment _payment;
        private readonly Loan _loan;
        private readonly Customer _customer;
        private readonly User _processedBy;

        public PaymentReceiptPrintDocument(
            Payment payment,
            Loan loan,
            Customer customer,
            User processedBy)
        {
            _payment = payment ?? throw new ArgumentNullException(nameof(payment));
            _loan = loan;
            _customer = customer;
            _processedBy = processedBy;

            DocumentName = "Payment Receipt - Payment #" +
                _payment.PaymentId.ToString(CultureInfo.CurrentCulture);
            OriginAtMargins = true;
            DefaultPageSettings.Landscape = false;
            DefaultPageSettings.Margins = new Margins(50, 50, 48, 48);
            PrintPage += PrintReceiptPage;
        }

        private void PrintReceiptPage(object sender, PrintPageEventArgs e)
        {
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;

            using (Font titleFont = new Font("Segoe UI", 19F, FontStyle.Bold))
            using (Font sectionFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 8.5F))
            using (Font valueFont = new Font("Segoe UI", 9.5F))
            using (Font amountFont = new Font("Segoe UI", 17F, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(ThemeColors.TextPrimary))
            using (Brush mutedBrush = new SolidBrush(ThemeColors.TextSecondary))
            using (Brush accentBrush = new SolidBrush(ThemeColors.Primary))
            using (Pen accentPen = new Pen(ThemeColors.Primary, 2F))
            using (Pen borderPen = new Pen(ThemeColors.Border))
            using (StringFormat rightAligned = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Near
            })
            {
                e.Graphics.DrawString("PAYMENT RECEIPT", titleFont, textBrush, x, y);
                y += titleFont.GetHeight(e.Graphics) + 5F;
                e.Graphics.DrawString(
                    "Payment #" + _payment.PaymentId.ToString(CultureInfo.CurrentCulture),
                    valueFont,
                    mutedBrush,
                    x,
                    y);
                e.Graphics.DrawString(
                    _payment.PaymentDate.ToString("MMM d, yyyy · h:mm tt", CultureInfo.CurrentCulture),
                    valueFont,
                    mutedBrush,
                    new RectangleF(x, y, width, valueFont.GetHeight(e.Graphics) + 2F),
                    rightAligned);
                y += valueFont.GetHeight(e.Graphics) + 10F;
                e.Graphics.DrawLine(accentPen, x, y, x + width, y);
                y += 14F;

                y = DrawSection(e.Graphics, "Payment information", x, y, width,
                    sectionFont, accentBrush);
                y = DrawPair(e.Graphics,
                    "Borrower", Display(_customer?.Fullname, "Customer record unavailable"),
                    "Loan account", "Loan #" + _payment.LoanId.ToString(CultureInfo.CurrentCulture),
                    x, y, width, labelFont, valueFont, mutedBrush, textBrush);
                y = DrawPair(e.Graphics,
                    "Payment method", Display(_payment.PaymentMethod),
                    "Reference number", Display(_payment.ReferenceNumber),
                    x, y, width, labelFont, valueFont, mutedBrush, textBrush);
                y = DrawPair(e.Graphics,
                    "Processed by", Display(_processedBy?.FullName, "Unavailable"),
                    "Loan status", Display(_loan?.LoanStatus, "Unavailable"),
                    x, y, width, labelFont, valueFont, mutedBrush, textBrush);

                y += 4F;
                e.Graphics.DrawLine(borderPen, x, y, x + width, y);
                y += 12F;
                e.Graphics.DrawString("AMOUNT RECEIVED", labelFont, mutedBrush, x, y);
                e.Graphics.DrawString(
                    FormatPeso(_payment.PaymentAmount), amountFont, accentBrush,
                    new RectangleF(x, y + 15F, width, amountFont.GetHeight(e.Graphics) + 4F),
                    rightAligned);
                y += amountFont.GetHeight(e.Graphics) + 28F;

                e.Graphics.DrawLine(borderPen, x, y, x + width, y);
                y += 12F;
                y = DrawSection(e.Graphics, "Payment allocation", x, y, width,
                    sectionFont, accentBrush);
                y = DrawAmountLine(e.Graphics, "Principal", _payment.PrincipalPaid,
                    x, y, width, valueFont, textBrush, rightAligned);
                y = DrawAmountLine(e.Graphics, "Interest", _payment.InterestPaid,
                    x, y, width, valueFont, textBrush, rightAligned);
                y = DrawAmountLine(e.Graphics, "Charges", _payment.ChargesPaid,
                    x, y, width, valueFont, textBrush, rightAligned);
                y = DrawAmountLine(e.Graphics, "Penalty", _payment.PenaltyPaid,
                    x, y, width, valueFont, textBrush, rightAligned);
                y += 3F;
                e.Graphics.DrawLine(borderPen, x, y, x + width, y);
                y += 8F;
                y = DrawAmountLine(e.Graphics, "Total payment recorded", _payment.PaymentAmount,
                    x, y, width, sectionFont, textBrush, rightAligned);

                y += 8F;
                y = DrawSection(e.Graphics, "Remarks", x, y, width,
                    sectionFont, accentBrush);
                string remarks = Display(_payment.Remarks, "No remarks recorded.");
                SizeF remarksSize = e.Graphics.MeasureString(remarks, valueFont, (int)width);
                e.Graphics.DrawString(
                    remarks,
                    valueFont,
                    textBrush,
                    new RectangleF(x, y, width, remarksSize.Height + 2F));
                y += remarksSize.Height + 14F;

                e.Graphics.DrawLine(borderPen, x, y, x + width, y);
                y += 10F;
                e.Graphics.DrawString(
                    "This receipt reflects the payment record currently stored in LendingSystem.",
                    labelFont,
                    mutedBrush,
                    new RectangleF(x, y, width, labelFont.GetHeight(e.Graphics) * 2F));
            }

            e.HasMorePages = false;
        }

        private static float DrawSection(
            Graphics graphics,
            string title,
            float x,
            float y,
            float width,
            Font font,
            Brush brush)
        {
            graphics.DrawString(title, font, brush, new RectangleF(x, y, width, 20F));
            return y + font.GetHeight(graphics) + 7F;
        }

        private static float DrawPair(
            Graphics graphics,
            string label1,
            string value1,
            string label2,
            string value2,
            float x,
            float y,
            float width,
            Font labelFont,
            Font valueFont,
            Brush labelBrush,
            Brush valueBrush)
        {
            float columnWidth = (width - 28F) / 2F;
            float firstHeight = DrawField(
                graphics, label1, value1, x, y, columnWidth,
                labelFont, valueFont, labelBrush, valueBrush);
            float secondHeight = DrawField(
                graphics, label2, value2, x + columnWidth + 28F, y, columnWidth,
                labelFont, valueFont, labelBrush, valueBrush);
            return y + Math.Max(firstHeight, secondHeight) + 8F;
        }

        private static float DrawField(
            Graphics graphics,
            string label,
            string value,
            float x,
            float y,
            float width,
            Font labelFont,
            Font valueFont,
            Brush labelBrush,
            Brush valueBrush)
        {
            graphics.DrawString(label, labelFont, labelBrush, x, y);
            SizeF valueSize = graphics.MeasureString(value, valueFont, (int)width);
            graphics.DrawString(
                value,
                valueFont,
                valueBrush,
                new RectangleF(x, y + labelFont.GetHeight(graphics) + 2F,
                    width, valueSize.Height + 2F));
            return labelFont.GetHeight(graphics) + valueSize.Height + 4F;
        }

        private static float DrawAmountLine(
            Graphics graphics,
            string label,
            decimal amount,
            float x,
            float y,
            float width,
            Font font,
            Brush brush,
            StringFormat rightAligned)
        {
            float lineHeight = font.GetHeight(graphics) + 5F;
            graphics.DrawString(label, font, brush, x, y);
            graphics.DrawString(
                FormatPeso(amount),
                font,
                brush,
                new RectangleF(x, y, width, lineHeight),
                rightAligned);
            return y + lineHeight;
        }

        private static string FormatPeso(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private static string Display(string value, string fallback = "Not recorded")
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
    }
}
