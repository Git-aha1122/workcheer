using System;
using System.Collections.Generic;

namespace WC
{
    // 工作日/收入/节假日计算引擎
    public static class Engine
    {
        public static readonly string[] WD = { "周日", "周一", "周二", "周三", "周四", "周五", "周六" };

        // 国务院办公厅 2026 / 2027 年放假安排（'班' = 周末调休上班）
        static readonly Dictionary<string, string> ER = new Dictionary<string, string>
        {
            {"2026-01-01","元旦"},{"2026-01-02","元旦"},{"2026-01-03","元旦"},
            {"2026-02-15","春节"},{"2026-02-16","春节"},{"2026-02-17","春节"},{"2026-02-18","春节"},
            {"2026-02-19","春节"},{"2026-02-20","春节"},{"2026-02-21","春节"},{"2026-02-22","春节"},{"2026-02-23","春节"},
            {"2026-04-04","清明节"},{"2026-04-05","清明节"},{"2026-04-06","清明节"},
            {"2026-05-01","劳动节"},{"2026-05-02","劳动节"},{"2026-05-03","劳动节"},{"2026-05-04","劳动节"},{"2026-05-05","劳动节"},
            {"2026-06-19","端午节"},{"2026-06-20","端午节"},{"2026-06-21","端午节"},
            {"2026-09-25","中秋节"},{"2026-09-26","中秋节"},{"2026-09-27","中秋节"},
            {"2026-10-01","国庆节"},{"2026-10-02","国庆节"},{"2026-10-03","国庆节"},{"2026-10-04","国庆节"},
            {"2026-10-05","国庆节"},{"2026-10-06","国庆节"},{"2026-10-07","国庆节"},
            {"2026-01-04","班"},{"2026-02-14","班"},{"2026-02-28","班"},{"2026-05-09","班"},{"2026-09-20","班"},{"2026-10-10","班"},
            {"2027-01-01","元旦"},{"2027-01-02","元旦"},{"2027-01-03","元旦"},
            {"2027-02-05","春节"},{"2027-02-06","春节"},{"2027-02-07","春节"},{"2027-02-08","春节"},
            {"2027-02-09","春节"},{"2027-02-10","春节"},{"2027-02-11","春节"},{"2027-02-12","春节"},{"2027-02-13","春节"},
            {"2027-04-03","清明节"},{"2027-04-04","清明节"},{"2027-04-05","清明节"},
            {"2027-05-01","劳动节"},{"2027-05-02","劳动节"},{"2027-05-03","劳动节"},{"2027-05-04","劳动节"},{"2027-05-05","劳动节"},
            {"2027-06-09","端午节"},
            {"2027-09-15","中秋节"},
            {"2027-10-01","国庆节"},{"2027-10-02","国庆节"},{"2027-10-03","国庆节"},{"2027-10-04","国庆节"},
            {"2027-10-05","国庆节"},{"2027-10-06","国庆节"},{"2027-10-07","国庆节"},
            {"2027-01-31","班"},{"2027-02-14","班"},{"2027-05-08","班"},{"2027-09-26","班"},{"2027-10-09","班"}
        };

        public static string FmtKey(DateTime d) { return d.ToString("yyyy-MM-dd"); }

        // 休息则返回休假日名称，否则 null
        public static string IsRest(DateTime d, int we)
        {
            string v;
            if (ER.TryGetValue(FmtKey(d), out v)) return v == "班" ? null : v;
            int g = (int)d.DayOfWeek;
            if (we == 2) return null;               // 无休
            if (we == 1) return g == 0 ? "周末" : null; // 单休
            return (g == 0 || g == 6) ? "周末" : null;  // 双休
        }

        public static int CalcWorkdays(int y, int m, int we)
        {
            int last = DateTime.DaysInMonth(y, m), n = 0;
            for (int i = 1; i <= last; i++)
                if (IsRest(new DateTime(y, m, i), we) == null) n++;
            return n;
        }

        public static bool NextHoliday(DateTime from, out string name, out DateTime date, out int days)
        {
            name = null; date = DateTime.Now; days = 0;
            DateTime d = from.Date.AddDays(1);
            for (int i = 0; i < 400; i++)
            {
                string v;
                if (ER.TryGetValue(FmtKey(d), out v) && v != "班")
                {
                    name = v; date = d;
                    days = (int)(d.Date - from.Date).TotalDays;
                    return true;
                }
                d = d.AddDays(1);
            }
            return false;
        }

