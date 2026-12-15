using System.Drawing;
using System.Windows.Forms;

namespace LendingSystem.Forms.Base
{
    /// <summary>
    /// Provides the shared application icon for all top-level windows.
    /// </summary>
    public class AppForm : Form
    {
        private static readonly Icon ApplicationIcon =
            Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;

        public AppForm()
        {
            Icon = ApplicationIcon;
        }
    }
}
