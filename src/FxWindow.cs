using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WC
{
    // 全屏透明特效层。粒子全部矢量绘制，避免 emoji 字体缺失导致显示成方块。
    public class FxWindow : Form
    {
        static readonly Color KEY = Color.FromArgb(1, 2, 3);

        readonly int fxId;
        readonly List<P> ps = new List<P>();
        readonly System.Windows.Forms.Timer tm;
        readonly Random R = new Random();
        readonly Action onDone;
        double t = 0;

        class P
        {
            public double X, Y, VX, VY, Life, Age, Size, Rot, Spin, Phase;
            public int Kind;   // 0火花 1拖尾 2花瓣 3掌 4币 5木鱼 6气泡字 7红包 8奖杯 9荧光棒 10锦鲤 11烤肠 12星芒 13云烟
            public Color C = Color.White;
            public string Text = "";
        }

        static readonly Color[] C6 = {
            Color.FromArgb(255,214,110), Color.FromArgb(255,159,67), Color.FromArgb(255,107,129),
            Color.FromArgb(124,231,255), Color.FromArgb(157,255,176), Color.FromArgb(232,177,255)
        };

        public FxWindow(int effectId, Action done)
        {
            fxId = effectId;
            onDone = done;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            Bounds = Screen.PrimaryScreen.Bounds;
            BackColor = KEY;
            TransparencyKey = KEY;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Enabled = false;   // 鼠标穿透，不挡操作
            Spawn();
            tm = new System.Windows.Forms.Timer();
            tm.Interval = 33;
            tm.Tick += OnTick;
            tm.Start();
        }

        void Spawn()
        {
            int W = Bounds.Width, H = Bounds.Height;
            double cx = W / 2.0, cy = H * 0.34;

            if (fxId == 0)
            {
                // 礼花：三团，覆盖面积严格 ≤ 屏幕 1/20
                double area = (double)W * H / 20.0;
                double rad = Math.Sqrt(area / (Math.PI * 3));
                for (int b = 0; b < 3; b++)
                {
                    double ox = cx + (b - 1) * rad * 1.4, oy = cy + (b == 1 ? -rad * 0.5 : rad * 0.25);
                    Color c = C6[R.Next(C6.Length)];
                    int n = 34;
                    for (int i = 0; i < n; i++)
                    {
                        double a = i * (Math.PI * 2 / n) + R.NextDouble() * 0.18;
                        double sp = rad / 24.0 * (0.55 + R.NextDouble() * 0.75);
                        ps.Add(new P { X = ox, Y = oy, VX = Math.Cos(a) * sp, VY = Math.Sin(a) * sp,
                            Life = 1.35 + R.NextDouble() * 0.5, Age = -b * 0.4, Size = 2.2 + R.NextDouble() * 2.2,
                            Kind = 0, C = c, Phase = R.NextDouble() * 6 });
                        ps.Add(new P { X = ox, Y = oy, VX = Math.Cos(a) * sp * 0.55, VY = Math.Sin(a) * sp * 0.55,
                            Life = 1.1 + R.NextDouble() * 0.4, Age = -b * 0.4 - 0.05, Size = 1.4 + R.NextDouble(),
                            Kind = 1, C = Color.FromArgb(255, 250, 235), Phase = 0 });
                    }
                }
            }
            else if (fxId == 1)   // 送花
            {
                for (int i = 0; i < 14; i++)
                    ps.Add(new P { X = R.Next(W), Y = H + 30 + R.Next(240), VX = (R.NextDouble() - .5) * 1.1,
                        VY = -2.5 - R.NextDouble() * 1.4, Life = 4.2, Age = -R.NextDouble() * 1.4,
                        Size = 13 + R.Next(8), Kind = 2, Spin = (R.NextDouble() - .5) * 3,
                        C = R.Next(2) == 0 ? Color.FromArgb(255, 107, 129) : Color.FromArgb(255, 159, 67) });
            }
            else if (fxId == 2)   // 掌声
            {
                for (int i = 0; i < 11; i++)
                    ps.Add(new P { X = cx + (R.NextDouble() - .5) * W * 0.44,
                        Y = cy + (R.NextDouble() - .5) * H * 0.3, Life = 3.0, Age = -R.NextDouble() * 2.2,
                        Size = 15 + R.Next(9), Kind = 3, Phase = R.NextDouble() * 6,
                        C = i % 3 == 0 ? Color.FromArgb(255, 214, 110) : Color.White });
            }
            else if (fxId == 3)   // 金币雨
            {
                for (int i = 0; i < 30; i++)
                    ps.Add(new P { X = R.Next(W), Y = -40 - R.Next(320), VX = (R.NextDouble() - .5) * 1.4,
                        VY = 3 + R.NextDouble() * 2.6, Life = 3.6, Age = -R.NextDouble(), Size = 9 + R.Next(6),
                        Kind = 4, Spin = R.NextDouble() * 5, Rot = R.NextDouble() * 3 });
            }
            else if (fxId == 4)   // 电子木鱼
            {
                ps.Add(new P { X = cx, Y = cy, Life = 3.0, Size = 34, Kind = 5 });
                for (int i = 0; i < 7; i++)
                    ps.Add(new P { X = cx + (R.NextDouble() - .5) * 200, Y = cy - 26, VX = (R.NextDouble() - .5) * 2,
                        VY = -1.9 - R.NextDouble(), Life = 1.7, Age = -R.NextDouble() * 2.4, Size = 13,
                        Kind = 6, Text = "功德 +1", C = Color.FromArgb(255, 230, 120) });
            }
            else if (fxId == 5)   // 点赞弹幕
            {
                for (int i = 0; i < 24; i++)
                    ps.Add(new P { X = -70 - R.Next(460), Y = H * 0.18 + R.Next((int)(H * 0.64)),
                        VX = 2.7 + R.NextDouble() * 2.6, Life = 4.4, Age = -R.NextDouble() * 2.8,
                        Size = 12 + R.Next(7), Kind = 7, C = C6[i % C6.Length],
                        Text = i % 3 == 0 ? "赞" : "👍".Length > 1 ? "赞" : "赞" });
            }
            else if (fxId == 6)   // 大红包
            {
                for (int i = 0; i < 8; i++)
                    ps.Add(new P { X = W * 0.2 + R.Next((int)(W * 0.6)), Y = -70 - R.Next(320),
                        VX = (R.NextDouble() - .5) * 0.8, VY = 2.2 + R.NextDouble() * 1.8, Life = 3.8,
                        Age = -R.NextDouble() * 1.7, Size = 22 + R.Next(10), Kind = 8, Spin = (R.NextDouble() - .5) * 1.4 });
            }
            else if (fxId == 7)   // 奖杯升起
            {
                ps.Add(new P { X = cx, Y = H * 0.78, VY = -1.7, Life = 3.1, Size = 34, Kind = 9 });
                for (int i = 0; i < 26; i++)
                    ps.Add(new P { X = cx + (R.NextDouble() - .5) * 300, Y = H * 0.5 + (R.NextDouble() - .5) * 220,
                        Life = 2.8, Age = R.NextDouble() * .6, Size = 3 + (float)R.NextDouble() * 4, Kind = 12,
                        Spin = R.NextDouble() * 4, C = Color.FromArgb(255, 225, 130) });
            }
            else if (fxId == 8)   // 荧光棒海
            {
                for (int i = 0; i < 28; i++)
                    ps.Add(new P { X = W * 0.07 + i % 14 * W * 0.065, Y = H * 0.6 + (i / 14) * 66,
                        Life = 3.3, Age = -R.NextDouble() * 1.6, Size = 26, Kind = 10,
                        Spin = R.NextDouble() * 6, Phase = R.NextDouble() * 6, C = C6[i % C6.Length] });
            }
            else if (fxId == 9)   // 锦鲤
            {
                ps.Add(new P { X = -170, Y = H * 0.42, VX = 4.8, Life = 4.6, Size = 30, Kind = 11,
                    C = Color.FromArgb(255, 130, 70) });
                ps.Add(new P { X = -470, Y = H * 0.58, VX = 4.4, Life = 5.0, Size = 22, Kind = 11,
                    C = Color.FromArgb(255, 190, 90) });
                for (int i = 0; i < 14; i++)
                    ps.Add(new P { X = R.Next(W), Y = H * 0.28 + R.Next((int)(H * 0.44)), Life = 2.9,
                        Age = -R.NextDouble() * 1.8, Size = 3 + (float)R.NextDouble() * 3, Kind = 12,
                        Spin = R.NextDouble() * 3, C = Color.FromArgb(255, 170, 110) });
            }
            else if (fxId == 10)  // 夯爆了
            {
                string[] words = { "夯爆了", "太顶了", "绝了", "🔥" };
                for (int i = 0; i < 12; i++)
                    ps.Add(new P { X = R.Next(W * 10, W * 9) / 10.0, Y = R.Next(H * 20, H * 76) / 10.0,
                        VX = (R.NextDouble() - .5) * 4.2, VY = (R.NextDouble() - .5) * 3, Life = 3.0,
                        Age = -R.NextDouble() * 1.5, Size = 17 + R.Next(13), Kind = 6,
                        Text = i % 4 == 3 ? "顶" : words[i % 3], C = Color.FromArgb(255, 107, 129) });
            }
            else                    // 烤肠翻面
            {
                ps.Add(new P { X = cx, Y = cy, Life = 3.1, Size = 30, Kind = 13, Spin = 4.2 });
                for (int i = 0; i < 18; i++)
                    ps.Add(new P { X = cx + (R.NextDouble() - .5) * 130, Y = cy + 26,
                        VX = (R.NextDouble() - .5) * 2, VY = -1.1 - R.NextDouble() * 1.7, Life = 2.5,
                        Age = -R.NextDouble() * 2.1, Size = 5 + (float)R.NextDouble() * 5, Kind = 14,
                        C = Color.FromArgb(200, 200, 215) });
            }
        }

        void OnTick(object s, EventArgs e)
        {
            t += 0.033;
            bool alive = false;
            foreach (P p in ps)
            {
                double age = t + p.Age;
                if (age < 0 || age > p.Life) continue;
                alive = true;
                p.X += p.VX;
                p.Y += p.VY;
                if (fxId == 0) p.VY += 0.085;
                else if (fxId == 3) p.VY += 0.02;
                else if (fxId == 4 || fxId == 6) p.VY += 0.012;
                p.Rot += p.Spin * 0.033;
            }
            Invalidate();
            if (!alive && t > 3.2)
            {
                tm.Stop();
                Close();
                if (onDone != null) onDone();
            }
        }

        protected override void OnPaint(PaintEventArgs ex)
        {
            Graphics g = ex.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (P p in ps)
            {
                double age = t + p.Age;
                if (age < 0 || age > p.Life) continue;
                double a = 1;
                if (age < 0.18) a = age / 0.18;
                double left = p.Life - age;
                if (left < 0.6) a = Math.Min(a, Math.Max(0, left / 0.6));
                int al = (int)(a * 255);
                Color c = Color.FromArgb(al, p.C.R, p.C.G, p.C.B);
                float x = (float)p.X, y = (float)p.Y;

                switch (p.Kind)
                {
                    case 0: // 火花：亮芯 + 光晕
                        {
                            float r = (float)p.Size;
                            using (SolidBrush halo = new SolidBrush(Color.FromArgb(al / 4, p.C.R, p.C.G, p.C.B)))
                                g.FillEllipse(halo, x - r * 2.2f, y - r * 2.2f, r * 4.4f, r * 4.4f);
                            using (SolidBrush b = new SolidBrush(c))
                                g.FillEllipse(b, x - r, y - r, r * 2, r * 2);
                            using (Pen pn = new Pen(Color.FromArgb((int)(al * 0.55), p.C.R, p.C.G, p.C.B), Math.Max(1f, r * 0.5f)))
                                g.DrawLine(pn, x, y, x - (float)p.VX * 3.2f, y - (float)p.VY * 3.2f);
                            break;
                        }
                    case 1: // 白色闪芯
                        {
                            float r = (float)p.Size;
                            using (SolidBrush b = new SolidBrush(c))
                                g.FillEllipse(b, x - r, y - r, r * 2, r * 2);
                            break;
                        }
                    case 2: // 玫瑰花瓣（五瓣花）
                        Flower(g, c, x, y, (float)p.Size, (float)(p.Rot));
                        break;
                    case 3: // 手掌（两只拍合）
                        Hands(g, c, x, y, (float)p.Size, (float)Math.Sin(age * 12 + p.Phase));
                        break;
                    case 4: // 金币
                        Coin(g, x, y, (float)p.Size, al, (float)p.Rot);
                        break;
                    case 5: // 木鱼 + 槌
                        Fish(g, x, y, (float)p.Size, al, age);
                        break;
                    case 6: // 文字气泡
                        Bubble(g, p.Text, x, y, (float)p.Size, c, al);
                        break;
                    case 7: // 点赞
                        Like(g, x, y, (float)p.Size, c, al, (float)Math.Sin(age * 7 + p.Phase) * 6);
                        break;
                    case 8: // 红包
                        Packet(g, x, y, (float)p.Size, al, (float)p.Rot);
                        break;
                    case 9: // 奖杯 + 光柱
                        Trophy(g, x, y, (float)p.Size, al, age);
                        break;
                    case 10: // 荧光棒
                        Stick(g, x, y, (float)p.Size, c, al, age, p.Spin);
                        break;
                    case 11: // 锦鲤
                        Koi(g, x, y, (float)p.Size, c, al, age);
                        break;
                    case 12: // 星芒
                        Sparkle(g, x, y, (float)p.Size, c, (float)p.Rot);
                        break;
                    case 13: // 烤肠
                        Sausage(g, x, y, (float)p.Size, al, (float)(age * p.Spin));
                        break;
                    case 14: // 蒸汽
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(al * 0.5), p.C.R, p.C.G, p.C.B)))
                            g.FillEllipse(sb, x - (float)p.Size / 2, y - (float)p.Size / 2, (float)p.Size, (float)p.Size);
                        break;
                }
            }
        }

        // ---------- 矢量图形 ----------
        void Flower(Graphics g, Color c, float x, float y, float r, float rot)
        {
            GraphicsState gs = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(rot * 57.3f);
            using (SolidBrush petal = new SolidBrush(Color.FromArgb(c.A / 2 + c.A / 2, c.R, c.G, c.B)))
            using (SolidBrush core = new SolidBrush(Color.FromArgb(c.A, 255, 232, 150)))
            {
                for (int i = 0; i < 5; i++)
                {
                    float ang = i * 72f;
                    GraphicsState g2 = g.Save();
                    g.RotateTransform(ang);
                    g.FillEllipse(petal, -r * 0.45f, -r, r * 0.9f, r * 1.05f);
                    g.Restore(g2);
                }
                g.FillEllipse(core, -r * 0.3f, -r * 0.3f, r * 0.6f, r * 0.6f);
            }
            g.Restore(gs);
        }

        void Hands(Graphics g, Color c, float x, float y, float r, float clap)
        {
            float off = r * 0.55f * (1f - Math.Abs(clap) * 0.5f);
            using (SolidBrush b = new SolidBrush(c))
            using (SolidBrush b2 = new SolidBrush(Color.FromArgb(Math.Max(0, (int)(c.A * 0.75)), c.R, c.G, c.B)))
            {
                g.FillEllipse(b, x - off - r, y - r * 1.1f, r * 1.7f, r * 2.2f);
                g.FillEllipse(b2, x + off - r * 0.7f, y - r * 1.1f, r * 1.7f, r * 2.2f);
                if (clap > 0.75f)
                {
                    using (Pen pn = new Pen(Color.FromArgb(255, 255, 210, 120), 2f))
                    {
                        g.DrawLine(pn, x, y - r * 1.5f, x, y - r * 2.1f);
                        g.DrawLine(pn, x - r * 0.9f, y - r * 1.2f, x - r * 1.5f, y - r * 1.7f);
                        g.DrawLine(pn, x + r * 0.9f, y - r * 1.2f, x + r * 1.5f, y - r * 1.7f);
                    }
                }
            }
        }

        void Coin(Graphics g, float x, float y, float r, int al, float rot)
        {
            float w = (float)Math.Abs(Math.Cos(rot)) * r;
            if (w < r * 0.18f) w = r * 0.18f;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(al, 255, 209, 102)))
            using (Pen pn = new Pen(Color.FromArgb(al, 190, 120, 20), Math.Max(1f, r * 0.16f)))
            {
                g.FillEllipse(b, x - w, y - r, w * 2, r * 2);
                g.DrawEllipse(pn, x - w, y - r, w * 2, r * 2);
            }
            using (SolidBrush t = new SolidBrush(Color.FromArgb(al, 150, 80, 10)))
            using (Font f = new Font("Microsoft YaHei UI", Math.Max(7f, r * 1.15f), FontStyle.Bold))
                g.DrawString("¥", f, t, x - r * 0.42f, y - r * 0.78f);
        }

        void Fish(Graphics g, float x, float y, float r, int al, double age)
        {
            double knock = Math.Abs(Math.Sin(age * 3.4));
            float dy = (float)knock * 5f;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(al, 158, 106, 52)))
            using (SolidBrush b2 = new SolidBrush(Color.FromArgb(al, 214, 160, 96)))
            {
                g.FillEllipse(b, x - r, y - r * 0.62f + dy, r * 2, r * 1.24f);
                g.FillEllipse(b2, x - r * 0.5f, y - r * 0.46f + dy, r, r * 0.52f);
                using (Pen pn = new Pen(Color.FromArgb(al, 96, 58, 24), 2f))
                    g.DrawArc(pn, x - r, y - r * 0.62f + dy, r * 2, r * 1.24f, 20, 140);
            }
            GraphicsState gs = g.Save();
            g.TranslateTransform(x + r * 0.95f, y - r * 0.95f + dy - (float)knock * 16f);
            g.RotateTransform((float)(-40 + knock * 55));
            using (SolidBrush wood = new SolidBrush(Color.FromArgb(al, 236, 200, 150)))
            {
                g.FillRectangle(wood, -3, -r * 0.9f, 6, r * 0.9f);
                g.FillEllipse(wood, -r * 0.3f, -r * 1.25f, r * 0.6f, r * 0.6f);
            }
            g.Restore(gs);
        }

        void Bubble(Graphics g, string txt, float x, float y, float size, Color c, int al)
        {
            if (string.IsNullOrEmpty(txt)) return;
            using (Font f = new Font("Microsoft YaHei UI", Math.Max(8f, size), FontStyle.Bold))
            {
                SizeF sz = g.MeasureString(txt, f);
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(Math.Min(150, al), 30, 18, 60)))
                    g.FillEllipse(bg, x - sz.Width / 2 - 8, y - sz.Height / 2 - 4, sz.Width + 16, sz.Height + 8);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(al, c.R, c.G, c.B)))
                    g.DrawString(txt, f, b, x - sz.Width / 2, y - sz.Height / 2);
            }
        }

        void Like(Graphics g, float x, float y, float r, Color c, int al, float bob)
        {
            y += bob;
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillRectangle(b, x, y - r * 0.15f, r * 0.75f, r * 0.95f);            // 手腕
                GraphicsPath gp = new GraphicsPath();
                gp.AddBezier(
                    new PointF(x + r * 0.75f, y + r * 0.8f),
                    new PointF(x + r * 0.7f, y + r * 0.1f),
                    new PointF(x + r * 0.95f, y - r * 0.2f),
                    new PointF(x + r * 1.0f, y - r * 0.75f));
                gp.AddBezier(
                    new PointF(x + r * 1.0f, y - r * 0.75f),
                    new PointF(x + r * 1.5f, y - r * 0.85f),
                    new PointF(x + r * 1.9f, y - r * 0.55f),
                    new PointF(x + r * 1.85f, y - r * 0.05f));
                gp.AddBezier(
                    new PointF(x + r * 1.85f, y - r * 0.05f),
                    new PointF(x + r * 1.8f, y + r * 0.6f),
                    new PointF(x + r * 1.3f, y + r * 0.85f),
                    new PointF(x + r * 0.75f, y + r * 0.8f));
                gp.CloseFigure();
                g.FillPath(b, gp);
                gp.Dispose();
            }
        }

        void Packet(Graphics g, float x, float y, float r, int al, float rot)
        {
            GraphicsState gs = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(rot * 57.3f * 0.25f);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(al, 224, 56, 66)))
            using (SolidBrush g2 = new SolidBrush(Color.FromArgb(al, 255, 209, 102)))
            using (SolidBrush seal = new SolidBrush(Color.FromArgb(al, 255, 236, 170)))
            {
                g.FillRectangle(b, -r * 0.7f, -r, r * 1.4f, r * 2f);
                g.FillPolygon(g2, new PointF[] {
                    new PointF(-r * 0.7f, -r), new PointF(r * 0.7f, -r), new PointF(0, r * 0.1f) });
                g.FillEllipse(seal, -r * 0.22f, -r * 0.35f, r * 0.44f, r * 0.44f);
            }
            g.Restore(gs);
        }

        void Trophy(Graphics g, float x, float y, float r, int al, double age)
        {
            using (SolidBrush beam = new SolidBrush(Color.FromArgb(Math.Min(70, al / 3), 255, 232, 150)))
                g.FillPolygon(beam, new PointF[] {
                    new PointF(x - r * 1.6f, y + r * 3f), new PointF(x + r * 1.6f, y + r * 3f),
                    new PointF(x + r * 0.4f, y - r * 1.2f), new PointF(x - r * 0.4f, y - r * 1.2f) });
            using (SolidBrush gold = new SolidBrush(Color.FromArgb(al, 255, 199, 74)))
            using (Pen pn = new Pen(Color.FromArgb(al, 198, 132, 24), Math.Max(1.5f, r * 0.1f)))
            {
                g.FillEllipse(gold, x - r, y - r * 1.5f, r * 2, r * 1.7f);
                g.DrawEllipse(pn, x - r, y - r * 1.5f, r * 2, r * 1.7f);
                g.FillRectangle(gold, x - r * 0.18f, y + r * 0.1f, r * 0.36f, r * 0.7f);
                g.FillRectangle(gold, x - r * 0.6f, y + r * 0.8f, r * 1.2f, r * 0.28f);
                g.DrawArc(pn, x - r * 1.35f, y - r * 1.2f, r * 0.7f, r * 0.9f, 90, 180);
                g.DrawArc(pn, x + r * 0.65f, y - r * 1.2f, r * 0.7f, r * 0.9f, 90, 180);
            }
        }

        void Stick(Graphics g, float x, float y, float r, Color c, int al, double age, double spin)
        {
            double ang = Math.Sin(age * 5 + x * 0.02 + spin) * 0.55;
            GraphicsState gs = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform((float)(ang * 57.3));
            using (SolidBrush b = new SolidBrush(Color.FromArgb(al, c.R, c.G, c.B)))
            {
                g.FillRectangle(b, -3, -r, 6, r * 2);
                g.FillEllipse(new SolidBrush(Color.FromArgb(al, 255, 255, 225)), -6, -r - 7, 12, 12);
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(Math.Min(70, al / 3), c.R, c.G, c.B)))
                    g.FillEllipse(halo, -13, -r - 14, 26, 26);
            }
            g.Restore(gs);
        }

        void Koi(Graphics g, float x, float y, float r, Color c, int al, double age)
        {
            float bob = (float)Math.Sin(age * 3) * 8f;
            y += bob;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(al, c.R, c.G, c.B)))
            using (SolidBrush w = new SolidBrush(Color.FromArgb(al, 255, 255, 255)))
            {
                g.FillEllipse(b, x - r, y - r * 0.5f, r * 1.9f, r);
                g.FillPolygon(w, new PointF[] {
                    new PointF(x - r * 0.95f, y), new PointF(x - r * 1.6f, y - r * 0.55f),
                    new PointF(x - r * 1.6f, y + r * 0.55f) });
                g.FillEllipse(w, x - r * 0.1f, y - r * 0.42f, r * 0.5f, r * 0.42f);
                using (SolidBrush eye = new SolidBrush(Color.FromArgb(al, 40, 30, 40)))
                    g.FillEllipse(eye, x + r * 0.55f, y - r * 0.18f, r * 0.16f, r * 0.16f);
            }
        }

        void Sparkle(Graphics g, float x, float y, float r, Color c, float rot)
        {
            GraphicsState gs = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(rot * 57.3f * 0.4f);
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillPolygon(b, new PointF[] {
                    new PointF(0, -r * 1.8f), new PointF(r * 0.42f, -r * 0.42f),
                    new PointF(r * 1.8f, 0), new PointF(r * 0.42f, r * 0.42f),
                    new PointF(0, r * 1.8f), new PointF(-r * 0.42f, r * 0.42f),
                    new PointF(-r * 1.8f, 0), new PointF(-r * 0.42f, -r * 0.42f) });
            }
            g.Restore(gs);
        }

        void Sausage(Graphics g, float x, float y, float r, int al, float rot)
        {
            GraphicsState gs = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(rot * 57.3f);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(al, 214, 108, 74)))
            using (SolidBrush stick = new SolidBrush(Color.FromArgb(al, 236, 208, 160)))
            using (Pen pn = new Pen(Color.FromArgb(al, 150, 60, 40), Math.Max(1.5f, r * 0.1f)))
            {
                g.FillRectangle(stick, r * 0.7f, -2.5f, r * 1.1f, 5f);
                g.FillEllipse(b, -r, -r * 0.42f, r * 1.8f, r * 0.84f);
                g.DrawEllipse(pn, -r, -r * 0.42f, r * 1.8f, r * 0.84f);
                using (SolidBrush hl = new SolidBrush(Color.FromArgb(Math.Min(200, al), 255, 190, 150)))
                    g.FillEllipse(hl, -r * 0.7f, -r * 0.3f, r * 1.1f, r * 0.22f);
            }
            g.Restore(gs);
        }
    }
}