        public static int ParseClock(string hm, int def)
        {
            if (string.IsNullOrEmpty(hm)) return def;
            string[] p = hm.Split(':');
            if (p.Length != 2) return def;
            int h, mi;
            if (!int.TryParse(p[0], out h) || !int.TryParse(p[1], out mi)) return def;
            if (h < 0) h = 0; if (h > 23) h = 23;
            if (mi < 0) mi = 0; if (mi > 59) mi = 59;
            return h * 3600 + mi * 60;
        }

        public class Status
        {
            public DateTime Now;
            public int Workdays;
            public double DayIncome;
            public bool Rest;
            public string RestName = "";
            public string State = "work";   // work/pre/lunch/over/off
            public int StartSec, EndSec, LunchSec;
            public double TotalWorkSec, ElapsedSec, RemainSec;
            public int HourlyCount;
            public int NextWorkIn;
            public string HoliName = "";
            public int HoliDays;
            public double MoneyNow;         // 当前跳动金额
        }

        public static Status Build(double salary, int we, string st, string et, double lunchH)
        {
            var cfg = new { we = we };
            Status s = new Status();
            s.Now = DateTime.Now;
            s.Workdays = CalcWorkdays(s.Now.Year, s.Now.Month, we);
            s.DayIncome = (salary > 0 && s.Workdays > 0) ? salary / s.Workdays : 0;
            s.StartSec = ParseClock(st, 9 * 3600);
            s.EndSec = ParseClock(et, 18 * 3600);
            s.LunchSec = (int)Math.Max(0, lunchH * 3600);

            double secs = s.Now.Hour * 3600 + s.Now.Minute * 60 + s.Now.Second + s.Now.Millisecond / 1000.0;
            string restName = IsRest(s.Now, we);
            s.Rest = restName != null;
            s.RestName = restName ?? "";

            bool scheduled = s.EndSec > s.StartSec;
            List<int[]> ses = new List<int[]>();
            if (!s.Rest && scheduled)
            {
                if (s.LunchSec > 0 && (s.EndSec - s.StartSec) > s.LunchSec + 120)
                {
                    int ls = Math.Min(Math.Max(12 * 3600, s.StartSec + 1800), s.EndSec - s.LunchSec - 1800);
                    ses.Add(new int[] { s.StartSec, ls });
                    ses.Add(new int[] { ls + s.LunchSec, s.EndSec });
                }
                else ses.Add(new int[] { s.StartSec, s.EndSec });
            }
            double total = 0, elapsed = 0, remain = 0;
            bool inSes = false;
            foreach (var a in ses)
            {
                double len = a[1] - a[0];
                total += len;
                elapsed += Math.Min(Math.Max(secs - a[0], 0), len);
                remain += Math.Min(Math.Max(a[1] - secs, 0), len);
                if (secs >= a[0] && secs < a[1]) inSes = true;
            }
            s.TotalWorkSec = total; s.ElapsedSec = elapsed; s.RemainSec = remain;

            if (s.Rest || !scheduled) s.State = "off";
            else if (secs < s.StartSec) s.State = "pre";
            else if (inSes) s.State = "work";
            else if (secs > s.EndSec) s.State = "over";
            else s.State = "lunch";

            int hc = 0;
            foreach (var a in ses)
            {
                double e = Math.Min(Math.Max(secs - a[0], 0), a[1] - a[0]);
                hc += (int)(e / 3600);
            }
            s.HourlyCount = hc;

            if (s.State == "off" || s.State == "over")
            {
                for (int i = 1; i <= 14; i++)
                {
                    DateTime d = s.Now.Date.AddDays(i);
                    if (IsRest(d, we) == null) { s.NextWorkIn = i; break; }
                }
            }
            string hn; DateTime hd; int hdays;
            if (NextHoliday(s.Now, out hn, out hd, out hdays)) { s.HoliName = hn; s.HoliDays = hdays; }

            double perSec = s.DayIncome / 86400.0;
            if (s.State == "work" || s.State == "lunch")
                s.MoneyNow = total > 0 ? s.DayIncome / total * elapsed : 0;
            else if (s.State == "pre") s.MoneyNow = 0;
            else if (s.State == "over") s.MoneyNow = s.DayIncome;
            else s.MoneyNow = perSec * secs;
            return s;
        }

        public static string FmtMoney(double v, int digits)
        {
            return v.ToString("N" + digits, System.Globalization.CultureInfo.GetCultureInfo("zh-CN"));
        }

        public static string FmtDur(double sec)
        {
            sec = Math.Max(0, sec);
            int h = (int)(sec / 3600), m = (int)(sec % 3600 / 60);
            if (h > 0) return h + " 小时 " + m + " 分";
            return m + " 分 " + (int)(sec % 60) + " 秒";
        }
    }
}
