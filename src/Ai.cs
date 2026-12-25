using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WC
{
    public static class Ai
    {
        public static string ExportDir
        {
            get
            {
                string d = Path.Combine(Store.Dir, "exports");
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
                return d;
            }
        }

        // ============ 事务汇总 MD ============
        public static string BuildTasksMd(Data da, DateTime from, DateTime to, Cfg cfg)
        {
            int total = 0, done = 0, part = 0, miss = 0;
            var sb = new StringBuilder();
            sb.AppendLine("# 上班鼓励器 · 事务复盘汇总");
            sb.AppendLine();
            sb.AppendLine("- 统计区间：" + from.ToString("yyyy-MM-dd") + " ~ " + to.ToString("yyyy-MM-dd"));
            sb.AppendLine("- 生成时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            var lines = new List<string>();
            var keys = new List<string>(da.Days.Keys);
            keys.Sort(StringComparer.Ordinal);
            var pending = new StringBuilder();
            foreach (var k in keys)
            {
                DateTime d;
                if (!DateTime.TryParse(k, out d) || d < from.Date || d > to.Date) continue;
                var r = da.Days[k];
                total += r.Tasks.Count;
                int nd = 0, np = 0, nm = 0;
                pending.Clear();
                foreach (var t in r.Tasks)
                {
                    string mark = t.Status == "完成" ? "✅" : t.Status == "部分" ? "🔶" : t.Status == "未" ? "❌" : (t.Done ? "✅" : "⬜");
                    if (mark == "✅") nd++; else if (mark == "🔶") np++; else if (mark == "❌") nm++;
                    string note = string.IsNullOrEmpty(t.Note) ? "" : "（" + t.Note + "）";
                    pending.AppendLine("| " + mark + " | " + Esc(t.Title) + " |" + note);
                }
                done += nd; part += np; miss += nm;
                lines.Add("## " + k + "（" + Engine.WD[(int)d.DayOfWeek] + "）");
                lines.Add("");
                lines.Add("| 状态 | 事项 · 备注 |");
                lines.Add("| --- | --- |");
                foreach (var t in r.Tasks)
                {
                    string mark = t.Status == "完成" ? "✅ 完成" : t.Status == "部分" ? "🔶 部分" : t.Status == "未" ? "❌ 未" : (t.Done ? "✅ 已勾" : "⬜ 未勾");
                    string note = string.IsNullOrEmpty(t.Note) ? "" : "<br>" + Esc(t.Note);
                    lines.Add("| " + mark + " | " + Esc(t.Title) + note + " |");
                }
                if (r.Tasks.Count == 0) lines.Add("| — | （当日未排任务） |");
                lines.Add("");
                if (!string.IsNullOrEmpty(r.Feeling)) { lines.Add("**心得感悟**：" + r.Feeling.Replace("\n", " ").Trim()); lines.Add(""); }
                if (!string.IsNullOrEmpty(r.Lesson)) { lines.Add("**经验教训**：" + r.Lesson.Replace("\n", " ").Trim()); lines.Add(""); }
            }
            if (total == 0)
            {
                sb.AppendLine("本区间暂无事务记录。先在「事务」页记下今日 5 件，再来汇总。");
                return sb.ToString();
            }
            int rate = total > 0 ? (int)Math.Round((done + part * 0.5) * 100.0 / total) : 0;
            sb.AppendLine("本区间共排任务 **" + total + "** 件：✅ 完成 " + done + " ｜ 🔶 部分 " + part + " ｜ ❌ 未 " + miss +
                          " ｜ 折算完成率 **" + rate + "%**");
            sb.AppendLine();
            sb.Append(string.Join(Environment.NewLine, lines));
            sb.AppendLine(Fun.WeeklyCloser(rate));
            return sb.ToString();
        }

        // ============ 创造素材 MD ============
        public static string BuildCreativeMd(Data da, DateTime from, DateTime to)
        {
            var clusters = Creative.Mine(da, from, to);
            var sb = new StringBuilder();
            sb.AppendLine("# 上班鼓励器 · 可创造素材包");
            sb.AppendLine();
            sb.AppendLine("- 素材区间：" + from.ToString("yyyy-MM-dd") + " ~ " + to.ToString("yyyy-MM-dd"));
            sb.AppendLine("- 生成时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine();
            if (clusters.Count == 0)
            {
                sb.AppendLine("暂未沉淀出素材簇。多记几天「今日 5 件」和心得，素材会自动浮出来。");
                return sb.ToString();
            }
            sb.AppendLine("从 " + (da.Days.Count) + " 天记录中提取出 **" + clusters.Count + "** 组高相关素材簇：");
            sb.AppendLine();
            foreach (var cl in clusters)
            {
                sb.AppendLine("## 主题：" + cl.Tag);
                sb.AppendLine("- 相关度：命中 " + cl.Hits + " 次，跨 " + cl.Days + " 天");
                sb.AppendLine("- 素材线索：");
                foreach (var ev in cl.Events)
                    sb.AppendLine("  - " + ev.Day + "｜" + ev.Text);
                sb.AppendLine("- 可产出方向（示例）：周报段落 / 复盘帖 / 方法论卡片 / 分享选题");
                sb.AppendLine();
            }
            sb.AppendLine("> 把本文件丢给 AI：「基于以上素材，帮我写一篇《" + clusters[0].Tag + "》主题的复盘文章」。");
            return sb.ToString();
        }

        static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("|", "｜").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        // ============ 提交 AI ============
        public static string SaveMd(string content, string name)
        {
            string path = Path.Combine(ExportDir, name + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".md");
            File.WriteAllText(path, content, new UTF8Encoding(false));
            return path;
        }

        public static void Submit(string mdPath, string mdText, Cfg cfg)
        {
            if (cfg.AiMode == "local" && !string.IsNullOrWhiteSpace(cfg.AiCmd))
            {
                try
                {
                    string cmd = cfg.AiCmd.Trim();
                    string fileArg = "\"" + mdPath + "\"";
                    var psi = new ProcessStartInfo();
                    if (cmd.IndexOf("%FILE%", StringComparison.OrdinalIgnoreCase) >= 0)
                        psi.FileName = "cmd.exe";
                    if (cmd.IndexOf("%FILE%", StringComparison.OrdinalIgnoreCase) >= 0)
                        psi.Arguments = "/c \"" + cmd.Replace("%FILE%", fileArg) + "\"";
                    else
                    {
                        psi.FileName = "cmd.exe";
                        psi.Arguments = "/c \"" + cmd + "\" \"" + mdPath + "\"";
                    }
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = false;
                    Process.Start(psi);
                    return;
                }
                catch { /* 失败则回落网页通道 */ }
            }
            // 网页通道：全文进剪贴板 + 打开 AI 站点
            try { Clipboard.SetText(mdText); } catch { }
            try
            {
                string url = (cfg.AiUrl ?? "").Trim();
                if (url.Length == 0) url = "https://chat.deepseek.com/";
                if (!url.StartsWith("http")) url = "https://" + url;
                Process.Start(url);
            }
            catch { }
        }
    }

    // 规则式素材聚类：关键词共现 + 时间线串联
    public static class Creative
    {
        public class Ev { public string Day; public string Text; }
        public class Cluster
        {
            public string Tag;
            public int Hits;
            public int Days;
            public List<Ev> Events = new List<Ev>();
        }

        static readonly string[] STOP = { "的", "了", "在", "是", "我", "有", "和", "就", "不", "人", "都", "一", "上", "也",
            "很", "到", "说", "要", "去", "会", "着", "看", "好", "自己", "今天", "明天", "这个", "那个", "可以", "什么",
            "完成", "部分", "继续", "跟进", "处理", "沟通", "确认", "整理", "一些" };

        public static List<Cluster> Mine(Data da, DateTime from, DateTime to)
        {
            var wordDay = new Dictionary<string, List<Ev>>();
            var keys = new List<string>(da.Days.Keys);
            keys.Sort(StringComparer.Ordinal);
            foreach (var k in keys)
            {
                DateTime d;
                if (!DateTime.TryParse(k, out d) || d < from.Date || d > to.Date) continue;
                var r = da.Days[k];
                foreach (var t in r.Tasks)
                    foreach (var w in Ngrams(t.Title)) Add(wordDay, w, k, t.Title);
                foreach (var w in Ngrams(r.Feeling)) Add(wordDay, w, k, "心得：" + Cut(r.Feeling));
                foreach (var w in Ngrams(r.Lesson)) Add(wordDay, w, k, "教训：" + Cut(r.Lesson));
            }
            var list = new List<Cluster>();
            foreach (var kv in wordDay)
            {
                if (kv.Value.Count < 2) continue;
                var days = new HashSet<string>();
                foreach (var e in kv.Value) days.Add(e.Day);
                if (days.Count < 2) continue;   // 至少跨两天才算素材
                var c = new Cluster { Tag = kv.Key, Hits = kv.Value.Count, Days = days.Count };
                c.Events.AddRange(kv.Value);
                list.Add(c);
            }
            list.Sort(delegate(Cluster a, Cluster b) { return (b.Days * 10 + b.Hits).CompareTo(a.Days * 10 + a.Hits); });
            if (list.Count > 6) list.RemoveRange(6, list.Count - 6);
            return list;
        }

        static void Add(Dictionary<string, List<Ev>> m, string w, string day, string text)
        {
            List<Ev> l;
            if (!m.TryGetValue(w, out l)) { l = new List<Ev>(); m[w] = l; }
            if (l.Count > 0 && l[l.Count - 1].Day == day && l[l.Count - 1].Text == Cut(text)) return;
            l.Add(new Ev { Day = day, Text = Cut(text) });
        }

        public static string[] Ngrams(string s)
        {
            if (string.IsNullOrEmpty(s)) return new string[0];
            s = s.Trim();
            var set = new HashSet<string>();
            for (int i = 0; i + 2 <= s.Length && i < 40; i++)
            {
                for (int len = 2; len <= 4 && i + len <= s.Length; len++)
                {
                    string w = s.Substring(i, len);
                    bool ok = true;
                    foreach (char c in w)
                        if (c < 0x4E00 || c > 0x9FFF) { ok = false; break; }
                    if (!ok || Array.IndexOf(STOP, w) >= 0) continue;
                    if (len == 2 && Array.IndexOf(STOP, w) >= 0) continue;
                    set.Add(w);
                }
            }
            var arr = new List<string>(set);
            // 剔除被更长词包含的短词
            for (int i = arr.Count - 1; i >= 0; i--)
                for (int j = 0; j < arr.Count; j++)
                    if (i != j && arr[j].Length > arr[i].Length && arr[j].Contains(arr[i])) { arr.RemoveAt(i); break; }
            return arr.ToArray();
        }

        static string Cut(string s)
        {
            s = (s ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
            return s.Length > 46 ? s.Substring(0, 46) + "…" : s;
        }

        public static string Fingerprint(List<Cluster> cs)
        {
            var sb = new StringBuilder();
            foreach (var c in cs) sb.Append(c.Tag).Append(':').Append(c.Hits).Append('|');
            return sb.ToString();
        }
    }
}
