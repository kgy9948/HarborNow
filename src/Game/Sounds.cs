// HarborNow 소리와 음악 (모두 계산으로 만듦)
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NowPlay
{
    internal static class Sounds
    {
        static readonly int[] Penta = { 0, 2, 4, 7, 9 }; static int Deg(int d, int root = 62) { int o = (int)Math.Floor(d / 5.0); return root + o * 12 + Penta[d - o * 5]; }
        static float[] Arp(int[] d, double step, double tail, double g = 0.6) { var l = new List<object>(); for (int i = 0; i < d.Length; i++) { l.Add(Syn.Bell(Syn.Hz(Deg(d[i], 74)), tail, 5, 1, 2, 3.01)); l.Add(i * step); l.Add(g); } return Syn.Room(Syn.Mix(d.Length * step + tail, l.ToArray()), 0.45, 2.4, 0.7); }
        public static Dictionary<string, float[][]> Effects()
        {
            var d = new Dictionary<string, float[][]>(); Action<string, float[][]> A = (n, s) => { lock (d) d[n] = s; }; Func<float[], double, float[]> L = Syn.Lvl;
            Parallel.Invoke(new ParallelOptions { MaxDegreeOfParallelism = 4 },
                () => { var h = Syn.Mix(2.8, Syn.Saw(73.4, 2.4, 700, 420, 1, 0.004, 0.12, 2.0), 0, 0.9, Syn.Saw(110, 2.4, 600, 380, 1, 0.005, 0.15, 2.0), 0.02, 0.6, Syn.Noise(2.2, 60, 500, 0.8, 5, 0.2), 0, 0.10); A("horn", new[] { L(Syn.Norm(Syn.Room(h, 0.7, 4, 1.8)), 0.8) }); },
                () => { var s = new float[8][]; for (int i = 0; i < 8; i++) s[i] = L(Syn.Room(Syn.Mix(0.9, Syn.Bell(Syn.Hz(Deg(i, 74)), 0.8, 5, 1, 2, 3.01), 0, 0.8, Syn.Bell(Syn.Hz(Deg(i + 2, 74)), 0.8, 6, 1, 2), 0.09, 0.6), 0.4, 2, 0.5), 0.6); A("safe", s); },
                () => { A("crash", new[] { L(Syn.Room(Syn.Mix(1.4, Syn.Drum(120, 38, 0.7, 1, 11), 0, 1, Syn.Noise(1.2, 150, 2500, 4, 12), 0, 0.8, Syn.Noise(0.3, 900, 6000, 16, 13), 0.03, 0.5), 0.5, 2.6, 0.9), 0.85) }); A("flare", new[] { L(Syn.Mix(1.4, Syn.Noise(0.9, 700, 6000, 3, 21, 0.25), 0, 0.5, Syn.Drum(160, 60, 0.4, 0.9, 22), 0.65, 0.8, Syn.Noise(0.7, 1500, 8000, 6, 23), 0.65, 0.4), 0.7) }); },
                () => { A("see", new[] { L(Syn.Bell(Syn.Hz(Deg(8, 74)), 0.25, 14, 1, 2), 0.18), L(Syn.Bell(Syn.Hz(Deg(10, 74)), 0.25, 14, 1, 2), 0.18) }); A("ghostgone", new[] { L(Syn.Room(Syn.Mix(1.6, Syn.Tone(880, 220, 1.4, 2.4), 0, 0.5, Syn.Bell(Syn.Hz(86), 1.2, 3, 1, 1.5, 2.2), 0.1, 0.5), 0.6, 3, 1), 0.6) }); A("ghost", new[] { L(Syn.Room(Syn.Tone(196, 147, 1.6, 1.4, 0, 0.3), 0.6, 3, 1), 0.45) }); },
                () => { A("night", new[] { L(Arp(new[] { 0, 2, 3, 5 }, 0.16, 1.2), 0.6) }); A("dawn", new[] { L(Arp(new[] { 0, 2, 4, 5, 7, 9, 10 }, 0.12, 1.6), 0.75) }); A("won", new[] { L(Arp(new[] { 0, 2, 4, 5, 7, 5, 7, 9, 10, 12 }, 0.14, 2.0), 0.8) }); A("over", new[] { L(Arp(new[] { 5, 3, 2, 0, -3 }, 0.24, 1.8), 0.7) }); },
                () => { A("offer", new[] { L(Arp(new[] { 2, 4, 7 }, 0.08, 0.8), 0.6) }); A("pick", new[] { L(Arp(new[] { 5, 7, 9, 12 }, 0.06, 0.9), 0.65) }); A("lamp", new[] { L(Arp(new[] { 7, 9 }, 0.08, 0.6), 0.5) }); A("warn", new[] { L(Syn.Tone(740, 740, 0.09, 18), 0.28) }); A("horncd", new[] { L(Syn.Tone(300, 280, 0.08, 20), 0.3) }); },
                () => { A("ship", new[] { L(Syn.Mix(0.6, Syn.Bell(392, 0.5, 7, 1, 2.4), 0, 0.4), 0.22) }); A("move", new[] { L(Syn.Bell(1200, 0.06, 40, 1, 2), 0.2) }); A("ok", new[] { L(Syn.Bell(Syn.Hz(74), 0.3, 11, 1, 2), 0.42) }); A("back", new[] { L(Syn.Bell(Syn.Hz(67), 0.3, 11, 1, 2), 0.38) }); });
            return d;
        }
        /// <summary>0 메뉴 · 1 잔잔한 밤 · 2 거친 밤 (3박자)</summary>
        public static short[] Music(int k)
        {
            double b = 60 / new[] { 88.0, 104, 132 }[k], bar = b * 3; const int bars = 24; var t = new Syn.Tape(bar * bars); int[][] ch = k == 2 ? new[] { new[] { 38, 57, 62, 65 }, new[] { 34, 58, 62, 65 }, new[] { 36, 55, 60, 64 }, new[] { 33, 57, 61, 64 } } : new[] { new[] { 38, 57, 62, 66 }, new[] { 35, 59, 62, 66 }, new[] { 31, 55, 59, 62 }, new[] { 33, 57, 61, 64 } };
            string mel = k == 0 ? "5 - 4 | 2 - - | 4 - 2 | 0 - - | 2 - 4 | 5 - 7 | 4 - - | - - - | 7 - 5 | 4 - 5 | 2 - - | 0 - 2 | 4 - 2 | 0 - -1 | 0 - - | - - - | 5 - 7 | 9 - 7 | 5 - 4 | 2 - - | 4 5 4 | 2 - 0 | 0 - - | - - -" : k == 1 ? "0 2 4 | 5 - 4 | 2 - 4 | 0 - - | 4 5 7 | 9 - 7 | 5 - 4 | 2 - - | 5 - 7 | 4 - 2 | 0 2 0 | -1 - - | 2 - 4 | 5 - 2 | 0 - - | - - - | 9 - 7 | 5 - 7 | 4 - 5 | 2 - - | 0 2 4 | 2 - -1 | 0 - - | - - -" : "5 5 7 | 5 - 4 | 2 4 2 | 0 - - | 5 5 7 | 9 - 7 | 5 7 5 | 4 - - | 9 9 7 | 5 - 7 | 4 5 4 | 2 - - | 0 2 4 | 5 - 4 | 2 - 0 | 0 - - | 5 7 9 | 10 - 9 | 7 9 7 | 5 - - | 4 5 7 | 4 - 2 | 0 - - | - - -"; var m = mel.Split(new[] { ' ', '|' }, StringSplitOptions.RemoveEmptyEntries); int[] minor = { 0, 3, 5, 7, 10 }; Func<int, int> dg = q => { int o = (int)Math.Floor(q / 5.0); return 74 + o * 12 + (k == 2 ? minor : Penta)[q - o * 5]; };
            for (int i = 0; i < m.Length; i++) { int q; if (m[i] == "-" || !int.TryParse(m[i], out q)) continue; int n = dg(q); t.Add(t.Get("m" + n, () => Syn.Bell(Syn.Hz(n), 2.0, 2.6, 1, 2, 3.01, 5.2)), i * b, k == 0 ? 0.20 : 0.18, -0.15); if (k == 1 && i % 6 == 0) t.Add(t.Get("f" + n, () => Syn.Tone(Syn.Hz(n - 12), Syn.Hz(n - 12), b * 3, 0.7, 0, 0.15)), i * b, 0.10, 0.3); }
            for (int i = 0; i < bars; i++) { var c = ch[(k == 0 ? i / 2 : i) % 4]; double t0 = i * bar; t.Add(t.Get("b" + c[0], () => Syn.Tone(Syn.Hz(c[0]), Syn.Hz(c[0]), bar, 1.2, 0, 0.02)), t0, 0.34); for (int q = 1; q < 3; q++) for (int j = 1; j < 4; j++) { int n = c[j]; t.Add(t.Get("p" + n, () => Syn.Bell(Syn.Hz(n), 0.9, 6, 1, 2)), t0 + q * b, k == 0 ? 0.045 : 0.06, (j - 2) * 0.4); } if (i % 2 == 0) for (int j = 1; j < 4; j++) { int n = c[j]; t.Add(t.Get("s" + n, () => Syn.Saw(Syn.Hz(n), bar * 2.2, 700, 500, 0.5, 0.006, 0.7, bar * 1.8)), t0, 0.045, (j - 2) * 0.6); } if (k == 2) { t.Add(t.Get("dr", () => Syn.Drum(130, 52, 0.4, 0.4, 31)), t0, 0.42); t.Add(t.Get("dr", null), t0 + 2 * b, 0.20); for (int q = 0; q < 6; q++) t.Add(t.Get("sh", () => Syn.Noise(0.07, 4000, 11000, 50, 32)), t0 + q * b / 2, q % 2 == 0 ? 0.05 : 0.08, 0.3); } }
            t.Echo(b * 1.5, 0.34); return t.Done(1.05);
        }
    }
}
