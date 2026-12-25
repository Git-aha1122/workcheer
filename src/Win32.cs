using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WC
{
    public static class Win32
    {
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
        [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h, int key, byte alpha, int flag);
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern int SendMessage(IntPtr h, int Msg, int W, int L);

        const int GWL_EXSTYLE = -20;
        const int WS_EX_LAYERED = 0x80000;
        const int LWA_ALPHA = 0x2;
        const int WM_NCLBUTTONDOWN = 0xA1;
        const int HTCAPTION = 0x2;

        /// <summary>整窗半透明（背景透出，文字仍可清晰阅读）</summary>
        public static void Fade(Form f, byte alpha)
        {
            try
            {
                int ex = GetWindowLong(f.Handle, GWL_EXSTYLE);
                SetWindowLong(f.Handle, GWL_EXSTYLE, ex | WS_EX_LAYERED);
                SetLayeredWindowAttributes(f.Handle, 0, alpha, LWA_ALPHA);
            }
            catch { }
        }

        public static void Drag(Form f)
        {
            try { ReleaseCapture(); SendMessage(f.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0); } catch { }
        }
    }

    // 自绘确认框：可定位、可半透明，避免压住主画面
    public class AskDlg : Form
    {
        public bool Confirmed;

        public AskDlg(string title, string body, string yes, string no)
        {
            Confirmed = false;
            Text = title;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = Color.FromArgb(43, 30, 87);
            int w = 400, h = 196;
            ClientSize = new Size(w, h);

            Label t = new Label();
            t.Text = title;
            t.ForeColor = Color.FromArgb(255, 209, 102);
            t.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            t.BackColor = Color.Transparent;
            t.SetBounds(20, 16, w - 40, 24);
            Label b = new Label();
            b.Text = body;
            b.ForeColor = Color.White;
            b.BackColor = Color.Transparent;
            b.SetBounds(20, 48, w - 40, 84);

            Button y = new Button();
            y.Text = yes;
            y.SetBounds(20, h - 52, (w - 52) / 2, 34);
            y.FlatStyle = FlatStyle.Flat;
            y.FlatAppearance.BorderSize = 0;
            y.BackColor = Color.FromArgb(255, 159, 67);
            y.ForeColor = Color.FromArgb(53, 34, 10);
            y.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            y.Click += delegate { Confirmed = true; Close(); };

            Button n = new Button();
            n.Text = no;
            n.SetBounds(32 + (w - 52) / 2, h - 52, (w - 52) / 2, 34);
            n.FlatStyle = FlatStyle.Flat;
            n.FlatAppearance.BorderColor = Color.FromArgb(140, 255, 255, 255);
            n.BackColor = Color.FromArgb(70, 255, 255, 255);
            n.ForeColor = Color.White;
            n.Click += delegate { Confirmed = false; Close(); };

            Controls.Add(t); Controls.Add(b); Controls.Add(y); Controls.Add(n);
            AcceptButton = y; CancelButton = n;
            Paint += PaintBg;
            MouseDown += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left && e.Y < 44) Win32.Drag(this);
            };
            Shown += delegate { Win32.Fade(this, 246); };
        }

        void PaintBg(object s, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            int d = 28;
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddArc(r.X, r.Y, d, d, 180, 90);
                gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                gp.CloseFigure();
                Region = new Region(gp);
                using (LinearGradientBrush lg = new LinearGradientBrush(r,
                    Color.FromArgb(43, 30, 87), Color.FromArgb(123, 63, 143), 60f))
                    e.Graphics.FillPath(lg, gp);
                using (Pen p = new Pen(Color.FromArgb(120, 255, 209, 102), 2))
                    e.Graphics.DrawPath(p, gp);
            }
        }

        public static bool Ask(Form main, string title, string body, string yes, string no)
        {
            AskDlg d = new AskDlg(title, body, yes, no);
            if (main != null) Pop.Near(d, main);
            else d.StartPosition = FormStartPosition.CenterScreen;
            d.ShowDialog(main);
            return d.Confirmed;
        }
    }

    // 弹窗定位：优先放在主画面左侧，其次右侧，都不够才居中偏下，总之不压住主画面
    public static class Pop
    {
        public static void Near(Form dlg, Form main)
        {
            try
            {
                Screen sc = main != null ? Screen.FromControl(main) : Screen.PrimaryScreen;
                Rectangle wa = sc.WorkingArea;
                dlg.StartPosition = FormStartPosition.Manual;

                int ml = main != null ? main.Left : wa.Right;
                int mr = main != null ? main.Right : wa.Right;
                int y = main != null ? main.Top : wa.Top + 40;
                if (y + dlg.Height > wa.Bottom - 8) y = Math.Max(wa.Top + 8, wa.Bottom - dlg.Height - 8);

                int left = ml - dlg.Width - 14;
                int right = mr + 14;
                bool fitsLeft = left >= wa.Left + 8;
                bool fitsRight = right + dlg.Width <= wa.Right - 8;

                int x;
                if (fitsLeft) x = left;
                else if (fitsRight) x = right;
                else x = Math.Max(wa.Left + 8, Math.Min(wa.Right - dlg.Width - 8, wa.Left + (wa.Width - dlg.Width) / 2));

                dlg.Location = new Point(x, y);
            }
            catch
            {
                dlg.StartPosition = FormStartPosition.CenterScreen;
            }
        }
    }
}
