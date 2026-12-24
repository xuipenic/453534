using System.Drawing.Drawing2D;

namespace VpnPrank;

public sealed class MainForm : Form
{
    private readonly Label status = new();
    private readonly Button connect = new();
    private readonly System.Windows.Forms.Timer errorTimer = new();
    private readonly Random random = new();
    private bool errorShown;

    public MainForm()
    {
        Text = "NOVA VPN";
        BackColor = Color.FromArgb(8, 13, 27);
        ForeColor = Color.White;
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        KeyPreview = true;

        var header = new Label
        {
            Text = "NOVA VPN  •  SECURE CONNECTION",
            ForeColor = Color.FromArgb(125, 190, 255),
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(42, 34)
        };
        Controls.Add(header);

        var exit = new Button
        {
            Text = "✕  ВЫХОД",
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(35, 45, 65),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Size = new Size(120, 42),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        exit.FlatAppearance.BorderSize = 0;
        exit.Location = new Point(ClientSize.Width - 155, 25);
        exit.Click += (_, _) => Close();
        Controls.Add(exit);
        Resize += (_, _) => exit.Location = new Point(ClientSize.Width - 155, 25);

        var title = new Label
        {
            Text = "Ваше соединение под защитой",
            ForeColor = Color.White,
            Font = new Font("Segoe UI",  thirtyTwo(), FontStyle.Bold),
            AutoSize = true
        };
        Controls.Add(title);

        var subtitle = new Label
        {
            Text = "Выберите виртуальную локацию и запустите демо-подключение.",
            ForeColor = Color.FromArgb(155, 170, 195),
            Font = new Font("Segoe UI", 13),
            AutoSize = true
        };
        Controls.Add(subtitle);

        var location = new Label
        {
            Text = "◉   Нидерланды — Amsterdam  |  DEMO NODE",
            ForeColor = Color.FromArgb(115, 205, 255),
            BackColor = Color.FromArgb(19, 29, 49),
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(390, 58)
        };
        Controls.Add(location);

        connect.Text = "ПОДКЛЮЧИТЬСЯ";
        connect.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        connect.ForeColor = Color.White;
        connect.BackColor = Color.FromArgb(35, 115, 235);
        connect.FlatStyle = FlatStyle.Flat;
        connect.FlatAppearance.BorderSize = 0;
        connect.Size = new Size(300, 64);
        connect.Click += StartDemo;
        Controls.Add(connect);

        status.Text = "●  ОЖИДАНИЕ ПОДКЛЮЧЕНИЯ";
        status.ForeColor = Color.FromArgb(130, 155, 185);
        status.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        status.AutoSize = true;
        Controls.Add(status);

        var note = new Label
        {
            Text = "ШУТОЧНЫЙ DEMO-ЭКРАН • НЕ ПОДКЛЮЧАЕТ VPN И НЕ МЕНЯЕТ НАСТРОЙКИ СЕТИ",
            ForeColor = Color.FromArgb(105, 120, 145),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            AutoSize = true
        };
        Controls.Add(note);

        void LayoutContent()
        {
            title.Location = new Point((ClientSize.Width - title.Width) / 2, ClientSize.Height / 2 - 190);
            subtitle.Location = new Point((ClientSize.Width - subtitle.Width) / 2, title.Bottom + 18);
            location.Location = new Point((ClientSize.Width - location.Width) / 2, subtitle.Bottom + 45);
            connect.Location = new Point((ClientSize.Width - connect.Width) / 2, location.Bottom + 28);
            status.Location = new Point((ClientSize.Width - status.Width) / 2, connect.Bottom + 28);
            note.Location = new Point((ClientSize.Width - note.Width) / 2, ClientSize.Height - 42);
        }
        Shown += (_, _) => LayoutContent();
        Resize += (_, _) => LayoutContent();

        errorTimer.Tick += (_, _) =>
        {
            errorTimer.Stop();
            if (!IsDisposed && !errorShown)
            {
                errorShown = true;
                new ErrorForm().Show(this);
                status.Text = "●  ДЕМО-СБОЙ СОЕДИНЕНИЯ";
                status.ForeColor = Color.OrangeRed;
            }
        };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private static float thirtyTwo() => 32f;

    private void StartDemo(object? sender, EventArgs e)
    {
        if (errorShown || errorTimer.Enabled) return;
        connect.Enabled = false;
        connect.Text = "ПОДКЛЮЧЕНИЕ...";
        status.Text = "●  ПРОВЕРКА УЗЛА • ИМИТАЦИЯ";
        status.ForeColor = Color.FromArgb(255, 190, 80);
        errorTimer.Interval = random.Next(20_000, 30_001);
        errorTimer.Start();
    }
}
