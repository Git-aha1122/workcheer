using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Threading;
using System.Windows.Forms;

namespace WC
{
    // 程序化合成短音效（均 ≤3 秒），无需外部音频文件
    public static class SoundFx
    {
        static readonly Random R = new Random();

        public static void Play(int fxId, bool enabled)
        {
            if (!enabled) return;
            try
            {
                var t = new Thread(delegate()
                {
                    try { BuildAndPlay(fxId); } catch { }
                });
                t.IsBackground = true;
                t.Start();
            }
            catch { }
        }

        static void BuildAndPlay(int id)
        {
            switch (id)
            {
                case 0: Firework(); break;      // 礼花
                case 1: Chime(new double[] { 659, 880 }); break;   // 送花
                case 2: Applause(); break;      // 掌声
                case 3: Coins(); break;         // 金币
                case 4: WoodFish(); break;      // 木鱼
                case 5: Chime(new double[] { 880, 1175, 1568 }); break; // 点赞
                case 6: Chime(new double[] { 523, 784 }); Money(); break; // 红包
                case 7: Fanfare(); break;       // 奖杯
                case 8: Chime(new double[] { 440, 550, 660, 880 }); break; // 荧光棒
                case 9: Glide(); break;         // 锦鲤
                case 10: Drum(); break;         // 夯爆了
                case 11: Sizzle(); break;       // 烤肠
                default: Chime(new double[] { 660, 990 }); break;
            }
        }

        static void Tone(List<float> f, double freq, double dur, double vol, double decay, double offset)
        {
            int sr = 22050;
            int start = (int)(offset * sr);
            int len = (int)(dur * sr);
            while (f.Count < start + len) f.Add(0);
            for (int i = 0; i < len; i++)
            {
                double t = (double)i / sr;
                double env = Math.Exp(-decay * t);
                double s = Math.Sin(2 * Math.PI * freq * t) * 0.6
                         + Math.Sin(2 * Math.PI * freq * 2 * t) * 0.25
                         + Math.Sin(2 * Math.PI * freq * 0.5 * t) * 0.15;
                f[start + i] += (float)(s * env * vol);
            }
        }

        static void Noise(List<float> f, double dur, double vol, double decay, double offset, double lp)
        {
            int sr = 22050;
            int start = (int)(offset * sr);
            int len = (int)(dur * sr);
            while (f.Count < start + len) f.Add(0);
            float last = 0;
            for (int i = 0; i < len; i++)
            {
                double t = (double)i / sr;
                float white = (float)(R.NextDouble() * 2 - 1);
                last = (float)(last + (white - last) * lp);   // 简易低通
                f[start + i] += (float)(last * Math.Exp(-decay * t) * vol);
            }
        }

        static void Out(List<float> f, double secs)
        {
            int sr = 22050;
            int n = (int)(sr * secs);
            while (f.Count < n) f.Add(0);
            byte[] wav = ToWav(f, n, sr);
            using (var ms = new MemoryStream(wav))
            {
                var p = new SoundPlayer(ms);
                p.PlaySync();
            }
        }

        static byte[] ToWav(List<float> f, int n, int sr)
        {
            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms))
            {
                int dataLen = n * 2;
                bw.Write(new char[] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + dataLen);
                bw.Write(new char[] { 'W', 'A', 'V', 'E' });
                bw.Write(new char[] { 'f', 'm', 't', ' ' });
                bw.Write(16); bw.Write((short)1); bw.Write((short)1);
                bw.Write(sr); bw.Write(sr * 2); bw.Write((short)2); bw.Write((short)16);
                bw.Write(new char[] { 'd', 'a', 't', 'a' });
                bw.Write(dataLen);
                for (int i = 0; i < n; i++)
                {
                    float v = f[i];
                    if (v > 0.95f) v = 0.95f;
                    if (v < -0.95f) v = -0.95f;
                    bw.Write((short)(v * 32767));
                }
                bw.Flush();
                return ms.ToArray();
            }
        }

        static void Firework()
        {
            var f = new List<float>();
            Noise(f, 0.5, 0.5, 7, 0.0, 0.4);
            Noise(f, 0.35, 0.35, 10, 0.55, 0.6);
            Tone(f, 1200, 0.3, 0.2, 8, 0.55);
            Noise(f, 0.4, 0.4, 6, 1.05, 0.5);
            Tone(f, 900, 0.35, 0.22, 7, 1.05);
            Out(f, 1.8);
        }
        static void Applause()
        {
            var f = new List<float>();
            for (double t = 0; t < 1.6; t += 0.07 + R.NextDouble() * 0.06)
                Noise(f, 0.06, 0.4, 45, t, 0.85);
            Out(f, 1.8);
        }
        static void Coins()
        {
            var f = new List<float>();
            for (double t = 0; t < 1.3; t += 0.1 + R.NextDouble() * 0.12)
            {
                Tone(f, 1600 + R.Next(900), 0.12, 0.22, 22, t);
                Tone(f, 2400 + R.Next(700), 0.08, 0.14, 30, t + 0.02);
            }
            Out(f, 1.6);
        }
        static void WoodFish()
        {
            var f = new List<float>();
            Tone(f, 420, 0.16, 0.5, 26, 0);
            Tone(f, 210, 0.22, 0.3, 18, 0);
            Noise(f, 0.05, 0.25, 60, 0, 0.9);
            Out(f, 0.5);
        }
        static void Fanfare()
        {
            var f = new List<float>();
            double[] seq = { 523, 659, 784, 1047 };
            for (int i = 0; i < seq.Length; i++) Tone(f, seq[i], 0.28, 0.32, 3.5, i * 0.16);
            Tone(f, 1047, 0.6, 0.3, 2.5, 0.64);
            Tone(f, 1319, 0.6, 0.2, 2.5, 0.64);
            Out(f, 1.5);
        }
        static void Drum()
        {
            var f = new List<float>();
            for (int i = 0; i < 4; i++)
            {
                Tone(f, 110, 0.18, 0.55, 14, i * 0.22);
                Noise(f, 0.06, 0.3, 40, i * 0.22, 0.9);
            }
            Out(f, 1.2);
        }
        static void Glide()
        {
            var f = new List<float>();
            for (int i = 0; i < 26; i++)
                Tone(f, 400 + i * 40, 0.06, 0.2, 12, i * 0.045);
            Out(f, 1.4);
        }
        static void Money()
        {
            var f = new List<float>();
            Tone(f, 700, 0.25, 0.3, 6, 0);
            Tone(f, 1050, 0.3, 0.28, 6, 0.12);
            Out(f, 0.8);
        }
        static void Sizzle()
        {
            var f = new List<float>();
            Noise(f, 1.5, 0.22, 0.9, 0, 0.75);
            Tone(f, 300, 0.2, 0.25, 8, 0.1);
            Out(f, 1.7);
        }
        static void Chime(double[] freqs)
        {
            var f = new List<float>();
            for (int i = 0; i < freqs.Length; i++) Tone(f, freqs[i], 0.4, 0.3, 6, i * 0.13);
            Out(f, 0.4 + freqs.Length * 0.13 + 0.5);
        }
    }
}
