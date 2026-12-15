using System.Windows.Forms;

namespace LendingSystem.Forms.Base
{
    public class BufferedForm : AppForm
    {
        private const int WS_EX_COMPOSITED = 0x02000000;

        public BufferedForm()
        {
            DoubleBuffered = true;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_COMPOSITED;
                return cp;
            }
        }
    }
}
