using System;
using System.Threading;
using System.Windows.Forms;

namespace WC
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool created;
            Mutex mx = new Mutex(true, "WorkCheerApp_Mutex_v2", out created);
            if (!created)
            {
                MessageBox.Show("上班鼓励器已在运行（见系统托盘或屏幕右侧）。", "上班鼓励器",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 全局兜底：任何未处理异常都不应让软件直接崩掉
            Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e) { Report(e.Exception); };
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
            {
                Report(e.ExceptionObject as Exception);
            };

            try { Application.Run(new Main2()); }
            catch (Exception ex) { Report(ex); }

            GC.KeepAlive(mx);
        }

        static void Report(Exception ex)
        {
            try
            {
                if (ex == null) return;
                FileLog.Write(ex.ToString());
                MessageBox.Show(
                    "遇到一点问题，但你的记录不会丢。\n\n" + ex.Message +
                    "\n\n（详情已记录到日志，可提 issue 反馈）",
                    "上班鼓励器", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch { }
        }
    }

    // 极简日志，写失败也不抛异常
    public static class FileLog
    {
        public static void Write(string text)
        {
            try
            {
                string p = System.IO.Path.Combine(Store.Dir, "log.txt");
                System.IO.File.AppendAllText(p,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + text + Environment.NewLine);
            }
            catch { }
        }
    }
}
