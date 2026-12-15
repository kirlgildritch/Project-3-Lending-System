using Krypton.Toolkit;
using System.Drawing;
using System.Windows.Forms;

namespace LendingSystem.Theme
{
    public static class AppTheme
    {
        private static readonly KryptonManager Manager =
            new KryptonManager();

        private static readonly KryptonCustomPaletteBase Palette =
            new KryptonCustomPaletteBase();

        public static void Initialize()
        {


            // Base palette
            Palette.BasePalette = KryptonManager.GetPaletteForMode(
      PaletteMode.Microsoft365Silver);





            // Global font
            Manager.BaseFont = new Font("Segoe UI", 10F);

            // Panel background
            Palette.PanelStyles.PanelClient.StateCommon.Color1 =
                ThemeColors.Background;

            Palette.PanelStyles.PanelClient.StateCommon.Color2 =
                ThemeColors.Background;

            // Global button style
            var button = Palette.ButtonStyles.ButtonStandalone;

            // Common appearance
            button.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            button.StateCommon.Border.Rounding = 6;
            button.StateCommon.Border.Width = 1;
            button.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            button.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            // Normal state
            button.StateNormal.Back.Color1 = ThemeColors.Primary;
            button.StateNormal.Back.Color2 = ThemeColors.Primary;
            button.StateNormal.Border.Color1 = ThemeColors.Primary;
            button.StateNormal.Content.ShortText.Color1 = Color.White;

            // Hover state
            button.StateTracking.Back.Color1 = ThemeColors.PrimaryHover;
            button.StateTracking.Back.Color2 = ThemeColors.PrimaryHover;
            button.StateTracking.Border.Color1 = ThemeColors.PrimaryHover;
            button.StateTracking.Content.ShortText.Color1 = Color.White;

            // Pressed state
            button.StatePressed.Back.Color1 = ThemeColors.Sidebar;
            button.StatePressed.Back.Color2 = ThemeColors.Sidebar;
            button.StatePressed.Border.Color1 = ThemeColors.Sidebar;
            button.StatePressed.Content.ShortText.Color1 = Color.White;

            // Disabled state
            button.StateDisabled.Back.Color1 = ThemeColors.Border;
            button.StateDisabled.Back.Color2 = ThemeColors.Border;
            button.StateDisabled.Border.Color1 = ThemeColors.Border;
            button.StateDisabled.Content.ShortText.Color1 =
                ThemeColors.TextSecondary;

            // Default button appearance
            button.OverrideDefault.Back.Color1 = ThemeColors.Primary;
            button.OverrideDefault.Back.Color2 = ThemeColors.Primary;
            button.OverrideDefault.Border.Color1 = ThemeColors.Primary;
            button.OverrideDefault.Border.Color2 = ThemeColors.Primary;
            button.OverrideDefault.Content.ShortText.Color1 = Color.White;

            // Secondary button style
            var secondary = Palette.ButtonStyles.ButtonAlternate;

            // Common appearance
            secondary.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            secondary.StateCommon.Border.Rounding = 6;
            secondary.StateCommon.Border.Width = 1;
            secondary.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            secondary.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            // Normal state
            secondary.StateNormal.Back.Color1 = ThemeColors.Surface;
            secondary.StateNormal.Back.Color2 = ThemeColors.Surface;
            secondary.StateNormal.Border.Color1 = ThemeColors.Border;
            secondary.StateNormal.Content.ShortText.Color1 =
                ThemeColors.TextPrimary;

            // Hover state
            secondary.StateTracking.Back.Color1 = ThemeColors.Background;
            secondary.StateTracking.Back.Color2 = ThemeColors.Background;
            secondary.StateTracking.Border.Color1 = ThemeColors.Primary;
            secondary.StateTracking.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Pressed state
            secondary.StatePressed.Back.Color1 = ThemeColors.Border;
            secondary.StatePressed.Back.Color2 = ThemeColors.Border;
            secondary.StatePressed.Border.Color1 = ThemeColors.Primary;
            secondary.StatePressed.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Disabled state
            secondary.StateDisabled.Back.Color1 = ThemeColors.Background;
            secondary.StateDisabled.Back.Color2 = ThemeColors.Background;
            secondary.StateDisabled.Border.Color1 = ThemeColors.Border;
            secondary.StateDisabled.Content.ShortText.Color1 =
                ThemeColors.TextSecondary;

            // Danger button style
            var danger = Palette.ButtonStyles.ButtonCustom1;

            // Common appearance
            danger.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            danger.StateCommon.Border.Rounding = 6;
            danger.StateCommon.Border.Width = 1;
            danger.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            danger.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            // Normal state
            danger.StateNormal.Back.Color1 = ThemeColors.Danger;
            danger.StateNormal.Back.Color2 = ThemeColors.Danger;
            danger.StateNormal.Border.Color1 = ThemeColors.Danger;
            danger.StateNormal.Content.ShortText.Color1 = Color.White;

            // Hover state
            danger.StateTracking.Back.Color1 = Color.FromArgb(153, 27, 27);
            danger.StateTracking.Back.Color2 = Color.FromArgb(153, 27, 27);
            danger.StateTracking.Border.Color1 = Color.FromArgb(153, 27, 27);
            danger.StateTracking.Content.ShortText.Color1 = Color.White;

            // Pressed state
            danger.StatePressed.Back.Color1 = Color.FromArgb(127, 29, 29);
            danger.StatePressed.Back.Color2 = Color.FromArgb(127, 29, 29);
            danger.StatePressed.Border.Color1 = Color.FromArgb(127, 29, 29);
            danger.StatePressed.Content.ShortText.Color1 = Color.White;

            // Disabled state
            danger.StateDisabled.Back.Color1 = ThemeColors.Border;
            danger.StateDisabled.Back.Color2 = ThemeColors.Border;
            danger.StateDisabled.Border.Color1 = ThemeColors.Border;
            danger.StateDisabled.Content.ShortText.Color1 =
                ThemeColors.TextSecondary;


            // Sidebar navigation style
            var navigation = Palette.ButtonStyles.ButtonCustom2;

            navigation.StateCommon.Content.Image.ImageH =
    PaletteRelativeAlign.Near;

            navigation.StateCommon.Content.Padding =
                new System.Windows.Forms.Padding(12, 0, 12, 0);

            // Common appearance
            navigation.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            navigation.StateCommon.Border.DrawBorders = PaletteDrawBorders.None;
            navigation.StateCommon.Border.Rounding = 6;

            navigation.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            navigation.StateCommon.Content.ShortText.Color1 = Color.White;
            navigation.StateCommon.Content.ShortText.TextH =
                PaletteRelativeAlign.Near;

            // Normal state
            navigation.StateNormal.Back.Color1 = ThemeColors.Sidebar;
            navigation.StateNormal.Back.Color2 = ThemeColors.Sidebar;

            // Hover state
            navigation.StateTracking.Back.Color1 = ThemeColors.SelectedNavigation;
            navigation.StateTracking.Back.Color2 = ThemeColors.SelectedNavigation;

            // Pressed state
            navigation.StatePressed.Back.Color1 = ThemeColors.PrimaryHover;
            navigation.StatePressed.Back.Color2 = ThemeColors.PrimaryHover;

            // Selected state
            navigation.StateCheckedNormal.Back.Color1 = ThemeColors.SelectedNavigation;
            navigation.StateCheckedNormal.Back.Color2 = ThemeColors.SelectedNavigation;

            // Selected hover state
            navigation.StateCheckedTracking.Back.Color1 = ThemeColors.SelectedNavigation;
            navigation.StateCheckedTracking.Back.Color2 = ThemeColors.SelectedNavigation;

            // Selected pressed state
            navigation.StateCheckedPressed.Back.Color1 = ThemeColors.PrimaryHover;
            navigation.StateCheckedPressed.Back.Color2 = ThemeColors.PrimaryHover;


            // Global input style
            var input = Palette.InputControlStyles.InputControlStandalone;

            // Common appearance
            input.StateCommon.Back.Color1 = ThemeColors.Surface;
            input.StateCommon.Back.Color2 = ThemeColors.Surface;

            input.StateCommon.Border.Color1 = ThemeColors.Border;
            input.StateCommon.Border.Color2 = ThemeColors.Border;
            input.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            input.StateCommon.Border.Rounding = 6;
            input.StateCommon.Border.Width = 1;

            input.StateCommon.Content.ShortText.Color1 = ThemeColors.TextPrimary;
            input.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 10F);
            input.StateCommon.Content.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);

