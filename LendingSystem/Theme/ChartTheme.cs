using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;

namespace LendingSystem.Theme
{
    public static class ChartTheme
    {
        public static void ApplyDashboard(Chart financial, Chart portfolio)
        {
            ApplyCommon(financial);
            ApplyCommon(portfolio);

            // Financial performance
            financial.Series["Disbursements"].Color =
                ThemeColors.Sidebar;

            financial.Series["Collections"].Color =
                ColorTranslator.FromHtml("#94B9A8");
            financial.Series["Disbursements"].IsXValueIndexed = true;
            financial.Series["Collections"].IsXValueIndexed = true;

            foreach (ChartArea area in financial.ChartAreas)
            {
                area.AxisX.Interval = 1;
                area.AxisY.LabelStyle.Format = "₱0,\\k;-₱0,\\k;₱0";
                area.AxisX.IsLabelAutoFit = false;
                area.AxisX.LabelStyle.Angle = 0;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
            }

            financial.Series["Disbursements"].ToolTip =
                "#SERIESNAME #AXISLABEL: ₱#VALY{N2}";
            financial.Series["Collections"].ToolTip =
                "#SERIESNAME #AXISLABEL: ₱#VALY{N2}";

            // Loan portfolio
            portfolio.Palette = ChartColorPalette.None;

            portfolio.PaletteCustomColors = new[]
            {
                ThemeColors.SelectedNavigation,
                ThemeColors.Danger,
                ColorTranslator.FromHtml("#B7CABA"),
                ColorTranslator.FromHtml("#F4B740"),
                ColorTranslator.FromHtml("#64748B")
            };

            portfolio.Series["Portfolio"].IsVisibleInLegend = true;
            portfolio.Series["Portfolio"].IsValueShownAsLabel = false;
            portfolio.Series["Portfolio"]["PieLabelStyle"] = "Disabled";
            portfolio.Series["Portfolio"]["DoughnutRadius"] = "30";
            portfolio.Annotations.Add(new TextAnnotation
            {
                Name = "PortfolioCountLabel",
                Text = "0",
                Alignment = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = ThemeColors.Sidebar,
                BackColor = Color.Transparent,
                LineColor = Color.Transparent,
                X = 32F,
                Y = 37F,
                Width = 36F,
                Height = 13F,
                IsSizeAlwaysRelative = true,
                ClipToChartArea = portfolio.ChartAreas[0].Name
            });
            portfolio.Annotations.Add(new TextAnnotation
            {
                Name = "PortfolioDescriptionLabel",
                Text = "released loans",
                Alignment = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = ThemeColors.TextSecondary,
                BackColor = Color.Transparent,
                LineColor = Color.Transparent,
                X = 32F,
                Y = 49F,
                Width = 36F,
                Height = 8F,
                IsSizeAlwaysRelative = true,
                ClipToChartArea = portfolio.ChartAreas[0].Name
            });
        }

        public static void SetFinancialPerformanceAvailability(
            Chart financial,
            bool isAvailable)
        {
            if (financial == null)
            {
                return;
            }

            if (financial.Titles.Count > 0)
            {
                financial.Titles[0].Text = isAvailable
                    ? "Disbursements vs. Collections"
                    : "Disbursements vs. Collections (Unavailable)";
            }
        }

        public static void AddFinancialPerformancePoint(
            Series series,
            DateTime month,
            decimal amount)
        {
            int pointIndex = series.Points.AddY(decimal.ToDouble(amount));
            series.Points[pointIndex].AxisLabel =
                month.ToString("MMM yyyy", CultureInfo.CurrentCulture);
        }

        public static void AddPortfolioCategory(
            Series series,
            string category,
            int loanCount)
        {
            int pointIndex = series.Points.AddY(loanCount);
            DataPoint point = series.Points[pointIndex];
            point.AxisLabel = category;
            point.LegendText = category + " ("
                + loanCount.ToString("N0", CultureInfo.CurrentCulture) + ")";
            point.ToolTip = category + ": "
                + loanCount.ToString("N0", CultureInfo.CurrentCulture) + " loans";
            point.IsVisibleInLegend = true;
        }

        public static void SetPortfolioStatus(
            Chart portfolio,
            bool isAvailable,
            int totalDisbursedLoanCount)
        {
            if (portfolio == null)
            {
                return;
            }

            if (portfolio.Titles.Count > 0)
            {
                portfolio.Titles[0].Text = isAvailable
                    ? "Loan Portfolio Status"
                    : "Loan Portfolio Status (Unavailable)";
            }

            foreach (Annotation annotation in portfolio.Annotations)
            {
                if (annotation.Name == "PortfolioCountLabel")
                {
                    TextAnnotation countLabel = annotation as TextAnnotation;
                    if (countLabel != null)
                    {
                        countLabel.Text = isAvailable
                            ? totalDisbursedLoanCount.ToString("N0")
                            : "—";
                    }
                }
                else if (annotation.Name == "PortfolioDescriptionLabel")
                {
                    TextAnnotation descriptionLabel = annotation as TextAnnotation;
                    if (descriptionLabel != null)
                    {
                        descriptionLabel.Text = isAvailable
                            ? "released loans"
                            : "Unavailable";
                    }
                }
            }
        }

        private static void ApplyCommon(Chart chart)
        {
            chart.BackColor = ThemeColors.Surface;

            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = ThemeColors.Surface;

                area.AxisX.MajorGrid.Enabled = false;
                area.AxisY.MajorGrid.LineColor = ThemeColors.Border;

                area.AxisX.LineColor = ThemeColors.Border;
                area.AxisY.LineColor = ThemeColors.Border;

                area.AxisX.LabelStyle.ForeColor = ThemeColors.TextSecondary;
                area.AxisY.LabelStyle.ForeColor = ThemeColors.TextSecondary;
            }

            foreach (Legend legend in chart.Legends)
            {
                legend.BackColor = ThemeColors.Surface;
                legend.ForeColor = ThemeColors.TextSecondary;
                legend.Font = new Font("Segoe UI", 9F);
                legend.Docking = Docking.Bottom;
            }


            foreach (Title title in chart.Titles)
            {
                title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                title.ForeColor = ThemeColors.TextPrimary;
            }
        }
    }
}
