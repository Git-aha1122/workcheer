using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WC
{
    // ---------------- 事务分区 ----------------
    public class ListCtl
    {
        Main2 m;
        Panel root;
        TextBox input;
        Panel listHost;
        Label hint, stats;
        Panel cal;
        bool orderedConfirmed = false;
        ToolTip tip = new ToolTip();

        public ListCtl(Main2 owner) { m = owner; }

        public Panel Build()
        {
            root = new Panel();
            root.BackColor = Color.Transparent;

            input = new TextBox();
            input.SetBounds(0, 0, root.Width - 78, 26);
            input.BackColor = Color.FromArgb(96, 66, 132);
            input.ForeColor = Color.White;
            input.BorderStyle = BorderStyle.FixedSingle;
            input.Font = new Font("Microsoft YaHei UI", 9.5f);
            input.Text = "写下今天最重要的事…";
            input.GotFocus += delegate { if (input.Tag as string != "f") { input.Text = ""; input.Tag = "f"; } };
            input.Leave += delegate
            {
                if (string.IsNullOrWhiteSpace(input.Text)) { input.Text = "写下今天最重要的事…"; input.Tag = null; }
            };
            input.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { Add(); e.SuppressKeyPress = true; }
            };
            tip.SetToolTip(input, "输入一件事，回车或点「加入」。每天最多 5 件——牛马的精力有限，贪多完不成。");
            root.Controls.Add(input);

            Button add = new Button();
            add.Text = "＋ 加入";
            add.SetBounds(0, 0, 72, 26);
            add.FlatStyle = FlatStyle.Flat;
            add.FlatAppearance.BorderSize = 0;
            add.BackColor = Color.FromArgb(56, 224, 160);
            add.ForeColor = Color.FromArgb(6, 48, 31);
            add.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            add.Click += delegate { Add(); };
            root.Controls.Add(add);

            hint = new Label();
            hint.ForeColor = Color.FromArgb(255, 158, 181);
            hint.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Bold);
            hint.BackColor = Color.Transparent;
            hint.SetBounds(2, 32, root.Width - 4, 16);
            root.Controls.Add(hint);

            listHost = new Panel();
            listHost.Name = "listHost";
            listHost.BackColor = Color.Transparent;
            listHost.SetBounds(0, 52, root.Width, 208);
            root.Controls.Add(listHost);

            Button confirm = new Button();
            confirm.Name = "btnOrder";
            confirm.Text = "✅ 我已按轻重缓急排好序";
            confirm.SetBounds(0, 266, root.Width, 32);
            confirm.FlatStyle = FlatStyle.Flat;
            confirm.FlatAppearance.BorderSize = 0;
            confirm.BackColor = Color.FromArgb(255, 159, 67);
            confirm.ForeColor = Color.FromArgb(53, 34, 10);
            confirm.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            confirm.Click += delegate { ConfirmOrder(); };
            tip.SetToolTip(confirm, "排完序必须点这里确认，否则视为「许愿」不算计划。");
            root.Controls.Add(confirm);

            stats = new Label();
            stats.ForeColor = Color.FromArgb(157, 255, 176);
            stats.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
            stats.BackColor = Color.FromArgb(26, 255, 255, 255);
            stats.SetBounds(0, 306, root.Width, 24);
            stats.TextAlign = ContentAlignment.MiddleCenter;
            root.Controls.Add(stats);

            cal = new Panel();
            cal.BackColor = Color.FromArgb(22, 255, 255, 255);
            cal.SetBounds(0, 338, root.Width, 152);
            cal.Paint += PaintCal;
            root.Controls.Add(cal);
            tip.SetToolTip(cal, "淡紫色 = 当天记过事务。看着一格格变紫，就是坚持的形状。");

            Button rev = new Button();
            rev.Text = "📝 复盘昨天";
            rev.SetBounds(0, 498, (root.Width - 8) / 2, 30);
            rev.FlatStyle = FlatStyle.Flat;
            rev.FlatAppearance.BorderColor = Color.FromArgb(90, 255, 255, 255);
            rev.BackColor = Color.FromArgb(40, 255, 255, 255);
            rev.ForeColor = Color.White;
            rev.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            rev.Click += delegate { PickReview(); };
            root.Controls.Add(rev);

            Button sum = new Button();
            sum.Text = "📄 汇总导出 MD";
            sum.SetBounds((root.Width - 8) / 2 + 8, 498, (root.Width - 8) / 2, 30);
            sum.FlatStyle = FlatStyle.Flat;
            sum.FlatAppearance.BorderColor = Color.FromArgb(90, 255, 255, 255);
            sum.BackColor = Color.FromArgb(40, 255, 255, 255);
            sum.ForeColor = Color.White;
            sum.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            sum.Click += delegate { Summarize(); };
            root.Controls.Add(sum);

            Relayout();
            return root;
        }

        public void Relayout()
        {
            if (root == null || root.IsDisposed) return;
            int w = Math.Max(200, root.Width);
            input.Width = w - 82;
            foreach (Control c in root.Controls)
            {
                Button b = c as Button;
                if (b != null && b.Text.Contains("加入")) b.Left = w - 74;
                if (b != null && b.Name == "btnOrder") b.Width = w;
                if (c == hint) c.Width = w - 4;
                if (c == listHost) c.Width = w;
                if (c == stats) c.Width = w;
                if (c == cal) c.Width = w;
            }
            int half = Math.Max(80, (w - 8) / 2);
            foreach (Control c in root.Controls)
            {
                Button b = c as Button;
                if (b == null) continue;
                if (b.Text.Contains("复盘昨天")) { b.Width = half; }
                if (b.Text.Contains("汇总导出")) { b.Left = half + 8; b.Width = half; }
            }
            RefreshList();
            RefreshStats();
            if (cal != null) cal.Invalidate();
        }

        public void RefreshStats()
        {
            if (stats == null || stats.IsDisposed) return;
            stats.Text = "📒 已使用 " + m.da.UseDays + " 天 ｜ 🪙 功德 " + m.da.Merit +
                         " ｜ 🐟 摸鱼余额 " + (m.da.SlackSec >= 3600
                             ? (m.da.SlackSec / 3600.0).ToString("0.0") + " 小时"
                             : Math.Round(m.da.SlackSec / 60.0) + " 分钟");
        }

        // 月历：记过事务的日子淡紫底，今天金圈
        void PaintCal(object s, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DateTime now = DateTime.Now;
            DateTime first = new DateTime(now.Year, now.Month, 1);
            int offset = (int)first.DayOfWeek;
            int days = DateTime.DaysInMonth(now.Year, now.Month);

            using (Font f1 = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold))
            using (Font f2 = new Font("Microsoft YaHei UI", 8f))
            {
                g.DrawString(now.Year + " 年 " + now.Month + " 月", f1, Brushes.White, 10, 4);
                string[] wd = { "日", "一", "二", "三", "四", "五", "六" };
                float cw = (cal.Width - 20) / 7f;
                for (int i = 0; i < 7; i++)
                {
                    SizeF sz = g.MeasureString(wd[i], f2);
                    g.DrawString(wd[i], f2, new SolidBrush(Color.FromArgb(160, 255, 255, 255)),
                        10 + i * cw + (cw - sz.Width) / 2, 24);
                }
                float ch = 20;
                for (int d = 1; d <= days; d++)
                {
                    int cell = offset + d - 1;
                    int row = cell / 7, col = cell % 7;
                    float x = 10 + col * cw, y = 44 + row * ch;
                    string key = first.AddDays(d - 1).ToString("yyyy-MM-dd");
                    DayRec r;
                    bool has = m.da.Days.TryGetValue(key, out r) && r.Tasks.Count > 0;
                    bool today = d == now.Day;

                    if (has)
                    {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(110, 168, 130, 220)))
                        using (GraphicsPath gp = Pill(new RectangleF(x + 2, y, cw - 4, ch - 3), 6))
                            g.FillPath(b, gp);
                    }
                    Color tc = today ? Color.FromArgb(255, 209, 102) : (has ? Color.White : Color.FromArgb(170, 255, 255, 255));
                    using (Font fd = new Font("Microsoft YaHei UI", 8.5f, today ? FontStyle.Bold : FontStyle.Regular))
                    {
                        SizeF sz = g.MeasureString(d.ToString(), fd);
                        g.DrawString(d.ToString(), fd, new SolidBrush(tc), x + (cw - sz.Width) / 2, y + 2);
                    }
                    if (today)
                    {
                        using (Pen p = new Pen(Color.FromArgb(200, 255, 209, 102), 1.4f))
                            g.DrawEllipse(p, x + cw / 2 - 10, y - 1, 20, 18);
                    }
                }
            }
        }

        static GraphicsPath Pill(RectangleF r, float rad)
        {
            GraphicsPath gp = new GraphicsPath();
            float d = rad * 2;
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        DayRec Today() { return Store.Today(m.da); }

        void Add()
        {
            string t = input.Text.Trim();
            if (t.Length == 0 || t == "写下今天最重要的事…")
            {
                Flash("先写点什么再加入 ✍️");
                return;
            }
            var r = Today();
            if (r.Tasks.Count >= 5)
            {
                Flash("今日 5 件已满 · 打工人的贪心要有限度 🐴");
                return;
            }
            r.Tasks.Add(new TaskItem { Title = t });
            orderedConfirmed = false;
            m.Persist();
            input.Text = "写下今天最重要的事…";
            input.Tag = null;
            RefreshList();
            if (cal != null) cal.Invalidate();
        }

        void Move(int idx, int dir)
        {
            var r = Today();
            int j = idx + dir;
            if (j < 0 || j >= r.Tasks.Count) return;
            TaskItem tmp = r.Tasks[idx];
            r.Tasks[idx] = r.Tasks[j];
            r.Tasks[j] = tmp;
            orderedConfirmed = false;
            m.Persist();
            RefreshList();
        }

        void Del(int idx)
        {
            var r = Today();
            if (idx < 0 || idx >= r.Tasks.Count) return;
            r.Tasks.RemoveAt(idx);
            orderedConfirmed = false;
            m.Persist();
            RefreshList();
            if (cal != null) cal.Invalidate();
        }

        void ToggleDone(int idx)
        {
            var r = Today();
            if (idx < 0 || idx >= r.Tasks.Count) return;
            TaskItem it = r.Tasks[idx];
            it.Done = !it.Done;
            if (it.Done)
            {
                m.da.Merit += 1;
                m.da.SlackSec += 300;
                SoundFx.Play(4, m.cfg.FxSound);
                new FxWindow(4, null).Show();
            }
            m.Persist();
            m.UpdateSlack();
            RefreshList();
            RefreshStats();
        }

        void ConfirmOrder()
        {
            var r = Today();
            if (r.Tasks.Count < 2)
            {
                Flash("少于 2 件事，先用 ↑↓ 调整再确认");
                if (r.Tasks.Count == 1) { orderedConfirmed = true; m.Persist(); RefreshList(); }
                return;
            }
            orderedConfirmed = true;
            m.Persist();
            m.ShowToast("📌 排序已锁定", "轻重缓急已确认。第一件是今天的牛马主线任务，先把它干掉。");
            RefreshList();
        }

        void Flash(string msg)
        {
            hint.Text = msg;
            hint.ForeColor = Color.FromArgb(255, 209, 102);
            System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer();
            tm.Interval = 2600;
            tm.Tick += delegate { tm.Stop(); RefreshList(); };
            tm.Start();
        }

        void RefreshList()
        {
            if (listHost == null || listHost.IsDisposed) return;
            listHost.Controls.Clear();
            var r = Today();
            if (r.Tasks.Count == 0)
            {
                Label empty = new Label();
                empty.Text = "今天还没排任务。\n建议写满 5 件，然后按「轻重缓急」用 ↑↓ 排序。\n记住：排了序的 5 件才叫计划，没排序的叫许愿。";
                empty.ForeColor = Color.FromArgb(150, 255, 255, 255);
                empty.Font = new Font("Microsoft YaHei UI", 9f);
                empty.SetBounds(6, 10, listHost.Width - 12, 90);
                listHost.Controls.Add(empty);
            }
            for (int i = 0; i < r.Tasks.Count; i++)
                listHost.Controls.Add(Row(i, r.Tasks[i], r.Tasks.Count));

            if (orderedConfirmed)
                hint.Text = "✅ 排序已锁定（" + r.Tasks.Count + "/5）";
            else if (r.Tasks.Count > 0)
                hint.Text = "⚠ 尚未确认排序 · 请用 ↑↓ 排出轻重缓急";
            else hint.Text = "今日 5 件（0/5）";
            hint.ForeColor = orderedConfirmed ? Color.FromArgb(157, 255, 176) : Color.FromArgb(255, 158, 181);

            foreach (Control c in root.Controls)
            {
                Button b = c as Button;
                if (b != null && b.Name == "btnOrder")
                {
                    b.Enabled = !orderedConfirmed;
                    b.Text = orderedConfirmed ? "🔒 排序已锁定" : "✅ 我已按轻重缓急排好序";
                    b.BackColor = orderedConfirmed ? Color.FromArgb(40, 255, 255, 255) : Color.FromArgb(255, 159, 67);
                    b.ForeColor = orderedConfirmed ? Color.FromArgb(150, 255, 255, 255) : Color.FromArgb(53, 34, 10);
                }
            }
        }

        Control Row(int idx, TaskItem it, int count)
        {
            Panel p = new Panel();
            p.SetBounds(0, idx * 40, listHost.Width, 36);
            p.BackColor = Color.FromArgb(26, 255, 255, 255);

            Label rank = new Label();
            rank.Text = (idx + 1).ToString();
            rank.ForeColor = idx == 0 ? Color.FromArgb(255, 209, 102) : Color.FromArgb(160, 255, 255, 255);
            rank.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
            rank.BackColor = Color.Transparent;
            rank.SetBounds(6, 8, 20, 20);
            tip.SetToolTip(rank, idx == 0 ? "第 1 优先级：今天最重要的事" : "优先级 " + (idx + 1));
            p.Controls.Add(rank);

            Label txt = new Label();
            txt.Text = it.Title;
            txt.ForeColor = it.Done ? Color.FromArgb(130, 255, 255, 255) : Color.White;
            txt.Font = new Font("Microsoft YaHei UI", 9.5f, it.Done ? FontStyle.Strikeout : FontStyle.Regular);
            txt.BackColor = Color.Transparent;
            txt.SetBounds(30, 8, p.Width - 30 - 128, 20);
            p.Controls.Add(txt);

            int bx = p.Width - 124;
            Button done = MiniBtn(it.Done ? "✓" : "○", bx, delegate { ToggleDone(idx); });
            tip.SetToolTip(done, it.Done
                ? "已完成（文字上的横线＝打勾标记，不是删除）· 再点取消"
                : "点一下标记完成：文字会出现横线，同时功德 +1、摸鱼余额 +5 分钟。不是删除！");
            p.Controls.Add(done);
            Button up = MiniBtn("↑", bx + 30, delegate { Move(idx, -1); });
            tip.SetToolTip(up, "上移一位（提高优先级）");
            p.Controls.Add(up);
            Button dn = MiniBtn("↓", bx + 60, delegate { Move(idx, 1); });
            tip.SetToolTip(dn, "下移一位（降低优先级）");
            p.Controls.Add(dn);
            Button del = MiniBtn("✕", bx + 90, delegate { Del(idx); });
            tip.SetToolTip(del, "删除这件事（直接移除，无法撤销）");
            p.Controls.Add(del);
            return p;
        }

        Button MiniBtn(string t, int x, Action act)
        {
            Button b = new Button();
            b.Text = t;
            b.SetBounds(x, 6, 28, 24);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(45, 255, 255, 255);
            b.ForeColor = Color.White;
            b.Font = new Font("Microsoft YaHei UI", 9f);
            b.Click += delegate { act(); };
            return b;
        }

        // ---------- 复盘 ----------
        void PickReview()
        {
            var keys = new List<string>(m.da.Days.Keys);
            keys.Sort(StringComparer.Ordinal);
            string cand = null;
            for (int i = keys.Count - 1; i >= 0; i--)
            {
                DayRec r = m.da.Days[keys[i]];
                if (r.Tasks.Count > 0 && !r.Reviewed) { cand = keys[i]; break; }
            }
            if (cand == null)
            {
                m.ShowToast("📝 暂无待复盘", "有任务未复盘的日子会自动出现在这里。今天的任务下班后再复盘～");
                return;
            }
            OpenReview(cand);
        }

        public void OpenReview(string day)
        {
            DayRec r;
            if (!m.da.Days.TryGetValue(day, out r) || r.Tasks.Count == 0)
            {
                m.ShowToast("📝 无记录", day + " 没有事务记录。");
                return;
            }
            ReviewDlg dlg = new ReviewDlg(m, day, r);
            dlg.ShowDialog(m);
            m.Persist();
            RefreshList();
            RefreshStats();
            if (cal != null) cal.Invalidate();
        }

        // ---------- 汇总 ----------
        void Summarize()
        {
            SumDlg dlg = new SumDlg(m);
            dlg.ShowDialog(m);
            m.makeCtl.Reload();
        }
    }

    // ---------------- 复盘弹窗 ----------------
    public class ReviewDlg : Form
    {
        ToolTip tip = new ToolTip();

        public ReviewDlg(Main2 m, string day, DayRec r)
        {
            tip.AutoPopDelay = 14000;
            tip.InitialDelay = 220;
            tip.ReshowDelay = 120;
            Text = "复盘 · " + day;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = Color.FromArgb(246, 244, 252);

            Panel body = new Panel();
            body.Dock = DockStyle.Fill;
            body.AutoScroll = true;
            body.BackColor = Color.FromArgb(246, 244, 252);
            Controls.Add(body);

            int W = 560;
            int y = 14;
            Label guide = new Label();
            guide.Text = "两步完成复盘：① 点右侧按钮标记「完成 / 部分 / 未」　② 在下方输入框写一句原因或进展（选填）";
            guide.ForeColor = Color.FromArgb(90, 78, 140);
            guide.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            guide.SetBounds(14, y, W - 40, 20);
            body.Controls.Add(guide);
            y += 30;
            var rows = new List<TaskItem>();
            var statusBtns = new List<Button[]>();
            var notes = new List<TextBox>();

            for (int i = 0; i < r.Tasks.Count; i++)
            {
                TaskItem it = r.Tasks[i];
                rows.Add(it);
                Label lb = new Label();
                lb.Text = (i + 1) + ". " + it.Title;
                lb.SetBounds(14, y + 6, 170, 40);
                body.Controls.Add(lb);

                Button[] seg = new Button[3];
                string[] names = { "完成", "部分", "未" };
                for (int k = 0; k < 3; k++)
                {
                    Button b = new Button();
                    b.Text = names[k];
                    b.SetBounds(190 + k * 66, y, 60, 28);
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderColor = Color.Gray;
                    b.BackColor = (it.Status == names[k]) ? Color.FromArgb(56, 180, 120) : Color.White;
                    b.ForeColor = (it.Status == names[k]) ? Color.White : Color.FromArgb(60, 60, 70);
                    b.Tag = new object[] { names[k], i };
                    seg[k] = b;
                    body.Controls.Add(b);
                }
                statusBtns.Add(seg);

                Label nl = new Label();
                nl.Text = "📝 完成情况说明（选填 · 限 50 字）";
                nl.ForeColor = Color.FromArgb(90, 78, 140);
                nl.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
                nl.SetBounds(190, y + 32, 350, 16);
                body.Controls.Add(nl);

                TextBox nt = new TextBox();
                nt.SetBounds(190, y + 50, 350, 26);
                nt.Text = it.Note;
                nt.MaxLength = 50;
                nt.BorderStyle = BorderStyle.FixedSingle;
                nt.BackColor = Color.FromArgb(234, 229, 248);
                nt.ForeColor = Color.FromArgb(48, 42, 70);
                body.Controls.Add(nt);
                notes.Add(nt);
                tip.SetToolTip(nt,
                    "写这件事「做到哪一步了」或「为什么没做完」。\n" +
                    "例：客户临时改需求，只完成初稿。\n" +
                    "限 50 字。汇总导出的 Markdown 文档里，这句话会跟在该事项后面，供 AI 分析。");

                Label nh = new Label();
                nh.Text = "　→ 会写入汇总 MD 的该事项备注";
                nh.ForeColor = Color.FromArgb(150, 150, 170);
                nh.Font = new Font("Microsoft YaHei UI", 7.5f);
                nh.SetBounds(190, y + 78, 350, 14);
                body.Controls.Add(nh);
                y += 96;
            }

            for (int i = 0; i < statusBtns.Count; i++)
            {
                int ii = i;
                foreach (Button b in statusBtns[i])
                {
                    b.Click += delegate
                    {
                        object[] tag = (object[])b.Tag;
                        rows[ii].Status = (string)tag[0];
                        foreach (Button o in statusBtns[ii])
                        {
                            object[] t2 = (object[])o.Tag;
                            bool on = (string)t2[0] == rows[ii].Status;
                            o.BackColor = on ? Color.FromArgb(56, 180, 120) : Color.White;
                            o.ForeColor = on ? Color.White : Color.FromArgb(60, 60, 70);
                        }
                    };
                }
            }

            y += 6;
            Label l1 = new Label();
            l1.Text = "💜 心得感悟（限 100 字，一段话即可）";
            l1.SetBounds(14, y, 400, 20);
            body.Controls.Add(l1);
            TextBox feeling = new TextBox();
            feeling.SetBounds(14, y + 24, W - 40, 96);
            feeling.Multiline = true;
            feeling.ScrollBars = ScrollBars.Vertical;
            feeling.MaxLength = 100;
            feeling.Font = new Font("Microsoft YaHei UI", 10.5f);
            feeling.Text = r.Feeling;
            body.Controls.Add(feeling);
            y += 128;

            Label l2 = new Label();
            l2.Text = "⚠️ 经验教训（限 100 字，下次怎么少走弯路）";
            l2.SetBounds(14, y, 400, 20);
            body.Controls.Add(l2);
            TextBox lesson = new TextBox();
            lesson.SetBounds(14, y + 24, W - 40, 96);
            lesson.Multiline = true;
            lesson.ScrollBars = ScrollBars.Vertical;
            lesson.MaxLength = 100;
            lesson.Font = new Font("Microsoft YaHei UI", 10.5f);
            lesson.Text = r.Lesson;
            body.Controls.Add(lesson);
            y += 128;

            Button ok = new Button();
            ok.Text = "💾 提交复盘";
            ok.SetBounds(14, y, 220, 40);
            ok.FlatStyle = FlatStyle.Flat;
            ok.FlatAppearance.BorderSize = 0;
            ok.BackColor = Color.FromArgb(255, 159, 67);
            ok.ForeColor = Color.FromArgb(53, 34, 10);
            ok.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            ok.Click += delegate
            {
                bool any = false;
                foreach (var t in rows) if (!string.IsNullOrEmpty(t.Status)) any = true;
                if (!any)
                {
                    MessageBox.Show(this, "请至少给一件事标记落实情况。", "还没复盘呢",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                for (int i = 0; i < rows.Count; i++) rows[i].Note = notes[i].Text.Trim();
                r.Feeling = feeling.Text.Trim();
                r.Lesson = lesson.Text.Trim();
                r.Reviewed = true;
                r.Earned = Engine.Build(m.cfg.Salary, m.cfg.We, m.cfg.St, m.cfg.Et, m.cfg.Lunch).DayIncome;
                r.Workdays = Engine.CalcWorkdays(DateTime.Now.Year, DateTime.Now.Month, m.cfg.We);
                m.da.SlackSec += 180;
                Store.SaveData(m.da);
                m.UpdateSlack();
                DialogResult = DialogResult.OK;
                Close();
            };
            body.Controls.Add(ok);

            Button skip = new Button();
            skip.Text = "稍后再说";
            skip.SetBounds(246, y, 140, 40);
            skip.FlatStyle = FlatStyle.Flat;
            skip.DialogResult = DialogResult.Cancel;
            body.Controls.Add(skip);

            ClientSize = new Size(W, Math.Min(760, y + 96));
            Shown += delegate { Pop.Near(this, m); };
        }
    }

    // ---------------- 汇总弹窗 ----------------
    public class SumDlg : Form
    {
        public string ResultPath;
        DateTime fromD, toD;
        TextBox preview;

        public SumDlg(Main2 m)
        {
            Text = "事务汇总 · 生成 MD";
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = Color.FromArgb(246, 244, 252);
            ClientSize = new Size(600, 560);

            fromD = DateTime.Now.AddDays(-6);
            toD = DateTime.Now;

            Label l = new Label();
            l.Text = "统计区间";
            l.SetBounds(14, 14, 70, 20);
            Controls.Add(l);
            DateTimePicker f = new DateTimePicker();
            f.SetBounds(88, 12, 130, 24);
            f.Format = DateTimePickerFormat.Short;
            f.Value = fromD;
            DateTimePicker t = new DateTimePicker();
            t.SetBounds(226, 12, 130, 24);
            t.Format = DateTimePickerFormat.Short;
            t.Value = toD;
            f.ValueChanged += delegate { fromD = f.Value; Regen(m); };
            t.ValueChanged += delegate { toD = t.Value; Regen(m); };
            Controls.Add(f); Controls.Add(t);

            preview = new TextBox();
            preview.SetBounds(14, 44, 572, 380);
            preview.Multiline = true;
            preview.ReadOnly = true;
            preview.ScrollBars = ScrollBars.Vertical;
            preview.Font = new Font("Consolas", 9f);
            preview.BackColor = Color.White;
            preview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            Controls.Add(preview);

            Button save = ActBtn("💾 保存 MD", 14, 436, 130);
            save.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            save.Click += delegate { DoSave(m); };
            Button ai = ActBtn("🤖 提交给 AI", 152, 436, 150);
            ai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ai.BackColor = Color.FromArgb(88, 84, 214);
            ai.Click += delegate { DoAi(m); };
            Button cp = ActBtn("📋 复制全文", 310, 436, 130);
            cp.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cp.Click += delegate
            {
                try { Clipboard.SetText(preview.Text); cp.Text = "✓ 已复制"; } catch { }
            };
            Button close = ActBtn("关闭", 448, 436, 138);
            close.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            close.DialogResult = DialogResult.Cancel;
            Regen(m);
            Shown += delegate { Pop.Near(this, m); };
        }

        Button ActBtn(string t, int x, int y, int w)
        {
            Button b = new Button();
            b.Text = t;
            b.SetBounds(x, y, w, 38);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(56, 180, 120);
            b.ForeColor = Color.White;
            b.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            Controls.Add(b);
            return b;
        }

        void Regen(Main2 m)
        {
            if (fromD > toD) { preview.Text = "结束日期早于开始日期 🤨"; return; }
            preview.Text = Ai.BuildTasksMd(m.da, fromD, toD, m.cfg);
        }

        void DoSave(Main2 m)
        {
            try
            {
                ResultPath = Ai.SaveMd(preview.Text, "事务汇总");
                MessageBox.Show(this, "已保存到：\n" + ResultPath, "成功",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(this, "保存失败：" + ex.Message); }
        }

        void DoAi(Main2 m)
        {
            string p;
            try { p = Ai.SaveMd(preview.Text, "事务汇总"); }
            catch { p = null; }
            ResultPath = p;
            Ai.Submit(p, preview.Text, m.cfg);
            string mode = m.cfg.AiMode == "local" && !string.IsNullOrWhiteSpace(m.cfg.AiCmd) ? "本地 AI 工具" : "网页 AI";
            MessageBox.Show(this,
                "已走「" + mode + "」通道。\n\n若打开的是网页 AI：全文已自动复制，在对话框按 Ctrl+V 粘贴即可。\n文档位置：\n" + (p ?? "（未落盘）"),
                "提交完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
