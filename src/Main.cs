using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WC
{
    public partial class Main2 : Form
    {
        public static readonly string AppVer = "2.1.1";
        public static readonly Color CardBg = Color.FromArgb(28, 255, 255, 255);

        public Cfg cfg;
        public Data da;
        System.Windows.Forms.Timer clock;
        NotifyIcon tray;

        Panel root, head, pgEnc, pgTask, pgMake;
        Label lblMoney, lblDate, lblLeft, lblHoli, lblBanWei, lblVer, lblTitle;
        Panel barBack, barFore;
        Label[] tabs = new Label[3];
        Panel tabBar;
        ListCtl taskCtl;
        internal MakeCtl makeCtl;

        bool expanded = true;
        int tabIdx = 0;
        const int W_FULL = 340, W_MINI = 150;

        DateTime nextRemind = DateTime.Now;
        bool remindBusy = false;
        bool offWorkAsked = false;
        string offWorkDay = "";
        int outCount = 0;
        internal int DlgOpen = 0;

        public Main2()
        {
            cfg = Store.LoadCfg();
            da = Store.LoadData();

            Text = "上班鼓励器";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            MaximizeBox = false;
            BackColor = Color.FromArgb(43, 30, 87);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            AutoScaleMode = AutoScaleMode.None;
            TopMost = false;

            expanded = cfg.Pinned;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int x = cfg.WinX > 0 ? cfg.WinX : wa.Right - (expanded ? W_FULL : W_MINI) - 10;
            int y = cfg.WinY > 0 ? cfg.WinY : wa.Top + 10;

            root = new Panel();
            root.Dock = DockStyle.Fill;
            root.BackColor = Color.FromArgb(43, 30, 87);
            root.Paint += PaintBg;
            Controls.Add(root);

            BuildHead();
            BuildEnc();
            BuildTabs();
            taskCtl = new ListCtl(this);
            pgTask = taskCtl.Build();
            root.Controls.Add(pgTask);
            makeCtl = new MakeCtl(this);
            pgMake = makeCtl.Build();
            root.Controls.Add(pgMake);

            Size = new Size(expanded ? W_FULL : W_MINI, TargetHeight());
            Location = new Point(Math.Max(wa.Left, x), Math.Max(wa.Top + 6, y));
            ApplyMode(false);

            BuildTray();

            clock = new System.Windows.Forms.Timer();
            clock.Interval = 100;
            clock.Tick += OnTickFrame;
            clock.Start();

            Shown += OnShownOnce;
            FormClosing += OnExitSave;
        }

        int TargetHeight()
        {
            if (!expanded) return 152;
            return Math.Min(700, Screen.PrimaryScreen.WorkingArea.Height - 60);
        }

        static readonly Color BG1 = Color.FromArgb(43, 30, 87);
        static readonly Color BG2 = Color.FromArgb(74, 42, 114);
        static readonly Color BG3 = Color.FromArgb(123, 63, 143);

        void PaintBg(object s, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Color.FromArgb(1, 2, 3));
            Rectangle r = new Rectangle(0, 0, root.Width - 1, root.Height - 1);
            using (GraphicsPath gp = Round(r, 16))
            {
                Region = new Region(gp);
                using (LinearGradientBrush b = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(3, root.Width), Math.Max(3, root.Height)), BG1, BG3, LinearGradientMode.Vertical))
                {
                    ColorBlend cb = new ColorBlend(3);
                    cb.Colors = new Color[] { BG1, BG2, BG3 };
                    cb.Positions = new float[] { 0f, 0.45f, 1f };
                    b.InterpolationColors = cb;
                    e.Graphics.FillPath(b, gp);
                }
                using (Pen p = new Pen(Color.FromArgb(80, 255, 255, 255)))
                    e.Graphics.DrawPath(p, gp);
            }
        }

        static GraphicsPath Round(Rectangle r, int rad)
        {
            GraphicsPath gp = new GraphicsPath();
            int d = rad * 2;
            if (d > r.Height) d = r.Height;
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        // ---------- 头部 ----------
        void BuildHead()
        {
            head = new Panel();
            head.BackColor = Color.FromArgb(46, 255, 255, 255);
            head.SetBounds(8, 8, W_FULL - 16, 32);
            head.MouseDown += DragWindow;

            lblTitle = new Label();
            lblTitle.Text = "💪 上班鼓励器";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.SetBounds(24, 7, 120, 18);
            lblTitle.MouseDown += DragWindow;
            head.Controls.Add(lblTitle);

            lblVer = new Label();
            lblVer.Text = "v" + AppVer;
            lblVer.ForeColor = Color.FromArgb(160, 255, 255, 255);
            lblVer.Font = new Font("Microsoft YaHei UI", 7.5f);
            lblVer.BackColor = Color.Transparent;
            lblVer.SetBounds(146, 9, 60, 16);
            lblVer.MouseDown += DragWindow;
            head.Controls.Add(lblVer);

            Button bs = HeadBtn("⚙", "bS", W_FULL - 16 - 62);
            bs.Click += delegate { OpenCfg(); };
            Button bm = HeadBtn("▾", "bM", W_FULL - 16 - 32);
            bm.Click += delegate { cfg.Pinned = false; Store.SaveCfg(cfg); SetExpanded(!expanded, true); };
            head.Controls.Add(bs);
            head.Controls.Add(bm);
            root.Controls.Add(head);
        }

        Button HeadBtn(string t, string name, int left)
        {
            Button b = new Button();
            b.Text = t;
            b.Name = name;
            b.SetBounds(left, 4, 24, 24);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(60, 255, 255, 255);
            b.ForeColor = Color.White;
            b.Font = new Font("Microsoft YaHei UI", 9f);
            b.Cursor = Cursors.Hand;
            return b;
        }

        void DragWindow(object s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            Win32.Drag(this);
        }

        void BuildTabs()
        {
            tabBar = new Panel();
            tabBar.BackColor = Color.Transparent;
            tabBar.SetBounds(8, head.Bottom + 6, W_FULL - 16, 28);
            string[] names = new string[] { "🔥 鼓励", "📌 事务", "✨ 创造" };
            for (int i = 0; i < 3; i++)
            {
                Label lb = new Label();
                lb.Text = names[i];
                lb.ForeColor = Color.White;
                lb.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
                lb.TextAlign = ContentAlignment.MiddleCenter;
                int w = (tabBar.Width - 12) / 3;
                lb.SetBounds(i * (w + 6), 2, w, 24);
                lb.Cursor = Cursors.Hand;
                int idx = i;
                lb.Click += delegate { SwitchTab(idx); };
                tabs[i] = lb;
                tabBar.Controls.Add(lb);
            }
            root.Controls.Add(tabBar);
            PaintTabs();
        }

        void PaintTabs()
        {
            for (int i = 0; i < 3; i++)
                tabs[i].BackColor = i == tabIdx ? Color.FromArgb(72, 255, 255, 255) : Color.FromArgb(24, 255, 255, 255);
        }

        void SwitchTab(int i)
        {
            tabIdx = i;
            PaintTabs();
            ApplyMode(true);
        }

        // ---------- 伸缩 ----------
        public void SetExpanded(bool ex, bool save)
        {
            if (ex == expanded) return;
            expanded = ex;
            cfg.Collapsed = !ex;
            if (save) Store.SaveCfg(cfg);
            if (!ex) tabIdx = 0;
            int keepRight = Right;
            Size = new Size(ex ? W_FULL : W_MINI, TargetHeight());
            Left = keepRight - Width;   // 贴右边不跳动
            ApplyMode(true);
            KeepInScreen();
            root.Invalidate();
        }

        void ApplyMode(bool refresh)
        {
            head.SetBounds(8, 8, (expanded ? W_FULL : W_MINI) - 16, 32);
            lblTitle.Text = expanded ? "💪 上班鼓励器" : "💪";
            lblVer.Visible = expanded;
            foreach (Control c in head.Controls)
            {
                Button b = c as Button;
                if (b == null) continue;
                if (b.Name == "bM") { b.Text = expanded ? "▾" : "◂"; b.Left = head.Width - 32; }
                else if (b.Name == "bS") b.Left = head.Width - 62;
            }
            tabBar.Visible = expanded;
            pgTask.Visible = expanded && tabIdx == 1;
            pgMake.Visible = expanded && tabIdx == 2;
            if (!expanded)
            {
                pgEnc.Visible = false;
                MiniMode();
                return;
            }
            if (miniHost != null && !miniHost.IsDisposed) miniHost.Visible = false;
            int top = tabBar.Bottom + 6;
            int h = Math.Max(120, Height - top - 8);
            pgEnc.Visible = tabIdx == 0;
            pgEnc.SetBounds(8, top, W_FULL - 16, h);
            pgTask.SetBounds(8, top, W_FULL - 16, h);
            pgMake.SetBounds(8, top, W_FULL - 16, h);
            if (refresh)
            {
                LayoutEnc();
                taskCtl.Relayout();
                makeCtl.Relayout();
            }
        }

        // 收起态：右上角小条（今日已赚 + 离下班 + 节日）
        Panel miniHost;
        Label miniMoney, miniLeft, miniHoli;
        void MiniMode()
        {
            if (miniHost == null || miniHost.IsDisposed)
            {
                miniHost = new Panel();
                miniHost.BackColor = Color.FromArgb(30, 255, 255, 255);
                miniHost.SetBounds(6, head.Bottom + 4, W_MINI - 12, 108);
                miniMoney = new Label();
                miniMoney.ForeColor = Color.FromArgb(255, 214, 110);
                miniMoney.Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold);
                miniMoney.TextAlign = ContentAlignment.MiddleCenter;
                miniMoney.BackColor = Color.Transparent;
                miniMoney.SetBounds(2, 8, miniHost.Width - 4, 24);
                miniLeft = new Label();
                miniLeft.ForeColor = Color.FromArgb(124, 231, 255);
                miniLeft.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
                miniLeft.TextAlign = ContentAlignment.MiddleCenter;
                miniLeft.BackColor = Color.Transparent;
                miniLeft.SetBounds(2, 42, miniHost.Width - 4, 20);
                miniHoli = new Label();
                miniHoli.ForeColor = Color.FromArgb(255, 158, 181);
                miniHoli.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
                miniHoli.TextAlign = ContentAlignment.MiddleCenter;
                miniHoli.BackColor = Color.Transparent;
                miniHoli.SetBounds(2, 70, miniHost.Width - 4, 34);
                miniHost.Controls.Add(miniMoney);
                miniHost.Controls.Add(miniLeft);
                miniHost.Controls.Add(miniHoli);
                root.Controls.Add(miniHost);
            }
            miniHost.Visible = true;
            miniHost.BringToFront();
        }

        void KeepInScreen()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(Math.Min(Math.Max(Location.X, wa.Left), wa.Right - Width),
                                 Math.Min(Math.Max(Location.Y, wa.Top), wa.Bottom - Height));
        }

        // ---------- 托盘 ----------
        void BuildTray()
        {
            tray = new NotifyIcon();
            tray.Text = "上班鼓励器 v" + AppVer;
            try { tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { tray.Icon = SystemIcons.Application; }
            tray.Visible = true;
            ContextMenu cm = new ContextMenu();
            cm.MenuItems.Add(Visible ? "隐藏到托盘" : "显示窗口", delegate { if (Visible) Hide(); else { Show(); Activate(); } });
            cm.MenuItems.Add("钉住完整面板", delegate { cfg.Pinned = !cfg.Pinned; Store.SaveCfg(cfg); SetExpanded(cfg.Pinned, true); });
            cm.MenuItems.Add("设置", delegate { OpenCfg(); });
            cm.MenuItems.Add("今日人设签", delegate { FortuneDlg(); });
            cm.MenuItems.Add("求夸夸", delegate { PraiseDlg(); });
            cm.MenuItems.Add("-");
            cm.MenuItems.Add("退出", delegate { Store.SaveCfg(cfg); Store.SaveData(da); tray.Visible = false; Application.Exit(); });
            tray.ContextMenu = cm;
            tray.DoubleClick += delegate { Show(); Activate(); };
        }

        // ---------- 每帧 ----------
        void OnTickFrame(object s, EventArgs e)
        {
            HoverCheck();

            Engine.Status st = Engine.Build(cfg.Salary, cfg.We, cfg.St, cfg.Et, cfg.Lunch);
            string money = "¥" + Engine.FmtMoney(st.MoneyNow, cfg.Digits);
            if (lblMoney != null) lblMoney.Text = money;
            if (miniMoney != null && miniMoney.Visible) miniMoney.Text = money;
            string d = st.Now.Month + "月" + st.Now.Day + "日 " + Engine.WD[(int)st.Now.DayOfWeek];
            if (lblDate != null) lblDate.Text = d;
            if (barFore != null && barBack != null && st.TotalWorkSec > 0)
            {
                double pct = st.State == "off" ? 1 : st.ElapsedSec / st.TotalWorkSec;
                barFore.Width = Math.Max(1, (int)((barBack.Width - 2) * Math.Min(1, pct)));
            }
            string left;
            if (st.Rest) left = "自由 🎉";
            else if (st.State == "pre") left = "未上班";
            else if (st.State == "lunch") left = "午休中";
            else if (st.State == "over") left = "已下班";
            else left = Engine.FmtDur(st.RemainSec);
            if (lblLeft != null) lblLeft.Text = left;
            if (miniLeft != null && miniLeft.Visible) miniLeft.Text = left;

            if (lblHoli != null) lblHoli.Text = st.HoliName.Length > 0 ? st.HoliDays + " 天后 " + st.HoliName : "—";
            if (miniHoli != null && miniHoli.Visible)
                miniHoli.Text = st.HoliName.Length > 0 ? "距" + st.HoliName + " " + st.HoliDays + " 天" : "—";

            if (lblBanWei != null)
                lblBanWei.Text = st.Rest ? "班味已洗 🚿" : "班味 " + BanPct(st) + "%　" + Fun.Tip();

            TryRemind(st);
            TryOffWork(st);
        }

        // 悬停展开 / 离开收起（钉住时不收起；有弹窗时冻结）
        void HoverCheck()
        {
            if (cfg.Pinned || DlgOpen > 0) return;
            bool inZone = Bounds.Contains(Cursor.Position);
            if (inZone)
            {
                outCount = 0;
                if (!expanded) SetExpanded(true, false);
            }
            else if (expanded)
            {
                if (++outCount > 10) { outCount = 0; SetExpanded(false, false); }
            }
        }

        int BanPct(Engine.Status st)
        {
            if (st.TotalWorkSec <= 0) return 0;
            return (int)Math.Round(Math.Min(100, st.ElapsedSec / st.TotalWorkSec * 100));
        }

        // ---------- 唯一一条自定义提醒 ----------
        void TryRemind(Engine.Status st)
        {
            if (!cfg.RemindOn || remindBusy) return;
            if (st.State != "work") return;
            if (DateTime.Now < nextRemind) return;
            remindBusy = true;
            nextRemind = DateTime.Now.AddMinutes(Math.Max(1, cfg.RemindMin));
            da.LastRemind = DateTime.Now;
            Store.SaveData(da);
            ShowRemind(cfg.RemindText);
            remindBusy = false;
        }

        public void ShowRemind(string text)
        {
            SoundFx.Play(cfg.FxIdx, cfg.FxSound);
            FxWindow fx = new FxWindow(cfg.FxIdx, null);
            fx.Show();
            RemindDlg dlg = new RemindDlg(this, text, cfg.FxIdx);
            DlgOpen++;
            dlg.FormClosed += delegate { DlgOpen--; };
            dlg.ShowDialog(this);
        }

        // ---------- 下班复盘触发 ----------
        void TryOffWork(Engine.Status st)
        {
            string today = Engine.FmtKey(DateTime.Now);
            if (offWorkDay != today) { offWorkDay = today; offWorkAsked = false; }
            if (offWorkAsked || st.State != "over") return;
            DayRec r = Store.Today(da);
            if (r.Tasks.Count == 0 || r.Reviewed) return;
            offWorkAsked = true;
            BeginInvoke((Action)delegate
            {
                bool yes = AskDlg.Ask(this, "📝 下班复盘",
                    "已到下班点，今天排的 " + r.Tasks.Count + " 件事还没复盘。\n现在花 1 分钟记录落实情况与心得吗？",
                    "现在就写", "稍后再说");
                if (yes) { cfg.Pinned = true; SetExpanded(true, true); SwitchTab(1); taskCtl.OpenReview(today); }
            });
        }

        void OnShownOnce(object s, EventArgs e)
        {
            string today = Engine.FmtKey(DateTime.Now);
            if (da.LastUseDay != today)
            {
                da.UseDays++;
                da.LastUseDay = today;
            }
            Store.Today(da);
            da.FortuneDay = today;
            Store.SaveData(da);
            if (taskCtl != null) taskCtl.RefreshStats();
            if (Store.FirstRun)
            {
                BeginInvoke((Action)delegate
                {
                    ShowToast("👋 欢迎来到上班鼓励器 v" + AppVer,
                        "先在设置里填月薪与上下班时间，收入就开始按秒跳动。\n\n🔥 鼓励：搞钱 + 情绪价值｜📌 事务：今日 5 件 + 复盘｜✨ 创造：素材沉淀\n默认收起成小条，鼠标移上去展开；拖标题可移动。");
                    OpenCfg();
                });
                return;
            }
            CheckYesterday();
            makeCtl.CheckCreative(false);
        }

        void CheckYesterday()
        {
            string y = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
            DayRec r;
            if (da.Days.TryGetValue(y, out r) && !r.Reviewed && r.Tasks.Count > 0)
            {
                BeginInvoke((Action)delegate
                {
                    bool yes = AskDlg.Ask(this, "📝 昨日复盘",
                        "昨天排的 " + r.Tasks.Count + " 件事还没复盘。\n现在补一份落实情况与心得感悟吗？",
                        "现在补写", "今天不补");
                    if (yes) { cfg.Pinned = true; SetExpanded(true, true); SwitchTab(1); taskCtl.OpenReview(y); }
                });
            }
        }

        void OnExitSave(object s, FormClosingEventArgs e)
        {
            cfg.WinX = Location.X;
            cfg.WinY = Location.Y;
            cfg.Collapsed = !expanded;
            Store.SaveCfg(cfg);
            Store.SaveData(da);
            if (tray != null) tray.Visible = false;
        }

        void OpenCfg()
        {
            CfgForm f = new CfgForm(this);
            DlgOpen++;
            f.FormClosed += delegate { DlgOpen--; };
            f.ShowDialog(this);
            ApplyMode(true);
        }

        public Cfg Config { get { return cfg; } }
        public Data Da { get { return da; } }
        public void Persist() { Store.SaveCfg(cfg); Store.SaveData(da); }
        public void AfterCfgSaved()
        {
            nextRemind = DateTime.Now.AddMinutes(Math.Max(1, cfg.RemindMin));
            remindBusy = false;
            if (taskCtl != null) taskCtl.Relayout();
            if (makeCtl != null) makeCtl.Relayout();
        }
        public void GoTask() { cfg.Pinned = true; SetExpanded(true, true); SwitchTab(1); }
        public void GoMake() { cfg.Pinned = true; SetExpanded(true, true); SwitchTab(2); }
    }
}
