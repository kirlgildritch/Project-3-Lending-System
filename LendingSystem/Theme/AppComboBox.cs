using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Controls
{
    public class AppComboBox : KryptonComboBox
    {
        public AppComboBox()
        {
            AppTheme.ApplyComboBoxStyle(this);
        }
    }
}