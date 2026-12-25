using System;
using System.Collections.Generic;
using System.Text;

namespace WC
{
    public static class Fun
    {
        public class Fortune { public string Name; public string Tag; public string Body; }

        static readonly Fortune[] FORTUNES = new Fortune[]
        {
            new Fortune { Name="烤肠", Tag="外焦里嫩", Body="久坐、熬夜、被生活反复翻面还滋滋冒油——今天的人设是一根烤肠。建议：适时躺平散热。" },
            new Fortune { Name="哭哭马", Tag="嘴缝反了也上热搜", Body="心里一万匹马奔腾，脸上还得挤出微笑。今日份情绪泄露，允许自己不开心，就是最高级的自愈。" },
            new Fortune { Name="全脂牛马", Tag="过劳肥认证", Body="一边上班一边吃成过劳肥，牛马界的顶配。今日宜：带薪喝水，拒绝画饼。" },
            new Fortune { Name="卡急马", Tag="卡点下班马", Body="下班铃响前 0.5 秒合上电脑，一气呵成。你的时间管理，已经夯爆了。" },
            new Fortune { Name="豆包", Tag="型人格上线", Body="态度满分、绝不内耗、被质疑就诚恳认错然后该咋样咋样。今日修炼：只外耗他人，不内耗自己。" },
            new Fortune { Name="前额叶友好", Tag="情绪稳定顶配", Body="无效会议和表演式加班统统伤不到你。今天也是大脑降噪、从容搬砖的一天。" },
            new Fortune { Name="日子人", Tag="专注经营日常", Body="不卷大结果，只过小日子。按时吃饭、准点下班，就是今天的胜负手。" },
            new Fortune { Name="野生狗奶", Tag="保质期永久", Body="宇宙尽头是什么不重要，重要的是你的心态已永不过期。" },
            new Fortune { Name="背手负鼠", Tag="优雅认怂", Body="打不过就背起手来看戏。今天不硬撑，摊开疲惫也是一种勇敢。" },
            new Fortune { Name="雪花牛马", Tag="边卷边躺", Body="一边减脂一边加餐，一边摸鱼一边赶工——矛盾统一体，职场哲学家就是你。" }
        };

        public static Fortune PickFortune(string seedKey)
        {
            int h = 17;
            foreach (char ch in seedKey) h = h * 31 + ch;
            return FORTUNES[Math.Abs(h) % FORTUNES.Length];
        }

        static readonly string[] PRAISE = new string[]
        {
            "好的收到，马上改！……但你今天真的已经很棒了，没欠薪、没脱发、没发疯，三项全赢。",
            "根据《班味管理条例》，你已连续搬砖超限。现判决：今晚必须吃顿好的，立即执行。",
            "这份 PPT 配得上吗？配不上。但你配。休息是为了更贵地回来。",
            "你上班的样子像前额叶友好本好——情绪稳定得像开了降噪。老板画的饼，你反手就烤了吃。",
            "恭喜达成成就：又在世界的工位上撑了一天。地球离了你转不转不知道，但你今天的工资是真的。",
            "别内耗了，这件事三年后你都想不起来。但今晚的奶茶，现在想得起。去买。",
            "你是全脂牛马里的爱马仕——同样是牛马，你的成色就是贵。"
        };

        public static string Praise()
        {
            return PRAISE[DateTime.Now.Second % PRAISE.Length];
        }

        static readonly string[] CLOSERS = new string[]
        {
            "这段时间没加薪没关系，没欠薪已经很棒了；",
            "没升职没关系，没升压已经很棒了；",
            "没巅峰没关系，没疯癫已经很棒了；",
            "没精神没关系，没神经已经很棒了；",
            "没脱贫没关系，没脱发已经很棒了；"
        };

        public static string WeeklyCloser(int doneRate)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("\n> 收官文学：");
            if (doneRate >= 80)
                sb.Append("这段时间完成率 " + doneRate + "%，没拉胯已经很棒了，属实夯爆了。剩余事项不是没做到，是给下次的自己留的福报。");
            else if (doneRate >= 50)
                sb.Append("这段时间没全做完没关系，能推进一半已经很棒了；另一半是任务的损失，不是你的损失。");
            else
                sb.Append(string.Join("  ", new string[] { CLOSERS[0], CLOSERS[2], CLOSERS[4] }))
                  .Append("活下来就是胜利，这份清单本身就是证据。");
            return sb.ToString();
        }

        public static string BanWei(double elapsed, double total)
        {
            double pct = total > 0 ? elapsed / total * 100 : 0;
            if (pct < 25) return "班味初显 · 建议先喝口水压压";
            if (pct < 50) return "班味渐浓 · 眼神开始涣散";
            if (pct < 75) return "班味十足 · 素面朝天预备役";
            if (pct < 100) return "重度班味 · 离下班一步之遥";
            return "班味已洗 · 你自由了 🚿";
        }

        static readonly string[] TIPS = new string[]
        {
            "工资在涨，别停", "每一秒都在变现", "今天也是搞钱的一天",
            "离下班更近了一点", "摸鱼是对周末的尊重", "再撑撑就到手了",
            "你赚的是时间，也是生活", "不吃压力，只吃食堂"
        };
        public static string Tip()
        {
            return TIPS[(DateTime.Now.Minute / 7 + DateTime.Now.Hour) % TIPS.Length];
        }

        public class Effect
        {
            public string Name;
            public string Desc;
            public int Id;
        }

        public static readonly Effect[] EFFECTS = new Effect[]
        {
            new Effect { Id=0,  Name="🎆 屏幕礼花",   Desc="中央小窗礼花（不超过屏幕 1/20）" },
            new Effect { Id=1,  Name="🌹 送花",       Desc="玫瑰从屏幕边缘飘向中心" },
            new Effect { Id=2,  Name="👏 掌声雷动",   Desc="掌声音效 + 双手拍打动画" },
            new Effect { Id=3,  Name="🪙 金币雨",     Desc="叮叮当当下金币" },
            new Effect { Id=4,  Name="🐟 电子木鱼",   Desc="敲一下，功德 +1" },
            new Effect { Id=5,  Name="👍 点赞弹幕",   Desc="满屏为你点赞" },
            new Effect { Id=6,  Name="🧧 大红包",     Desc="红包从天降，拆开有礼" },
            new Effect { Id=7,  Name="🏆 奖杯升起",   Desc="聚光灯下捧杯时刻" },
            new Effect { Id=8,  Name="💡 荧光棒海",   Desc="台下为你亮一片" },
            new Effect { Id=9,  Name="🎏 锦鲤附体",   Desc="锦鲤游过，好运加持" },
            new Effect { Id=10, Name="🔥 夯爆了刷屏", Desc="2026 锐词弹幕认证" },
            new Effect { Id=11, Name="🌭 烤肠翻面",   Desc="今天也被煎熟了，但更香了" }
        };
    }
}
