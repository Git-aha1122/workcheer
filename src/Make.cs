using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WC
{
    // ---------------- 创造分区 ----------------
    public class MakeCtl
    {
        Main2 m;
        Panel root;
        Label status;
        Panel clusterHost;

        public MakeCtl(Main2 owner) { m = owner; }

        public Panel Build()
        {
            root = new Panel();
            root.BackColor = Color.Transparent;

            status = new Label();
            status.ForeColor = Color.White;
            status.Font = new Font("Microsoft YaHei UI", 9f);
            status.BackColor = Color.FromArgb(30, 255, 255, 255);
            status.SetBounds(0, 0, root.Width, 46);
            status.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            status.Text = "✨ 扫描事务与心得中…";
            root.Controls.Add(status);

            clusterHost = new Panel();
            clusterHost.BackColor = Color.Transparent;
            clusterHost.SetBounds(0, 52, root.Width, 180);
            clusterHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            root.Controls.Add(clusterHost);

            Button gen = Btn("📦 生成素材包 MD", 0, 240, 158);
            gen.BackColor = Color.FromArgb(255, 159, 67);
            gen.ForeColor = Color.FromArgb(53, 34, 10);
            gen.Click += delegate { Generate(false); };
            Button go = Btn("🤖 提交 AI 创作", 166, 240, 158);
            go.BackColor = Color.FromArgb(88, 84, 214);
            go.Click += delegate { Generate(true); };
            root.Controls.Add(gen);
            root.Controls.Add(go);

            Label tip = new Label();
            tip.Text = "规则引擎会把跨天重复出现的主题自动归堆，形成可写周报、复盘帖、方法论卡片的素材簇。深度提炼请交给 AI。";
            tip.ForeColor = Color.FromArgb(140, 255, 255, 255);
            tip.Font = new Font("Microsoft YaHei UI", 8f);
            tip.BackColor = Color.Transparent;
            tip.SetBounds(0, 282, root.Width, 50);
            root.Controls.Add(tip);

            Relayout();
            return root;
        }

        Button Btn(string t, int x, int y, int w)
        {
            Button b = new Button();
            b.Text = t;
            b.SetBounds(x, y, w, 34);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.ForeColor = Color.White;
            b.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            return b;
        }

        public void Relayout()
        {
            if (root == null || root.IsDisposed) return;
            status.Width = root.Width;
            clusterHost.Width = root.Width;
            foreach (Control c in root.Controls)
            {
                Label l = c as Label;
                if (l != null && l != status) l.Width = root.Width;
            }
            RefreshClusters();
        }

        public void Reload() { RefreshClusters(); }

        List<Creative.Cluster> last = new List<Creative.Cluster>();

        void RefreshClusters()
        {
            if (clusterHost == null || clusterHost.IsDisposed) return;
            last = Creative.Mine(m.da, DateTime.Now.AddDays(-13), DateTime.Now);
            clusterHost.Controls.Clear();
            clusterHost.Height = Math.Max(60, Math.Min(6, last.Count) * 46 + 10);
            int by = clusterHost.Bottom + 8;
            foreach (Control c in root.Controls)
            {
                Button b = c as Button;
                if (b != null && (b.Text.Contains("生成素材包") || b.Text.Contains("提交 AI"))) b.Top = by;
                Label lb = c as Label;
                if (lb != null && lb != status && lb.Text.StartsWith("规则引擎")) lb.Top = by + 42;
            }
            if (last.Count == 0)
            {
                Label l = new Label();
                l.Text = "暂未沉淀出素材簇。多记几天「今日 5 件」和心得，主题会自动浮出来。";
                l.ForeColor = Color.FromArgb(150, 255, 255, 255);
                l.BackColor = Color.Transparent;
                l.SetBounds(6, 8, clusterHost.Width - 12, 40);
                clusterHost.Controls.Add(l);
            }
            for (int i = 0; i < last.Count && i < 6; i++)
            {
                Creative.Cluster c = last[i];
                Panel p = new Panel();
                p.SetBounds(0, i * 46, clusterHost.Width, 42);
                p.BackColor = Color.FromArgb(26, 255, 255, 255);
                Label t = new Label();
                t.Text = "🧩 " + c.Tag;
                t.ForeColor = Color.FromArgb(255, 209, 102);
                t.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
                t.BackColor = Color.Transparent;
                t.SetBounds(10, 4, 200, 18);
                Label d = new Label();
                d.Text = "命中 " + c.Hits + " 次 · 跨 " + c.Days + " 天";
                d.ForeColor = Color.FromArgb(170, 255, 255, 255);
                d.Font = new Font("Microsoft YaHei UI", 8f);
                d.BackColor = Color.Transparent;
                d.SetBounds(10, 23, p.Width - 20, 14);
                p.Controls.Add(t);
                p.Controls.Add(d);
                clusterHost.Controls.Add(p);
            }
            if (last.Count > 0)
                status.Text = "✨ 发现 " + last.Count + " 组可创造素材 · 近两周记录已串联";
            else
                status.Text = "✨ 素材库待积累 · 事务与心得越写，素材越准";
        }

        public void CheckCreative(bool force)
        {
            if (!m.cfg.CreativeOn) return;
            var cs = Creative.Mine(m.da, DateTime.Now.AddDays(-13), DateTime.Now);
            string fp = Creative.Fingerprint(cs);
            if (cs.Count >= 2 && fp != m.da.CreativeSeen)
            {
                m.da.CreativeSeen = fp;
                m.da.CreativeLog.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " 素材簇 " + cs.Count + " 组：" +
                                     cs[0].Tag + (cs.Count > 1 ? " 等" : ""));
                if (m.da.CreativeLog.Count > 60) m.da.CreativeLog.RemoveRange(0, m.da.CreativeLog.Count - 60);
                Store.SaveData(m.da);
                if (force) RefreshClusters();
                m.BeginInvoke((Action)delegate
                {
                    m.ShowToast("💡 存在可创造素材",
                        "检测到 " + cs.Count + " 组跨天主题（如「" + cs[0].Tag + "」）已沉淀成型。\n" +
                        "去「创造」页一键生成素材包，喂给 AI 就能出周报 / 复盘帖 / 分享选题。");
                });
            }
        }

        void Generate(bool toAi)
        {
            if (last.Count == 0)
            {
                m.ShowToast("📦 还没有素材", "先在「事务」页记几天今日 5 件和心得，素材会自动浮现。");
                return;
            }
            string md = Ai.BuildCreativeMd(m.da, DateTime.Now.AddDays(-13), DateTime.Now);
            string path = null;
            try { path = Ai.SaveMd(md, "创造素材包"); } catch { }
            if (toAi)
            {
                Ai.Submit(path, md, m.cfg);
                m.ShowToast("🤖 已提交 AI", "素材包已走" + (m.cfg.AiMode == "local" ? "本地 AI" : "网页 AI") +
                            "通道，全文已复制，直接粘贴即可。\n" + (path ?? ""));
            }
            else
            {
                m.ShowToast("📦 素材包已生成", "已保存到：\n" + (path ?? "（保存失败）") + "\n\n可在「设置 → AI 通道」配置后一键提交分析。");
            }
        }
    }

    // ---------------- 提醒弹窗（必须点收到） ----------------
    public class RemindDlg : Form
    {
        Form mainRef;
        public RemindDlg(Main2 m, string text, int fxIdx)
        {
            mainRef = m;
            string fxName = fxIdx >= 0 && fxIdx < Fun.EFFECTS.Length ? Fun.EFFECTS[fxIdx].Name : "";
            Text = "上班鼓励器";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            Font = new Font("Microsoft YaHei UI", 10f);
            int w = 430, h = 220;
            ClientSize = new Size(w, h);

            Label big = new Label();
            big.Text = "⏰ 到点啦";
            big.ForeColor = Color.FromArgb(255, 209, 102);
            big.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold);
            big.TextAlign = ContentAlignment.MiddleCenter;
            big.BackColor = Color.Transparent;
            big.SetBounds(0, 24, w, 30);
            Controls.Add(big);

            Label body = new Label();
            body.Text = text;
            body.ForeColor = Color.White;
            body.Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold);
            body.TextAlign = ContentAlignment.MiddleCenter;
            body.BackColor = Color.Transparent;
            body.SetBounds(28, 64, w - 56, 56);
            Controls.Add(body);

            Label sub = new Label();
            Engine.Status st = Engine.Build(m.cfg.Salary, m.cfg.We, m.cfg.St, m.cfg.Et, m.cfg.Lunch);
            sub.Text = "当前已赚 ¥" + Engine.FmtMoney(st.MoneyNow, m.cfg.Digits) + " 元 ｜ 特效：" + fxName;
            sub.ForeColor = Color.FromArgb(170, 255, 255, 255);
            sub.Font = new Font("Microsoft YaHei UI", 9f);
            sub.TextAlign = ContentAlignment.MiddleCenter;
            sub.BackColor = Color.Transparent;
            sub.SetBounds(0, 124, w, 18);
            Controls.Add(sub);

            Button ok = new Button();
            ok.Text = "✅ 收到";
            ok.SetBounds(w / 2 - 90, 156, 180, 44);
            ok.FlatStyle = FlatStyle.Flat;
            ok.FlatAppearance.BorderSize = 0;
            ok.BackColor = Color.FromArgb(56, 224, 160);
            ok.ForeColor = Color.FromArgb(6, 48, 31);
            ok.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            ok.Click += delegate { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(ok);
            AcceptButton = ok;

            Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, w - 1, h - 1);
                int d = 32;
                using (System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    gp.AddArc(r.X, r.Y, d, d, 180, 90);
                    gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    gp.CloseFigure();
                    Region = new Region(gp);
                    using (System.Drawing.Drawing2D.LinearGradientBrush lg = new System.Drawing.Drawing2D.LinearGradientBrush(
                        r, Color.FromArgb(43, 30, 87), Color.FromArgb(123, 63, 143), 55f))
                        e.Graphics.FillPath(lg, gp);
                    using (Pen p = new Pen(Color.FromArgb(120, 255, 209, 102), 2))
                        e.Graphics.DrawPath(p, gp);
                }
            };
            Shown += delegate
            {
                Pop.Near(this, mainRef);
                Win32.Fade(this, 236);
            };
        }
    }
}
