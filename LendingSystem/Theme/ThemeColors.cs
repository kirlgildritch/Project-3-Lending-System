using System.Drawing;

namespace LendingSystem.Theme
{
    public static class ThemeColors
    {
        // Backgrounds
        public static readonly Color Background = ColorTranslator.FromHtml("#F6F7F4");
        public static readonly Color Surface = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color Sidebar = ColorTranslator.FromHtml("#183D32");

        // Primary actions
        public static readonly Color Primary = ColorTranslator.FromHtml("#047857");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#065F46");
        public static readonly Color SelectedNavigation = ColorTranslator.FromHtml("#32634E");

        // Text
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#1F2937");
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#66736B");
        public static readonly Color TextOnPrimary = Color.White;

        // Borders
        public static readonly Color Border = ColorTranslator.FromHtml("#DFE5DD");

        // Status colors
        public static readonly Color Success = ColorTranslator.FromHtml("#15803D");
        public static readonly Color Warning = ColorTranslator.FromHtml("#A16207");
        public static readonly Color Danger = ColorTranslator.FromHtml("#B91C1C");
    }
}