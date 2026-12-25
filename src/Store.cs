using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace WC
{
    public class TaskItem
    {
        public string Title = "";
        public bool Done = false;
        public string Status = "";   // 完成/部分/未 复盘标记
        public string Note = "";     // 未成原因
    }

    public class DayRec
    {
        public List<TaskItem> Tasks = new List<TaskItem>();
        public bool Reviewed = false;
        public string Feeling = "";  // 心得感悟
        public string Lesson = "";   // 经验教训
        public double Earned = 0;    // 当日已到账
        public int Workdays = 0;
    }

    public class Cfg
    {
        public double Salary = 8000;
        public int We = 0;                 // 0双 1单 2无休
        public string St = "09:00";
        public string Et = "18:00";
        public double Lunch = 1;
        public int Digits = 3;
        // 唯一锁定的一条提醒
        public bool RemindOn = true;
        public string RemindText = "满 1 小时啦，可以抽支烟 🚬";
        public int RemindMin = 60;
        public int FxIdx = 0;
        public bool FxSound = true;
        // AI 通道
        public string AiMode = "web";      // web/local
        public string AiUrl = "https://chat.deepseek.com/";
        public string AiCmd = "";
        // 其他
        public bool AutoRun = false;
        public bool CreativeOn = true;
        public bool Pinned = false;        // 钉住完整面板（否则悬停展开）
        public int WinX = -1, WinY = -1;
        public bool Collapsed = false;
    }

    public class Data
    {
        public Dictionary<string, DayRec> Days = new Dictionary<string, DayRec>();
        public int Merit = 0;
        public int UseDays = 0;            // 累计使用天数
        public string LastUseDay = "";
        public string Fortune = "";
        public string FortuneDay = "";
        public double SlackSec = 0;        // 累计赚回的自由时间
        public DateTime LastRemind = DateTime.Now;
        public string CreativeSeen = "";   // 上次素材提示的指纹
        public List<string> CreativeLog = new List<string>();
    }

    public static class Store
    {
        public static readonly string Dir = ResolveDir();

        static string ResolveDir()
        {
            try
            {
                string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WorkCheer");
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
                string probe = Path.Combine(d, ".w");
                File.WriteAllText(probe, "1");
                File.Delete(probe);
                return d;
            }
            catch
            {
                try
                {
                    string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
                    if (!Directory.Exists(local)) Directory.CreateDirectory(local);
                    return local;
                }
                catch { return Path.GetTempPath(); }
            }
        }
        static string CfgPath { get { return Path.Combine(Dir, "config.json"); } }
        static string DataPath { get { return Path.Combine(Dir, "data.json"); } }
        static readonly JavaScriptSerializer Js = new JavaScriptSerializer();

        public static void EnsureDir() { if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir); }

        public static bool FirstRun
        {
            get
            {
                try { return !File.Exists(Path.Combine(Dir, "config.json")); }
                catch { return false; }
            }
        }

        public static Cfg LoadCfg()
        {
            try
            {
                var raw = Js.Deserialize<Dictionary<string, object>>(File.ReadAllText(CfgPath, Encoding.UTF8));
                var c = new Cfg();
                if (raw.ContainsKey("salary")) c.Salary = ToD(raw["salary"], c.Salary);
                if (raw.ContainsKey("we")) c.We = (int)ToD(raw["we"], 0);
                if (raw.ContainsKey("st")) c.St = (string)raw["st"];
                if (raw.ContainsKey("et")) c.Et = (string)raw["et"];
                if (raw.ContainsKey("lunch")) c.Lunch = ToD(raw["lunch"], 1);
                if (raw.ContainsKey("digits")) c.Digits = (int)ToD(raw["digits"], 3);
                if (raw.ContainsKey("remindOn")) c.RemindOn = (bool)raw["remindOn"];
                if (raw.ContainsKey("remindText")) c.RemindText = (string)raw["remindText"];
                if (raw.ContainsKey("remindMin")) c.RemindMin = Math.Max(1, (int)ToD(raw["remindMin"], 60));
                if (raw.ContainsKey("fxIdx")) c.FxIdx = (int)ToD(raw["fxIdx"], 0);
                if (raw.ContainsKey("fxSound")) c.FxSound = (bool)raw["fxSound"];
                if (raw.ContainsKey("aiMode")) c.AiMode = (string)raw["aiMode"];
                if (raw.ContainsKey("aiUrl")) c.AiUrl = (string)raw["aiUrl"];
                if (raw.ContainsKey("aiCmd")) c.AiCmd = (string)raw["aiCmd"];
                if (raw.ContainsKey("autoRun")) c.AutoRun = (bool)raw["autoRun"];
                if (raw.ContainsKey("creativeOn")) c.CreativeOn = (bool)raw["creativeOn"];
                if (raw.ContainsKey("pinned")) c.Pinned = (bool)raw["pinned"];
                if (raw.ContainsKey("winX")) c.WinX = (int)ToD(raw["winX"], -1);
                if (raw.ContainsKey("winY")) c.WinY = (int)ToD(raw["winY"], -1);
                if (raw.ContainsKey("collapsed")) c.Collapsed = (bool)raw["collapsed"];
                return c;
            }
            catch { return new Cfg(); }
        }

        public static void SaveCfg(Cfg c)
        {
            EnsureDir();
            var d = new Dictionary<string, object>();
            d["salary"] = c.Salary; d["we"] = c.We; d["st"] = c.St; d["et"] = c.Et;
            d["lunch"] = c.Lunch; d["digits"] = c.Digits;
            d["remindOn"] = c.RemindOn; d["remindText"] = c.RemindText;
            d["remindMin"] = c.RemindMin; d["fxIdx"] = c.FxIdx; d["fxSound"] = c.FxSound;
            d["aiMode"] = c.AiMode; d["aiUrl"] = c.AiUrl; d["aiCmd"] = c.AiCmd;
            d["autoRun"] = c.AutoRun; d["creativeOn"] = c.CreativeOn;
            d["pinned"] = c.Pinned;
            d["winX"] = c.WinX; d["winY"] = c.WinY; d["collapsed"] = c.Collapsed;
            File.WriteAllText(CfgPath, Js.Serialize(d), new UTF8Encoding(false));
        }

        public static Data LoadData()
        {
            try
            {
                var raw = Js.Deserialize<Dictionary<string, object>>(File.ReadAllText(DataPath, Encoding.UTF8));
                var da = new Data();
                da.Merit = (int)ToD(raw["merit"], 0);
                da.UseDays = (int)ToD(raw["useDays"], 0);
                da.LastUseDay = raw.ContainsKey("lastUseDay") ? (string)raw["lastUseDay"] : "";
                da.Fortune = raw.ContainsKey("fortune") ? (string)raw["fortune"] : "";
                da.FortuneDay = raw.ContainsKey("fortuneDay") ? (string)raw["fortuneDay"] : "";
                da.SlackSec = ToD(raw["slackSec"], 0);
                da.CreativeSeen = raw.ContainsKey("creativeSeen") ? (string)raw["creativeSeen"] : "";
                object v;
                if (raw.TryGetValue("days", out v))
                {
                    foreach (var kv in (IDictionary<string, object>)v)
                        da.Days[kv.Key] = ParseDay((IDictionary<string, object>)kv.Value);
                }
                if (raw.TryGetValue("creativeLog", out v))
                    foreach (var o in (object[])v) da.CreativeLog.Add((string)o);
                if (raw.TryGetValue("lastRemind", out v))
                {
                    DateTime t;
                    if (DateTime.TryParse((string)v, out t)) da.LastRemind = t;
                }
                return da;
            }
            catch { return new Data(); }
        }

        static DayRec ParseDay(IDictionary<string, object> o)
        {
            var r = new DayRec();
            object v;
            if (o.TryGetValue("tasks", out v))
                foreach (var t in (object[])v)
                {
                    var td = (IDictionary<string, object>)t;
                    var it = new TaskItem();
                    it.Title = td.ContainsKey("title") ? (string)td["title"] : "";
                    it.Done = td.ContainsKey("done") && (bool)td["done"];
                    it.Status = td.ContainsKey("status") ? (string)td["status"] : "";
                    it.Note = td.ContainsKey("note") ? (string)td["note"] : "";
                    r.Tasks.Add(it);
                }
            r.Reviewed = o.ContainsKey("reviewed") && (bool)o["reviewed"];
            r.Feeling = o.ContainsKey("feeling") ? (string)o["feeling"] : "";
            r.Lesson = o.ContainsKey("lesson") ? (string)o["lesson"] : "";
            r.Earned = ToD(o.ContainsKey("earned") ? o["earned"] : null, 0);
            r.Workdays = (int)ToD(o.ContainsKey("workdays") ? o["workdays"] : null, 0);
            return r;
        }

        public static void SaveData(Data da)
        {
            EnsureDir();
            var days = new Dictionary<string, object>();
            foreach (var kv in da.Days)
            {
                var ts = new List<object>();
                foreach (var t in kv.Value.Tasks)
                {
                    var td = new Dictionary<string, object>();
                    td["title"] = t.Title; td["done"] = t.Done;
                    td["status"] = t.Status; td["note"] = t.Note;
                    ts.Add(td);
                }
                var d = new Dictionary<string, object>();
                d["tasks"] = ts; d["reviewed"] = kv.Value.Reviewed;
                d["feeling"] = kv.Value.Feeling; d["lesson"] = kv.Value.Lesson;
                d["earned"] = kv.Value.Earned; d["workdays"] = kv.Value.Workdays;
                days[kv.Key] = d;
            }
            var root = new Dictionary<string, object>();
            root["merit"] = da.Merit; root["fortune"] = da.Fortune;
            root["useDays"] = da.UseDays; root["lastUseDay"] = da.LastUseDay;
            root["fortuneDay"] = da.FortuneDay; root["slackSec"] = da.SlackSec;
            root["creativeSeen"] = da.CreativeSeen;
            root["lastRemind"] = da.LastRemind.ToString("yyyy-MM-dd HH:mm:ss");
            root["days"] = days;
            root["creativeLog"] = da.CreativeLog;
            File.WriteAllText(DataPath, Js.Serialize(root), new UTF8Encoding(false));
        }

        public static DayRec Today(Data da)
        {
            string k = Engine.FmtKey(DateTime.Now);
            DayRec r;
            if (!da.Days.TryGetValue(k, out r))
            {
                r = new DayRec();
                da.Days[k] = r;
            }
            return r;
        }

        static double ToD(object o, double def)
        {
            if (o == null) return def;
            if (o is double) return (double)o;
            if (o is int) return (int)o;
            double v;
            return double.TryParse(o.ToString(), out v) ? v : def;
        }
    }
}
