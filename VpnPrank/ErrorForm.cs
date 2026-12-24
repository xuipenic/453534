using System.Drawing.Drawing2D;

namespace VpnPrank;

public sealed class ErrorForm : Form
{
    private readonly string[] errors =
    {
        "VPN NODE REJECTED  —  Код: NV-204",
        "TUNNEL HANDSHAKE FAILED  —  Код: NV-521",
        "SUBSCRIPTION CHECK ERROR  —  Код: NV-403",
        "PROXY ROUTE LOST  —  Код: NV-712",
        "GATEWAY CERTIFICATE MISMATCH  —  Код: NV-908"
    };

    public ErrorForm()
    {
        Text = "NOVA VPN — Demo error";
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        TopMost = true;
        BackColor = Color.FromArgb(24, 2, 8);
        KeyPreview = true;

        var panel = new GlassPanel
        {
            Size = new Size(820, 490),
            Location = new Point(0, 0),
            BackColor = Color.FromArgb(52, 7, 18)
        };
        Controls.Add(panel);

        var tag = new Label
        {
            Text = "NOVA VPN  /  CONNECTION ALERT",
            ForeColor = Color.FromArgb(255, 150, 155),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(48, 35)
        };
        panel.Controls.Add(tag);

        var credit = new GradientCreditLabel
        {
            Text = "by: maksim77901",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(48, 67)
        };
        panel.Controls.Add(credit);

        var heading = new Label
        {
            Text = "CONNECTION FAILED",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 30, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(48, 125)
        };
        panel.Controls.Add(heading);

        var detail = new Label
        {
            Text = errors[Random.Shared.Next(errors.Length)],
            ForeColor = Color.FromArgb(255, 125, 125),
            Font = new Font("Consolas", 15, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(52, 210)
        };
        panel.Controls.Add(detail);

        var info = new Label
        {
            Text = "Не удалось установить защищённый туннель.\nПовторите попытку позже.",
            ForeColor = Color.FromArgb(235, 215, 220),
            Font = new Font("Segoe UI", 13),
            AutoSize = true,
            Location = new Point(52, 265)
        };
        panel.Controls.Add(info);

        var demo = new Label
        {
            Text = "ДЕМО-ШУТКА — ЭТО НЕ НАСТОЯЩАЯ ОШИБКА VPN",
            ForeColor = Color.FromArgb(255, 190, 90),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(52, 365)
        };
        panel.Controls.Add(demo);

        var close = new Button
        {
            Text = "ЗАКРЫТЬ ОКНО",
            Size = new Size(220, 52),
            Location = new Point(52, 405),
            BackColor = Color.FromArgb(185, 35, 55),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        close.FlatAppearance.BorderSize = 0;
        close.Click += (_, _) => Close();
        panel.Controls.Add(close);

        void CenterPanel() => panel.Location = new Point(
            (ClientSize.Width - panel.Width) / 2,
            (ClientSize.Height - panel.Height) / 2);

        Shown += (_, _) => CenterPanel();
        Resize += (_, _) => CenterPanel();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        FormClosed += (_, _) => { if (Owner is MainForm main && !main.IsDisposed) main.Close(); };
    }

    private sealed class GlassPanel : Panel
    {
        public GlassPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using var path = RoundedRectangle(rect, 24);
            using var fill = new LinearGradientBrush(rect,
                Color.FromArgb(238, 76, 12, 32),
                Color.FromArgb(232, 27, 5, 17),
                LinearGradientMode.Vertical);
            e.Graphics.FillPath(fill, path);

            using var glow = new Pen(Color.FromArgb(90, 255, 45, 65), 7);
            e.Graphics.DrawPath(glow, path);
            using var borderBrush = new LinearGradientBrush(rect,
                Color.FromArgb(255, 95, 25, 48),
                Color.FromArgb(255, 255, 65, 65),
                LinearGradientMode.ForwardDiagonal);
            using var border = new Pen(borderBrush, 2);
            e.Graphics.DrawPath(border, path);

            using var shine = new LinearGradientBrush(
                new Rectangle(18, 10, Width - 36, 90),
                Color.FromArgb(35, 255, 255, 255),
                Color.FromArgb(0, 255, 255, 255),
                LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(shine, 18, 10, Width - 36, 90);
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    private sealed class GradientCreditLabel : Label
    {
        public GradientCreditLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            ForeColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var text = Text;
            using var brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(255, 0, 0),
                Color.FromArgb(237, 71, 0),
                LinearGradientMode.Horizontal);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center
            };
            e.Graphics.DrawString(text, Font, brush, ClientRectangle, format);
        }
    }
}