            // Focused state
            input.StateActive.Border.Color1 = ThemeColors.Primary;
            input.StateActive.Border.Color2 = ThemeColors.Primary;

            // Disabled state
            input.StateDisabled.Back.Color1 = ThemeColors.Background;
            input.StateDisabled.Content.ShortText.Color1 = ThemeColors.TextSecondary;

            // Regular labels
            var label = Palette.LabelStyles.LabelNormalPanel;

            label.StateCommon.ShortText.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            label.StateCommon.ShortText.Color1 =
                ThemeColors.TextPrimary;

            // Dashboard summary value
            Palette.LabelStyles.LabelBoldPanel.StateCommon.ShortText.Color1 =
                ThemeColors.Sidebar;

            Palette.LabelStyles.LabelBoldPanel.StateCommon.ShortText.Font =
                new Font("Segoe UI", 20F, FontStyle.Bold);

            // Danger value
            Palette.LabelStyles.LabelBoldControl.StateCommon.ShortText.Color1 =
                ThemeColors.Danger;

            Palette.LabelStyles.LabelBoldControl.StateCommon.ShortText.Font =
                new Font("Segoe UI", 20F, FontStyle.Bold);


            // Page headings
            var heading = Palette.LabelStyles.LabelTitlePanel;

            heading.StateCommon.ShortText.Font =
                new Font("Segoe UI", 20F, FontStyle.Bold);

