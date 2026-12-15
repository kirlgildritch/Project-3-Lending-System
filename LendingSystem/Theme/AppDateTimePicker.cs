using Krypton.Toolkit;

namespace LendingSystem.Controls
{
    /// <summary>
    /// Uses the standard Krypton palette for the calendar popup so calendar
    /// navigation does not call unsupported header rendering in the app palette.
    /// </summary>
    public class AppDateTimePicker : KryptonDateTimePicker
    {
        public AppDateTimePicker()
        {
            PaletteMode = PaletteMode.Microsoft365Silver;
        }
    }
}
