using LendingSystem.Theme;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LendingSystem.Controls
{
    public sealed class AccountMenuButton : Button
    {
        private readonly ContextMenuStrip _menu = new ContextMenuStrip();
        private readonly ToolStripLabel _header = new ToolStripLabel();
        private readonly ToolStripMenuItem _password = new ToolStripMenuItem("Change Password");
        private readonly ToolStripMenuItem _signOut = new ToolStripMenuItem("Sign Out");
        private readonly Font _nameFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font _roleFont = new Font("Segoe UI", 9F);
        private string _name = "Account";
        private string _role = "";
        private string _initials = "";

        public event EventHandler ChangePasswordRequested;
        public event EventHandler SignOutRequested;

        public AccountMenuButton()
        {
            AccessibleRole = AccessibleRole.ButtonMenu;
            AccessibleName = "Account menu";
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = ThemeColors.Background;
            FlatAppearance.MouseDownBackColor = ThemeColors.Border;
            BackColor = ThemeColors.Surface;

            _menu.AutoSize = false;
            _menu.ShowImageMargin = false;
            _menu.BackColor = ThemeColors.Surface;
            _menu.Renderer = new AccountMenuRenderer(_signOut);
            _menu.Items.AddRange(new ToolStripItem[] {
                _header, new ToolStripSeparator(), _password, new ToolStripSeparator(), _signOut
            });
            _header.AutoSize = _password.AutoSize = _signOut.AutoSize = false;
            _header.Margin = Padding.Empty;
            _header.Paint += (sender, e) => DrawAccount(e.Graphics, _header.Size, false);
            _password.Click += (sender, e) => ChangePasswordRequested?.Invoke(this, e);
            _signOut.Click += (sender, e) => SignOutRequested?.Invoke(this, e);
            _menu.Closing += MenuClosing;
            _menu.Closed += (sender, e) => Invalidate();
        }

        public void SetAccount(string name, string role, string initials)
        {
            _name = name;
            _role = role;
            _initials = initials;
            _header.AccessibleName = $"{name}, {role}";
            _header.ToolTipText = name;
            AccessibleName = $"Account menu for {name}, {role}";
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (_menu.Visible)
            {
                _menu.Close();
                return;
            }

            _menu.Font = Font;
            _header.Size = new Size(Width - _menu.Padding.Horizontal, Height);
            _password.Size = _signOut.Size = new Size(Width, Font.Height + 24);
            _menu.Size = new Size(Width, _menu.GetPreferredSize(Size.Empty).Height);
            _menu.Show(this, new Point(Width, Height), ToolStripDropDownDirection.BelowLeft);
            Invalidate();
        }

        private void MenuClosing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            // Let a second click on this button close the menu in OnClick.
            if (e.CloseReason == ToolStripDropDownCloseReason.AppClicked &&
                ClientRectangle.Contains(PointToClient(MousePosition)))
                e.Cancel = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawAccount(e.Graphics, ClientSize, true);
        }

        private void DrawAccount(Graphics graphics, Size size, bool showArrow)
        {
            int unit = Font.Height;
            int middle = size.Height / 2;
            int diameter = Math.Min(unit * 2, size.Height - 4);
            if (diameter <= 0)
                return;

            var avatar = new Rectangle(unit / 2, middle - diameter / 2, diameter, diameter);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var fill = new SolidBrush(ThemeColors.Primary))
                graphics.FillEllipse(fill, avatar);

            const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine |
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(graphics, _initials, Font, avatar, ThemeColors.TextOnPrimary,
                flags | TextFormatFlags.HorizontalCenter);
            int left = avatar.Right + unit / 2;
            int width = size.Width - left - (showArrow ? 2 * unit : unit / 2);
            TextRenderer.DrawText(graphics, _name, _nameFont,
                new Rectangle(left, middle - _nameFont.Height, width, _nameFont.Height),
                ThemeColors.TextPrimary, flags);
            TextRenderer.DrawText(graphics, _role, _roleFont,
                new Rectangle(left, middle + 1, width, _roleFont.Height), ThemeColors.TextSecondary, flags);

            if (showArrow)
            {
                int x = size.Width - unit;
                int offset = _menu.Visible ? -2 : 2;
                using (var pen = new Pen(ThemeColors.Primary, 2))
                    graphics.DrawLines(pen, new[] { new Point(x - 5, middle - offset),
                        new Point(x, middle + offset), new Point(x + 5, middle - offset) });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _menu.Dispose();
                _nameFont.Dispose();
                _roleFont.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class AccountMenuRenderer : ToolStripRenderer
        {
            private readonly ToolStripItem _signOut;

            internal AccountMenuRenderer(ToolStripItem signOut)
            {
                _signOut = signOut;
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                e.Graphics.Clear(e.Item.Selected ? ThemeColors.Background : ThemeColors.Surface);
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                bool signOut = e.Item == _signOut;
                e.TextColor = e.Item.Selected
                    ? (signOut ? ThemeColors.Danger : ThemeColors.Primary)
                    : ThemeColors.TextPrimary;
                int gutter = e.TextFont.Height * 7 / 2;
                using (var icons = new Font("Segoe MDL2 Assets", 12F))
                    TextRenderer.DrawText(e.Graphics, signOut ? "\uF3B1" : "\uE72E", icons,
                        new Rectangle(0, 0, gutter, e.Item.Height), e.TextColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.TextRectangle = new Rectangle(gutter, 0, e.Item.Width - gutter, e.Item.Height);
                base.OnRenderItemText(e);
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                using (var pen = new Pen(ThemeColors.Border))
                    e.Graphics.DrawLine(pen, 12, e.Item.Height / 2, e.Item.Width - 12, e.Item.Height / 2);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                ControlPaint.DrawBorder(e.Graphics, e.ToolStrip.ClientRectangle, ThemeColors.Border,
                    ButtonBorderStyle.Solid);
            }
        }
    }
}