            heading.StateCommon.ShortText.Color1 =
                ThemeColors.TextPrimary;

            // Section headings
            var section = Palette.LabelStyles.LabelCustom1;

            section.StateCommon.ShortText.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);

            section.StateCommon.ShortText.Color1 =
                ThemeColors.TextPrimary;

            // Supporting descriptions
            var description = Palette.LabelStyles.LabelCustom2;

            description.StateCommon.ShortText.Font =
                new Font("Segoe UI", 9F, FontStyle.Regular);

            description.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            // Global DataGridView style
            var grid = Palette.GridStyles.GridList;
            // Grid background
            grid.StateCommon.Background.Color1 = ThemeColors.Surface;
            grid.StateCommon.Background.Color2 = ThemeColors.Surface;

            // Column headers
            grid.StateCommon.HeaderColumn.Back.Color1 =
                ColorTranslator.FromHtml("#E0EBE3");

            grid.StateCommon.HeaderColumn.Back.Color2 =
                ColorTranslator.FromHtml("#E0EBE3");

            grid.StateCommon.HeaderColumn.Content.Color1 =
                ThemeColors.Sidebar;

            grid.StateCommon.HeaderColumn.Content.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            // Data cells
            grid.StateCommon.DataCell.Back.Color1 =
                ThemeColors.Surface;

            grid.StateCommon.DataCell.Back.Color2 =
                ThemeColors.Surface;

            grid.StateCommon.DataCell.Content.Color1 =
                ThemeColors.TextPrimary;

            grid.StateCommon.DataCell.Content.Font =
                new Font("Segoe UI", 10F);

            // Cell borders
            grid.StateCommon.DataCell.Border.Color1 =
                ThemeColors.Border;

            grid.StateCommon.DataCell.Border.Color2 =
                ThemeColors.Border;

            // Selected cells
            grid.StateSelected.DataCell.Back.Color1 =
                ColorTranslator.FromHtml("#DCEDE3");

            grid.StateSelected.DataCell.Back.Color2 =
                ColorTranslator.FromHtml("#DCEDE3");

            grid.StateSelected.DataCell.Content.Color1 =
                ThemeColors.TextPrimary;

            // Surface panel
            var surface = Palette.PanelStyles.PanelAlternate;

            surface.StateCommon.Color1 = ThemeColors.Surface;
            surface.StateCommon.Color2 = ThemeColors.Surface;

            // Branding and sidebar panel
            var branding = Palette.PanelStyles.PanelCustom1;

            branding.StateCommon.Color1 = ThemeColors.Sidebar;
            branding.StateCommon.Color2 = ThemeColors.Sidebar;


            // Branding heading
            var brandHeading = Palette.LabelStyles.LabelTitleControl;

            brandHeading.StateCommon.ShortText.Font =
                new Font("Segoe UI", 22F, FontStyle.Bold);

            brandHeading.StateCommon.ShortText.Color1 =
                ThemeColors.TextOnPrimary;

            // Text on dark backgrounds
            var brandText = Palette.LabelStyles.LabelCustom3;

            brandText.StateCommon.ShortText.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            brandText.StateCommon.ShortText.Color1 =
                ThemeColors.TextOnPrimary;


            // Compact input style
            var compact = Palette.InputControlStyles.InputControlCustom1;

            compact.StateCommon.Back.Color1 = ThemeColors.Surface;
            compact.StateCommon.Back.Color2 = ThemeColors.Surface;

            compact.StateCommon.Border.Color1 = ThemeColors.Border;
            compact.StateCommon.Border.Color2 = ThemeColors.Border;
            compact.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            compact.StateCommon.Border.Rounding = 6;
            compact.StateCommon.Border.Width = 1;

            compact.StateCommon.Content.ShortText.Color1 =
                ThemeColors.TextPrimary;

            compact.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI", 10F);

            compact.StateCommon.Content.Padding =
     new Padding(8, 0, 8, 0);

            compact.StateActive.Border.Color1 = ThemeColors.Primary;
            compact.StateActive.Border.Color2 = ThemeColors.Primary;

            // Input dropdown button style
            var dropdown = Palette.ButtonStyles.ButtonInputControl;

            dropdown.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            dropdown.StateCommon.Border.DrawBorders = PaletteDrawBorders.None;

            // Normal
            dropdown.StateNormal.Back.Color1 = ThemeColors.Primary;
            dropdown.StateNormal.Back.Color2 = ThemeColors.Primary;

            // Hover
            dropdown.StateTracking.Back.Color1 = ThemeColors.PrimaryHover;
            dropdown.StateTracking.Back.Color2 = ThemeColors.PrimaryHover;

            // Pressed
            dropdown.StatePressed.Back.Color1 = ThemeColors.Sidebar;
            dropdown.StatePressed.Back.Color2 = ThemeColors.Sidebar;

            // Horizontal navigation tabs
            var tab = Palette.ButtonStyles.ButtonCustom3;

            // Common appearance
            tab.StateCommon.Back.Draw = InheritBool.False;

            tab.StateCommon.Border.Draw = InheritBool.True;
            tab.StateCommon.Border.DrawBorders = PaletteDrawBorders.Bottom;
            tab.StateCommon.Border.Rounding = 0;
            tab.StateCommon.Border.Width = 2;

            tab.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI", 10F);

            tab.StateCommon.Content.ShortText.TextH =
                PaletteRelativeAlign.Center;

            // Normal
            tab.StateNormal.Border.Color1 = ThemeColors.Border;
            tab.StateNormal.Border.Color2 = ThemeColors.Border;
            tab.StateNormal.Content.ShortText.Color1 =
                ThemeColors.TextSecondary;

            // Hover
            tab.StateTracking.Border.Color1 = ThemeColors.Primary;
            tab.StateTracking.Border.Color2 = ThemeColors.Primary;
            tab.StateTracking.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Pressed
            tab.StatePressed.Border.Color1 = ThemeColors.Primary;
            tab.StatePressed.Border.Color2 = ThemeColors.Primary;
            tab.StatePressed.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Selected
            tab.StateCheckedNormal.Border.Color1 = ThemeColors.Primary;
            tab.StateCheckedNormal.Border.Color2 = ThemeColors.Primary;
            tab.StateCheckedNormal.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Selected hover
            tab.StateCheckedTracking.Border.Color1 = ThemeColors.Primary;
            tab.StateCheckedTracking.Border.Color2 = ThemeColors.Primary;
            tab.StateCheckedTracking.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Selected pressed
            tab.StateCheckedPressed.Border.Color1 = ThemeColors.Primary;
            tab.StateCheckedPressed.Border.Color2 = ThemeColors.Primary;
            tab.StateCheckedPressed.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Disabled
            tab.StateDisabled.Border.Color1 = ThemeColors.Border;
            tab.StateDisabled.Border.Color2 = ThemeColors.Border;
            tab.StateDisabled.Content.ShortText.Color1 =
                ThemeColors.TextSecondary;


            // Low-profile navigation buttons
            var lowProfile = Palette.ButtonStyles.ButtonLowProfile;

            // Common appearance
            lowProfile.StateCommon.Back.Draw = InheritBool.False;
            lowProfile.StateCommon.Border.Draw = InheritBool.False;

            lowProfile.StateCommon.Content.ShortText.Font =
                new Font("Segoe UI", 10F);

            // Normal
            lowProfile.StateNormal.Content.ShortText.Color1 =
                ThemeColors.Primary;

            // Hover
            lowProfile.StateTracking.Back.Draw = InheritBool.False;
            lowProfile.StateTracking.Border.Draw = InheritBool.False;
            lowProfile.StateTracking.Content.ShortText.Color1 =
                ThemeColors.PrimaryHover;

            // Pressed
            lowProfile.StatePressed.Back.Draw = InheritBool.False;
            lowProfile.StatePressed.Border.Draw = InheritBool.False;
            lowProfile.StatePressed.Content.ShortText.Color1 =
                ThemeColors.Sidebar;

            // Apply global palette
            Manager.GlobalCustomPalette = Palette;
        }

        public static void ApplyPesoColumnFormat(
            System.Windows.Forms.DataGridViewColumn column)
        {
            if (column != null)
            {
                column.DefaultCellStyle.Format = "\"₱\"#,##0.00";
            }
        }

        public static void ApplyComparisonStyle(DataGridViewCell cell, bool? matches)
        {
            Color color = !matches.HasValue ? ThemeColors.TextSecondary
                : matches.Value ? ThemeColors.Success : ThemeColors.Warning;
            cell.Style.ForeColor = color;
            cell.Style.SelectionForeColor = color;
        }

        public static void ApplyLoanProductGridFormatting(DataGridView grid)
        {
            grid.Columns["colInterestRate"].DefaultCellStyle.Format = "0.####'%'";

            grid.Columns["colMinimumAmount"].DefaultCellStyle.Format = "₱#,##0.00";
            grid.Columns["colMaximumAmount"].DefaultCellStyle.Format = "₱#,##0.00";

            grid.CellFormatting += FormatLoanProductStatus;
        }
        private static void FormatLoanProductStatus(
    object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;

            if (grid.Columns[e.ColumnIndex].Name == "colStatus"
                && e.Value is bool isActive)
            {
                e.Value = isActive ? "Active" : "Inactive";
                e.FormattingApplied = true;
            }
        }

        public static void ApplyStatusButtonStyle(
    KryptonButton button, bool isActive)
        {
            button.ButtonStyle = isActive
                ? ButtonStyle.Custom1
                : ButtonStyle.Standalone;
        }

        public static void ApplyComboBoxStyle(KryptonComboBox comboBox)
        {
            var item = comboBox.StateTracking.Item;

            item.Back.Draw = InheritBool.True;
            item.Back.ColorStyle = PaletteColorStyle.Solid;
            item.Back.Color1 = ThemeColors.Primary;
            item.Back.Color2 = ThemeColors.Primary;

            item.Border.DrawBorders = PaletteDrawBorders.None;
            item.Content.ShortText.Color1 = Color.White;
        }

    }
}
