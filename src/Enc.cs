using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WC
{
    public partial class Main2
    {
        Label lblSlack, lblUnit;

        void BuildEnc()
        {
            pgEnc = new Panel();
            pgEnc.BackColor = Color.Transparent;

            Panel money = CardBox();
            money.SetBounds(0, 0, W_FULL - 16, 92);
            Label lab = Cap("今 日 已 赚");
            lab.SetBounds(0, 8, money.Width, 16);
            money.Controls.Add(lab);
            lblMoney = new Label();
            lblMoney.Text = "¥0.000";
            lblMoney.ForeColor = Color.FromArgb(255, 214, 110);
            lblMoney.Font = new Font("Microsoft YaHei UI", 26f, FontStyle.Bold);
            lblMoney.TextAlign = ContentAlignment.MiddleCenter;
            lblMoney.BackColor = Color.Transparent;
            lblMoney.SetBounds(2, 28, money.Width - 4, 44);
            money.Controls.Add(lblMoney);
            lblUnit = new Label();
            lblUnit.Text = "元 · 每 0.1 秒跳动";
            lblUnit.ForeColor = Color.FromArgb(150, 255, 255, 255);
            lblUnit.Font = new Font("Microsoft YaHei UI", 8f);
            lblUnit.TextAlign = ContentAlignment.MiddleCenter;
            lblUnit.BackColor = Color.Transparent;
            lblUnit.SetBounds(0, 72, money.Width, 14);
            money.Controls.Add(lblUnit);
            pgEnc.Controls.Add(money);

            Panel info = CardBox();
            info.SetBounds(0, 98, W_FULL - 16, 52);
            lblDate = new Label();
            lblDate.ForeColor = Color.White;
            lblDate.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            lblDate.BackColor = Color.Transparent;
            lblDate.SetBounds(12, 6, 200, 18);
            info.Controls.Add(lblDate);
            lblBanWei = new Label();
            lblBanWei.ForeColor = Color.FromArgb(255, 158, 181);
            lblBanWei.Font = new Font("Microsoft YaHei UI", 8.5f);
            lblBanWei.BackColor = Color.Transparent;
            lblBanWei.SetBounds(12, 27, info.Width - 24, 16);
            info.Controls.Add(lblBanWei);
            pgEnc.Controls.Add(info);

            barBack = new Panel();
            barBack.BackColor = Color.FromArgb(45, 255, 255, 255);
            barBack.SetBounds(12, 4, W_FULL - 40, 6);
            barFore = new Panel();
            barFore.BackColor = Color.FromArgb(56, 224, 160);
            barFore.SetBounds(1, 1, 10, 4);
            barBack.Controls.Add(barFore);
            Panel barCard = CardBox();
            barCard.SetBounds(0, 156, W_FULL - 16, 14);
            barCard.Controls.Add(barBack);
            pgEnc.Controls.Add(barCard);

            Panel g = new Panel();
            g.BackColor = Color.Transparent;
            g.SetBounds(0, 176, W_FULL - 16, 56);
            int cw = (g.Width - 8) / 2;
            Panel c1 = CardBox();
            c1.SetBounds(0, 0, cw, 56);
            c1.Controls.Add(CapOf("离 下 班"));
            Panel c2 = CardBox();
            c2.SetBounds(cw + 8, 0, cw, 56);
            c2.Controls.Add(CapOf("下 个 节 日"));
            lblLeft = BigVal(Color.FromArgb(255, 209, 102));
            lblLeft.SetBounds(10, 26, cw - 18, 22);
            c1.Controls.Add(lblLeft);
            lblHoli = BigVal(Color.FromArgb(124, 231, 255));
            lblHoli.SetBounds(10, 26, cw - 18, 22);
            c2.Controls.Add(lblHoli);
            g.Controls.Add(c1);
            g.Controls.Add(c2);
            pgEnc.Controls.Add(g);

            Panel act = new Panel();
            act.BackColor = Color.Transparent;
            act.SetBounds(0, 238, W_FULL - 16, 38);
            Button b1 = Pill("🫧 求夸夸"); b1.Left = 0; b1.Width = act.Width / 2 - 4;
            b1.Click += delegate { PraiseDlg(); };
            Button b2 = Pill("🐴 今日人设"); b2.Left = act.Width / 2 + 4; b2.Width = act.Width / 2 - 4;
            b2.Click += delegate { FortuneDlg(); };
            act.Controls.Add(b1);
            act.Controls.Add(b2);
            pgEnc.Controls.Add(act);

            Panel slack = CardBox();
            slack.SetBounds(0, 282, W_FULL - 16, 44);
            lblSlack = new Label();
            lblSlack.ForeColor = Color.FromArgb(157, 255, 176);
            lblSlack.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            lblSlack.BackColor = Color.Transparent;
            lblSlack.SetBounds(12, 5, slack.Width - 24, 18);
            slack.Controls.Add(lblSlack);
            Label sl2 = new Label();
            sl2.Text = "🐟 摸鱼余额 · 完成待办与午休都会赚回自由";
            sl2.ForeColor = Color.FromArgb(140, 255, 255, 255);
            sl2.Font = new Font("Microsoft YaHei UI", 7.5f);
            sl2.BackColor = Color.Transparent;
            sl2.SetBounds(12, 25, slack.Width - 24, 14);
            slack.Controls.Add(sl2);
            pgEnc.Controls.Add(slack);

            root.Controls.Add(pgEnc);
            LayoutEnc();
            UpdateSlack();
        }

        Label BigVal(Color c)
        {
            Label l = new Label();
            l.ForeColor = c;
            l.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            l.BackColor = Color.Transparent;
            return l;
        }

        Label CapOf(string t)
        {
            Label l = Cap(t);
            l.SetBounds(12, 6, 100, 14);
            return l;
        }

        Label Cap(string t)
        {
            Label l = new Label();
            l.Text = t;
            l.ForeColor = Color.FromArgb(150, 255, 255, 255);
            l.Font = new Font("Microsoft YaHei UI", 8f);
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.BackColor = Color.Transparent;
            return l;
        }

        Panel CardBox()
        {
            Panel p = new Panel();
            p.BackColor = CardBg;
            return p;
        }

        Button Pill(string text)
        {
            Button b = new Button();
            b.Text = text;
            b.Height = 36;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(58, 255, 255, 255);
            b.ForeColor = Color.White;
            b.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            return b;
        }

        void LayoutEnc()
        {
            if (pgEnc == null) return;
            int y = 0;
            foreach (Control c in pgEnc.Controls)
            {
                c.SetBounds(0, y, W_FULL - 16, c.Height);
                y += c.Height + 6;
            }
        }

        public void UpdateSlack()
        {
            if (lblSlack == null) return;
            double h = da.SlackSec / 3600.0;
            lblSlack.Text = h >= 1 ? h.ToString("0.0") + " 小时（理直气壮）"
                                   : Math.Round(da.SlackSec / 60.0) + " 分钟";
        }

        void PraiseDlg()
        {
            SoundFx.Play(2, cfg.FxSound);
            new FxWindow(2, null).Show();
            ShowToast("夸夸模式", Fun.Praise());
            da.SlackSec += 60;
            Store.SaveData(da);
            UpdateSlack();
        }

        // 今日人设签：每天抽一个自嘲角色（烤肠/哭哭马/全脂牛马…），纯娱乐，与「求夸夸」不同——
        // 人设签是"今天我是哪种打工人"的身份玩笑，求夸夸是"被骂了来安慰我"。
        void FortuneDlg()
        {
            Fun.Fortune f = Fun.PickFortune(DateTime.Now.ToString("yyyy-MM-dd"));
            da.Fortune = f.Name + "｜" + f.Tag + "｜" + f.Body;
            Store.SaveData(da);
            ShowToast("🐴 今日人设：「" + f.Name + "」· " + f.Tag, f.Body);
        }

        public void ShowToast(string title, string body)
        {
            ToastForm t = new ToastForm(title, body);
            t.TopMost = true;
            Pop.Near(t, this);
            DlgOpen++;
            t.FormClosed += delegate { DlgOpen--; };
            t.Show();
        }
    }

    // 轻量气泡（8 秒或点击关闭）
    public class ToastForm : Form
    {
        public ToastForm(string title, string body)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            int w = 430, h = 160;

            Label t = new Label();
            t.Text = title;
            t.ForeColor = Color.FromArgb(255, 209, 102);
            t.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            t.BackColor = Color.Transparent;
            t.SetBounds(20, 16, w - 40, 26);
            Label b = new Label();
            b.Text = body;
            b.ForeColor = Color.White;
            b.BackColor = Color.Transparent;
            b.SetBounds(20, 50, w - 40, h - 100);
            Button ok = new Button();
            ok.Text = "收到，情绪 +1";
            ok.SetBounds(w / 2 - 72, h - 42, 144, 30);
            ok.FlatStyle = FlatStyle.Flat;
            ok.FlatAppearance.BorderSize = 0;
            ok.BackColor = Color.FromArgb(255, 159, 67);
            ok.ForeColor = Color.FromArgb(53, 34, 10);
            ok.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            ok.Click += delegate { Close(); };
            Controls.Add(t); Controls.Add(b); Controls.Add(ok);
            Size = new Size(w, h);
            Paint += PaintBg;
            MouseDown += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left && e.Y < 46) Win32.Drag(this);
            };
            Shown += delegate { Win32.Fade(this, 240); };
            Timer tm = new Timer();
            tm.Interval = 8000;
            tm.Tick += delegate { tm.Stop(); Close(); };
            tm.Start();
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
                using (LinearGradientBrush lg = new LinearGradientBrush(r, Color.FromArgb(43, 30, 87), Color.FromArgb(123, 63, 143), 60f))
                    e.Graphics.FillPath(lg, gp);
                using (Pen p = new Pen(Color.FromArgb(90, 255, 255, 255)))
                    e.Graphics.DrawPath(p, gp);
            }
        }
    }
}
