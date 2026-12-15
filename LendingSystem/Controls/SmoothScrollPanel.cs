using Krypton.Toolkit;
using System.Windows.Forms;

namespace LendingSystem.Controls
{
    public class SmoothScrollPanel : KryptonPanel
    {
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            var adjusted = new HandledMouseEventArgs(
                e.Button,
                e.Clicks,
                e.X,
                e.Y,
                e.Delta / 3);

            base.OnMouseWheel(adjusted);

            if (e is HandledMouseEventArgs handled)
                handled.Handled = adjusted.Handled;
        }
    }
}