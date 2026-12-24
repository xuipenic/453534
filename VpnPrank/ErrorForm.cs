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
        BackColor = Color.FromArgb(35, 5, 12);
        KeyPreview = true;

        var panel = new Panel
        {
            Size = new Size(760, 440),
            BackColor = Color.FromArgb(58, 10, 20)
        };
        Controls.Add(panel);

        var tag = new Label
        {
            Text = "NOVA VPN  /  CONNECTION ALERT",
            ForeColor = Color.FromArgb(255, 145, 145),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(42, 35)
        };
        panel.Controls.Add(tag);

        var heading = new Label
        {
            Text = "CONNECTION FAILED",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 30, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(42, 105)
        };
        panel.Controls.Add(heading);

        var detail = new Label
        {
            Text = errors[Random.Shared.Next(errors.Length)],
            ForeColor = Color.FromArgb(255, 125, 125),
            Font = new Font("Consolas", 15, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(46, 190)
        };
        panel.Controls.Add(detail);

        var info = new Label
        {
            Text = "Не удалось установить защищённый туннель.\nПовторите попытку позже.",
            ForeColor = Color.FromArgb(220, 205, 210),
            Font = new Font("Segoe UI", 13),
            AutoSize = true,
            Location = new Point(46, 245)
        };
        panel.Controls.Add(info);

        var demo = new Label
        {
            Text = "ДЕМО-ШУТКА — ЭТО НЕ НАСТОЯЩАЯ ОШИБКА VPN",
            ForeColor = Color.FromArgb(255, 190, 90),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(46, 330)
        };
        panel.Controls.Add(demo);

        var close = new Button
        {
            Text = "ЗАКРЫТЬ ОКНО",
            Size = new Size(220, 52),
            Location = new Point(46, 365),
            BackColor = Color.FromArgb(185, 35, 55),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        close.FlatAppearance.BorderSize = 0;
        close.Click += (_, _) => Close();
        panel.Controls.Add(close);

        void CenterPanel() => panel.Location = new Point((ClientSize.Width - panel.Width) / 2, (ClientSize.Height - panel.Height) / 2);
        Shown += (_, _) => CenterPanel();
        Resize += (_, _) => CenterPanel();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        FormClosed += (_, _) => { if (Owner is MainForm main && !main.IsDisposed) main.Close(); };
    }
}
