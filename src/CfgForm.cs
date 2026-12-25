using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WC
{
    public class CfgForm : Form
    {
        Main2 m;
        NumericUpDown numSalary, numLunch, numMin, numDigits;
        ComboBox cbWe, cbSt, cbEt, cbFx, cbAiMode, cbUrl;
        TextBox txtRemind, txtCmd;
        CheckBox chkRemind, chkSound, chkAuto, chkCreative;
        Label preview;
        ToolTip tip = new ToolTip();

        const int CW = 540;

        public CfgForm(Main2 owner)
        {
            m = owner;
            Text = "上班鼓励器 · 设置 v" + Main2.AppVer;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            StartPosition = FormStartPosition.Manual;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = Color.FromArgb(246, 244, 252);
            MinimumSize = new Size(460, 420);
            ClientSize = new Size(CW, 620);

            // 可滚动容器，内容再长也不会被裁掉
            Panel body = new Panel();
            body.Dock = DockStyle.Fill;
            body.AutoScroll = true;
            body.BackColor = Color.FromArgb(246, 244, 252);
            Controls.Add(body);

            tip.AutoPopDelay = 12000;
            tip.InitialDelay = 250;
            tip.ReshowDelay = 120;

            int y = 16;
            y = Sec(body, y, "💰 鼓励 · 收入计算");
            y = RowNum(body, y, "月薪（元）", out numSalary, 0, 2000000, (int)m.cfg.Salary, 100,
                "税前月薪。软件按「月薪 ÷ 当月实际计薪天数」算出日薪，再按秒跳动。");
            y = RowCb(body, y, "休息制度", out cbWe,
                new string[] { "双休（周六日休）", "单休（周日休）", "全年无休" }, m.cfg.We,
                "影响当月计薪天数：单休比双休多算 4 天左右上班，日薪会相应变低。");
            y = RowCb(body, y, "上班点", out cbSt, Times(), Idx(m.cfg.St, 9), null);
            y = RowCb(body, y, "下班点", out cbEt, Times(), Idx(m.cfg.Et, 18), null);
            y = RowNum(body, y, "午休（小时）", out numLunch, 0, 4, (int)m.cfg.Lunch, 1,
                "午休时段不计入「离下班倒计时」，但收入照常跳动。");
            y = RowNum(body, y, "金额小数位", out numDigits, 1, 6, m.cfg.Digits, 1,
                "默认 3 位，例如 ¥131.532。");

            y += 8;
            y = Sec(body, y, "🔔 唯一提醒（全软件只保留这一条，可随时修改）");
            chkRemind = new CheckBox();
            chkRemind.Text = "开启定时鼓励";
            chkRemind.Checked = m.cfg.RemindOn;
            chkRemind.SetBounds(16, y, 240, 22);
            body.Controls.Add(chkRemind);
            y += 28;

            y = RowText(body, y, "提醒内容", out txtRemind, m.cfg.RemindText,
                "到点弹窗显示的这句话，写什么都行，例如「起来接杯水」「该摸鱼 5 分钟了」。");
            y = RowNum(body, y, "间隔（分钟）", out numMin, 1, 600, m.cfg.RemindMin, 5,
                "每隔多久提醒一次。默认 60 分钟，只在上班时段触发。");

            Label lfx = new Label();
            lfx.Text = "庆祝特效";
            lfx.SetBounds(16, y + 4, 84, 18);
            body.Controls.Add(lfx);
            cbFx = new ComboBox();
            cbFx.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFx.SetBounds(104, y, 400, 24);
            foreach (Fun.Effect fe in Fun.EFFECTS) cbFx.Items.Add(fe.Name + " — " + fe.Desc);
            cbFx.SelectedIndex = Math.Max(0, Math.Min(m.cfg.FxIdx, Fun.EFFECTS.Length - 1));
            cbFx.SelectedIndexChanged += delegate
            {
                if (cbFx.SelectedIndex >= 0) TestFx(cbFx.SelectedIndex);
            };
            tip.SetToolTip(cbFx, "选中即试听试看该特效。提醒到点时，屏幕会放这个特效 + 弹出「收到」确认框。");
            body.Controls.Add(cbFx);
            y += 30;

            chkSound = new CheckBox();
            chkSound.Text = "提醒时播放音效（均不超过 3 秒）";
            chkSound.Checked = m.cfg.FxSound;
            chkSound.SetBounds(16, y, 320, 22);
            body.Controls.Add(chkSound);
            y += 30;

            y = Sec(body, y, "🤖 AI 通道（可选，不配也能用）");
            Label hint0 = new Label();
            hint0.Text = "作用：软件把你的事务记录生成一份 Markdown 文档后，可以让 AI 帮你分析总结。\n" +
                         "不懂 AI 也没关系 —— 选「网页 AI」，点「提交给 AI」时软件会自动打开一个 AI 聊天网页，\n" +
                         "同时把文档内容复制好，你到了网页里按一下 Ctrl+V（粘贴）再回车就行。";
            hint0.ForeColor = Color.FromArgb(90, 78, 140);
            hint0.Font = new Font("Microsoft YaHei UI", 8.5f);
            hint0.SetBounds(16, y, CW - 40, 52);
            body.Controls.Add(hint0);
            y += 56;

            y = RowCb(body, y, "通道", out cbAiMode,
                new string[] { "网页 AI（推荐·最简单）", "本地 AI 工具（进阶）" },
                m.cfg.AiMode == "local" ? 1 : 0,
                "网页 AI：打开在线聊天站，内容已自动复制，粘贴即用。\n本地 AI：调用你自己安装的命令行工具，需要会写命令。");
            // AI 网址（下拉可编辑）
            Label lu = new Label();
            lu.Text = "AI 网址";
            lu.SetBounds(16, y + 4, 84, 18);
            body.Controls.Add(lu);
            cbUrl = new ComboBox();
            cbUrl.SetBounds(104, y, 400, 24);
            cbUrl.Items.AddRange(new object[] {
                "https://chat.deepseek.com/", "https://yiyan.baidu.com/", "https://tongyi.aliyun.com/qianwen/",
                "https://kimi.moonshot.cn/", "https://chatglm.cn/", "https://doubao.com/" });
            cbUrl.Text = m.cfg.AiUrl;
            tip.SetToolTip(cbUrl, "你想用的 AI 网页地址，可从列表选，也可直接改。\n「提交给 AI」时会自动打开这个网址。");
            body.Controls.Add(cbUrl);
            y += 32;

            Label lc = new Label();
            lc.Text = "本地命令";
            lc.SetBounds(16, y + 4, 84, 18);
            body.Controls.Add(lc);
            txtCmd = new TextBox();
            txtCmd.SetBounds(104, y, 400, 24);
            txtCmd.Text = m.cfg.AiCmd;
            tip.SetToolTip(txtCmd,
                "只在选「本地 AI 工具」时才需要填，普通用户留空即可。\n" +
                "%FILE% 代表生成的文档路径，例如：\n  ollama run qwen2.5 < \"%FILE%\"\n  myai.exe \"%FILE%\"");
            body.Controls.Add(txtCmd);
            y += 28;
            Label lh = new Label();
            lh.Text = "留空即可。填了本地命令后若执行失败，会自动改用网页通道。";
            lh.ForeColor = Color.FromArgb(140, 140, 160);
            lh.Font = new Font("Microsoft YaHei UI", 8f);
            lh.SetBounds(104, y, 400, 18);
            body.Controls.Add(lh);
            y += 26;

            chkCreative = new CheckBox();
            chkCreative.Text = "自动检测「可创造素材」并提醒";
            chkCreative.Checked = m.cfg.CreativeOn;
            chkCreative.SetBounds(16, y, 360, 22);
            tip.SetToolTip(chkCreative, "事务与心得积累几天后，软件发现跨天重复的主题，会提示你可以产出周报或文章素材。");
            body.Controls.Add(chkCreative);
            y += 32;

            y = Sec(body, y, "⚙️ 系统");
            chkAuto = new CheckBox();
            chkAuto.Text = "随电脑开机自动启动（仅当前用户，无需管理员权限）";
            chkAuto.Checked = IsAutoRun();
            chkAuto.SetBounds(16, y, 480, 22);
            body.Controls.Add(chkAuto);
            y += 28;

            CheckBox chkPin = new CheckBox();
            chkPin.Text = "钉住完整面板（不勾选则默认收起，鼠标移到卡片上才展开）";
            chkPin.Checked = m.cfg.Pinned;
            chkPin.SetBounds(16, y, 500, 22);
            tip.SetToolTip(chkPin, "取消勾选后，屏幕右上角只显示「今日已赚」小条，鼠标移上去自动展开完整面板。");
            body.Controls.Add(chkPin);
            chkPin.CheckedChanged += delegate { m.cfg.Pinned = chkPin.Checked; };
            y += 32;

            preview = new Label();
            preview.ForeColor = Color.FromArgb(70, 60, 120);
            preview.BackColor = Color.FromArgb(232, 228, 246);
            preview.SetBounds(16, y, CW - 40, 48);
            preview.TextAlign = ContentAlignment.MiddleLeft;
            body.Controls.Add(preview);
            y += 58;

            Button save = BigBtn(body, "💾 保存设置", 16, y, 240);
            save.BackColor = Color.FromArgb(255, 159, 67);
            save.ForeColor = Color.FromArgb(53, 34, 10);
            save.Click += delegate { DoSave(chkPin.Checked); };
            Button open = BigBtn(body, "📂 打开导出目录", 268, y, 236);
            open.BackColor = Color.White;
            open.ForeColor = Color.FromArgb(70, 60, 120);
            open.FlatAppearance.BorderColor = Color.FromArgb(190, 186, 210);
            open.Click += delegate
            {
                try { System.Diagnostics.Process.Start("explorer.exe", Ai.ExportDir); } catch { }
            };
            y += 48;

            Label foot = new Label();
            foot.Text = "保存后立即生效，无需重启。数据只存在你自己的电脑上。";
            foot.ForeColor = Color.FromArgb(140, 140, 160);
            foot.Font = new Font("Microsoft YaHei UI", 8f);
            foot.SetBounds(16, y, CW - 40, 18);
            body.Controls.Add(foot);

            foreach (Control c in body.Controls)
            {
                ComboBox cb = c as ComboBox;
                if (cb != null) cb.SelectedIndexChanged += delegate { Up(); };
                NumericUpDown nu = c as NumericUpDown;
                if (nu != null) nu.ValueChanged += delegate { Up(); };
            }
            Up();

            Shown += delegate
            {
                Pop.Near(this, m);
                // 尽量占满主画面左侧可用高度，避免内容被裁
                try
                {
                    Rectangle wa = Screen.FromControl(m).WorkingArea;
                    int h = Math.Min(wa.Height - 24, Math.Max(460, body.PreferredSize.Height + 24));
                    if (Height > wa.Height - 12) Size = new Size(Width, wa.Height - 24);
                }
                catch { }
            };
        }

        Button BigBtn(Panel host, string t, int x, int y, int w)
        {
            Button b = new Button();
            b.Text = t;
            b.SetBounds(x, y, w, 40);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(56, 180, 120);
            b.ForeColor = Color.White;
            b.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            host.Controls.Add(b);
            return b;
        }

        int Sec(Panel host, int y, string t)
        {
            Label l = new Label();
            l.Text = t;
            l.ForeColor = Color.FromArgb(70, 60, 120);
            l.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            l.SetBounds(16, y, CW - 40, 22);
            host.Controls.Add(l);
            return y + 28;
        }

        int RowNum(Panel host, int y, string label, out NumericUpDown num, int min, int max, int val, int inc, string help)
        {
            Label l = new Label();
            l.Text = label;
            l.SetBounds(16, y + 4, 84, 18);
            host.Controls.Add(l);
            num = new NumericUpDown();
            num.Minimum = min;
            num.Maximum = max;
            num.Increment = inc;
            num.Value = Math.Min(max, Math.Max(min, val));
            num.SetBounds(104, y, 130, 24);
            if (help != null) tip.SetToolTip(num, help);
            host.Controls.Add(num);
            return y + 32;
        }

        int RowCb(Panel host, int y, string label, out ComboBox cb, string[] items, int sel, string help)
        {
            Label l = new Label();
            l.Text = label;
            l.SetBounds(16, y + 4, 84, 18);
            host.Controls.Add(l);
            cb = new ComboBox();
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Items.AddRange(items);
            cb.SelectedIndex = Math.Min(sel, items.Length - 1);
            cb.SetBounds(104, y, 240, 24);
            if (help != null) tip.SetToolTip(cb, help);
            host.Controls.Add(cb);
            return y + 32;
        }

        int RowText(Panel host, int y, string label, out TextBox tb, string val, string help)
        {
            Label l = new Label();
            l.Text = label;
            l.SetBounds(16, y + 4, 84, 18);
            host.Controls.Add(l);
            tb = new TextBox();
            tb.SetBounds(104, y, 400, 24);
            tb.Text = val ?? "";
            if (help != null) tip.SetToolTip(tb, help);
            host.Controls.Add(tb);
            return y + 32;
        }

        string[] Times()
        {
            var l = new System.Collections.Generic.List<string>();
            for (int h = 5; h <= 23; h++) { l.Add(h.ToString("00") + ":00"); l.Add(h.ToString("00") + ":30"); }
            return l.ToArray();
        }

        int Idx(string hm, int defH)
        {
            int h = Engine.ParseClock(hm, defH * 3600);
            return Math.Max(0, Math.Min(Times().Length - 1, (h / 60 - 5 * 60) / 30));
        }

        void TestFx(int i)
        {
            try
            {
                SoundFx.Play(i, chkSound.Checked);
                new FxWindow(i, null).Show();
            }
            catch { }
        }

        void Up()
        {
            Cfg c = new Cfg();
            c.Salary = (double)numSalary.Value;
            c.We = cbWe.SelectedIndex < 0 ? 0 : cbWe.SelectedIndex;
            c.St = cbSt.SelectedIndex < 0 ? "09:00" : (string)cbSt.Items[cbSt.SelectedIndex];
            c.Et = cbEt.SelectedIndex < 0 ? "18:00" : (string)cbEt.Items[cbEt.SelectedIndex];
            c.Lunch = (double)numLunch.Value;
            Engine.Status st = Engine.Build(c.Salary, c.We, c.St, c.Et, c.Lunch);
            preview.Text = "按当前输入测算：本月计薪 " + st.Workdays + " 天 ｜ 今日工资 ¥" +
                           Engine.FmtMoney(st.DayIncome, 2) + " ｜ 每秒约 " +
                           Engine.FmtMoney(st.DayIncome / 86400.0, 5) + " 元 ｜ 下个节日 " +
                           (st.HoliName.Length > 0 ? st.HoliName + " " + st.HoliDays + " 天后" : "—");
        }

        void DoSave(bool pinned)
        {
            m.cfg.Salary = (double)numSalary.Value;
            m.cfg.We = cbWe.SelectedIndex < 0 ? 0 : cbWe.SelectedIndex;
            m.cfg.St = cbSt.SelectedIndex < 0 ? "09:00" : (string)cbSt.Items[cbSt.SelectedIndex];
            m.cfg.Et = cbEt.SelectedIndex < 0 ? "18:00" : (string)cbEt.Items[cbEt.SelectedIndex];
            m.cfg.Lunch = (double)numLunch.Value;
            m.cfg.Digits = (int)numDigits.Value;
            m.cfg.RemindOn = chkRemind.Checked;
            m.cfg.RemindText = string.IsNullOrWhiteSpace(txtRemind.Text) ? "满 1 小时啦，可以抽支烟 🚬" : txtRemind.Text.Trim();
            m.cfg.RemindMin = (int)numMin.Value;
            m.cfg.FxIdx = cbFx.SelectedIndex < 0 ? 0 : cbFx.SelectedIndex;
            m.cfg.FxSound = chkSound.Checked;
            m.cfg.AiMode = cbAiMode.SelectedIndex == 1 ? "local" : "web";
            m.cfg.AiUrl = cbUrl.Text.Trim();
            m.cfg.AiCmd = txtCmd.Text.Trim();
            m.cfg.CreativeOn = chkCreative.Checked;
            m.cfg.Pinned = pinned;
            SetAutoRun(chkAuto.Checked);
            m.Persist();
            m.AfterCfgSaved();
            MessageBox.Show(this,
                "已保存 ✅ 立即生效，无需重启。\n\n下次提醒：" +
                DateTime.Now.AddMinutes(m.cfg.RemindMin).ToString("HH:mm") + "（上班时段内）" +
                "\n庆祝特效：" + Fun.EFFECTS[m.cfg.FxIdx].Name +
                "\n开机自启：" + (chkAuto.Checked ? "已开启" : "未开启"),
                "上班鼓励器", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        const string RUN_KEY = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string VAL = "WorkCheerApp";

        static bool IsAutoRun()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RUN_KEY))
                    return k != null && k.GetValue(VAL) != null;
            }
            catch { return false; }
        }

        static void SetAutoRun(bool on)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RUN_KEY))
                {
                    if (k == null) return;
                    if (on) k.SetValue(VAL, "\"" + Application.ExecutablePath + "\"");
                    else if (k.GetValue(VAL) != null) k.DeleteValue(VAL, false);
                }
            }
            catch { }
        }
    }
}
