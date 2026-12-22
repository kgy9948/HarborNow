// 밤바다 규칙: 등대 빛 · 배 · 바위 · 안개 · 유령선. 1초에 120번 같은 간격 (같은 씨앗 · 같은 입력 → 같은 결과). 길이는 미터 비슷한 단위.
using System;
using System.Collections.Generic;
using System.Linq;

namespace NowPlay
{
    [Flags] internal enum B { Left = 1, Right = 2, Wide = 4, Narrow = 8, Horn = 16, Flare = 32, Slow = 64 }
    internal struct Cmd { public double Aim; public bool Point; public double Turn, Focus, Wheel; public V3 At; public bool Horn, Flare; }
    internal struct L2 { public string Ko, En; public string Get(bool en) => en ? En : Ko; public static implicit operator L2(string s) { int i = s.IndexOf('|'); return i < 0 ? new L2 { Ko = s, En = s } : new L2 { Ko = s.Substring(0, i), En = s.Substring(i + 1) }; } }
    internal struct Ev { public string Name; public V3 P; public double Val; public int I; }
    internal enum Kind { Boat, Ferry, Courier, Ghost }
    internal sealed class KindDef { public L2 Name; public double Speed, Turn, R; public int Score; public uint Color; }
    internal sealed class Ship { public int Id; public Kind K; public KindDef D; public V3 P; public double Yaw, Lit, Know, Wait, Age, Danger, Burn, Speed, Sink, Gone; public bool Safe, InBeam; public double Seen; public int Side; }
    internal sealed class Rock { public V3 P; public double R; public int Seed; public bool Buoy; }
    internal sealed class Fog { public V3 P, V; public double R, Hp = 1; }
    internal sealed class Flare { public V3 P; public double T; }
    internal sealed class Upg { public string Id; public L2 Name, Desc; public int Max; public Upg(string id, L2 n, L2 d, int max) { Id = id; Name = n; Desc = d; Max = max; } }
    internal sealed class Night { public L2 Title, Say; public int Boats, Ferries, Couriers, Ghosts, Rocks, Fogs; public double Gap; }

    internal static class Def
    {
        public static readonly KindDef[] Kinds =
        {
            new KindDef { Name = "고깃배|Fishing boat", Speed = 3.6, Turn = 1.15, R = 1.0, Score = 100, Color = 0xFFC46A }, new KindDef { Name = "여객선|Ferry", Speed = 2.7, Turn = 0.62, R = 1.7, Score = 250, Color = 0xFFF1C8 },
            new KindDef { Name = "급행선|Courier", Speed = 6.0, Turn = 1.5, R = 0.9, Score = 180, Color = 0x7FE0FF }, new KindDef { Name = "유령선|Ghost ship", Speed = 3.0, Turn = 0.8, R = 1.4, Score = 150, Color = 0x9CFFC8 },
        };
        public static readonly Upg[] Upgs =
        {
            new Upg("range", "더 밝은 등|Brighter lamp", "빛이 15% 더 멀리 감|The beam reaches 15% farther", 3), new Upg("wide", "큰 렌즈|Larger lens", "빛이 18% 더 넓어짐|The beam is 18% wider", 3), new Upg("turn", "기름칠한 톱니|Oiled gears", "등이 30% 빨리 돌아감|The lamp turns 30% faster", 2), new Upg("know", "밝은 눈|Sharp lookout", "배가 바위를 2초 더 기억함|Ships remember rocks 2 s longer", 3),
            new Upg("flare", "조명탄 상자|Flare crate", "밤마다 조명탄 +1|One more flare each night", 3), new Upg("horn", "큰 뱃고동|Great horn", "뱃고동을 35% 자주 울림|The horn is ready 35% sooner", 2), new Upg("tug", "예인선|Tugboat", "항구 가까이 온 배는 스스로 길을 찾음|Ships near the harbour find their own way", 2), new Upg("buoy", "등부표|Light buoys", "바위 셋 옆에 작은 등을 띄움|Three rocks get a small light", 3),
            new Upg("fast", "순풍|Fair wind", "빛을 받은 배가 20% 빨라짐|Lit ships sail 20% faster", 2), new Upg("life", "구명정|Lifeboat", "놓칠 수 있는 배 +1|You can lose one more ship", 9), new Upg("burn", "성스러운 불빛|Holy light", "유령선이 40% 빨리 사라짐|Ghost ships fade 40% faster", 2), new Upg("fog", "해풍|Sea breeze", "안개가 빨리 걷힘|Fog clears faster in the light", 2),
        };
        public static readonly Night[] Nights =
        {
            new Night { Title = "첫 불빛|First Light", Say = "빛을 받은 배만 바위를 보고 피합니다. 어두운 배는 똑바로만 갑니다.|Only a lit ship can see the rocks and steer. In the dark it sails straight.", Boats = 7, Rocks = 9, Gap = 7.5 },
            new Night { Title = "여객선|The Ferry", Say = "빛을 좁히면 멀리, 넓히면 가까이 여러 척을 비춥니다.|Narrow the beam to reach far, widen it to cover several ships nearby.", Boats = 8, Ferries = 2, Rocks = 12, Gap = 6.4 },
            new Night { Title = "급행|Express", Say = "하늘색 급행선은 빠릅니다. 뱃고동을 울리면 배가 잠깐 멈춥니다.|The blue courier is fast. Sound the horn to make ships wait.", Boats = 8, Ferries = 2, Couriers = 3, Rocks = 14, Gap = 5.6 },
            new Night { Title = "안개|Fog", Say = "안개는 빛을 막습니다. 비추고 있으면 걷힙니다. 조명탄은 안개 위에서도 밝습니다.|Fog blocks the beam but clears while you light it. Flares shine through.", Boats = 10, Ferries = 2, Couriers = 3, Rocks = 14, Fogs = 3, Gap = 5.2 },
            new Night { Title = "유령선|The Ghost Ship", Say = "초록 유령선은 배를 들이받습니다. 계속 비추면 사라집니다.|The green ghost ship rams others. Hold the light on it until it fades.", Boats = 10, Ferries = 2, Couriers = 3, Ghosts = 3, Rocks = 15, Gap = 5.4 },
            new Night { Title = "바위 숲|Forest of Stone", Say = "바위가 많습니다. 위험한 배에는 느낌표가 뜹니다.|Rocks everywhere. A mark appears over ships in danger.", Boats = 12, Ferries = 3, Couriers = 4, Ghosts = 2, Rocks = 22, Fogs = 2, Gap = 5.0 },
            new Night { Title = "가장 긴 밤|The Longest Night", Say = "마지막 밤입니다. 모두 데려오세요.|The last night. Bring them all home.", Boats = 15, Ferries = 5, Couriers = 6, Ghosts = 5, Rocks = 20, Fogs = 4, Gap = 4.5 },
        };
    }

    internal sealed class Game
    {
        public const double Dt = 1 / 120.0, HalfX = 48, Top = 40, Bottom = -26, HitK = 0.8; public static readonly V3 Tower = new V3(0, -23, 0), Harbor = new V3(13, -25.5, 0);
        public readonly int Mode; readonly Rng _r; public readonly List<Ship> Ships = new List<Ship>(); public readonly List<Rock> Rocks = new List<Rock>(); public readonly List<Fog> Fogs = new List<Fog>(); public readonly List<Flare> Flares = new List<Flare>(); public readonly List<Ev> Cues = new List<Ev>();
        public double Time, NightT, Aim, Focus = 0.5, HornCd, HornT, Score, PhaseT; public int NightN, Lives = 3, Saved, Lost, Chain, BestChain, Total, Flare, GhostsGone, NightLost, NightSaved, Stars; public string Phase = "ready"; public bool Over, Won; public Upg[] Offer; public readonly Dictionary<string, int> Up = new Dictionary<string, int>(); public Night N; readonly Queue<KeyValuePair<double, Kind>> _plan = new Queue<KeyValuePair<double, Kind>>(); int _id, _side; double _known;
        public int Left => _plan.Count(p => p.Value != Kind.Ghost) + Ships.Count(s => s.K != Kind.Ghost && s.Sink <= 0 && !s.Safe);
        /// <summary>mode 0 일곱 밤 · 1 끝없는 밤 · 2 오늘의 밤 (날짜로 정한 씨앗)</summary>
        public Game(int mode, ulong seed, int night = 0) { Mode = mode; _r = new Rng(seed); NightN = night; for (int i = 0; i < night; i++) { var p = Def.Upgs[_r.Int(4)]; if (Lv(p.Id) < p.Max) Up[p.Id] = Lv(p.Id) + 1; } StartNight(); }
        public int Lv(string k) { int v; return Up.TryGetValue(k, out v) ? v : 0; } void Cue(string n, V3 p = default(V3), double v = 0, int i = 0) { if (Cues.Count < 400) Cues.Add(new Ev { Name = n, P = p, Val = v, I = i }); }
        public double Half => Mth.Lerp(0.42, 0.095, Focus) * (1 + 0.18 * Lv("wide")); public double Range => Mth.Lerp(27, 66, Focus) * (1 + 0.15 * Lv("range")); double Memory => 2.4 + 2 * Lv("know"); public double HornMax => 14 * Math.Pow(0.65, Lv("horn"));
        /// <summary>끝없는 밤 · 오늘의 밤에서 n 번째 밤</summary>
        Night Make(int n) { if (Mode == 0) return Def.Nights[Math.Min(n, 6)]; double k = n + (Mode == 2 ? 2 : 0); return new Night { Title = "밤 " + (n + 1) + "|Night " + (n + 1), Say = n == 0 ? "모두 항구로 데려오세요.|Bring them all home." : "", Boats = (int)(7 + k * 1.1), Ferries = (int)(1 + k * 0.45), Couriers = (int)(k * 0.7), Ghosts = k < 2 ? 0 : (int)(k * 0.55), Rocks = (int)Math.Min(24, 10 + k * 1.4), Fogs = k < 3 ? 0 : Math.Min(5, (int)(k * 0.5)), Gap = Math.Max(2.5, 7.2 - k * 0.42) }; }
        void StartNight()
        {
            N = Make(NightN); Ships.Clear(); Rocks.Clear(); Fogs.Clear(); Flares.Clear(); _plan.Clear(); NightT = 0; int redo = 0; again: Rocks.Clear(); NightLost = NightSaved = 0; Flare = 1 + Lv("flare") + (NightN >= 3 || Mode > 0 ? 1 : 0); HornCd = 0; HornT = 0; Phase = "ready"; PhaseT = 0; int tries = 0;
            while (Rocks.Count < N.Rocks && tries++ < 4000) { double r = _r.Range(1.3, 3.0); V3 p = new V3(_r.Range(-HalfX + 5, HalfX - 5), _r.Range(-15, 31), 0); if ((p - Tower).Len < 11 + r || (p - Harbor).Len < 12 + r || Rocks.Any(q => (q.P - p).Len < q.R + r + 5.2)) continue; Rocks.Add(new Rock { P = p, R = r, Seed = _r.Int(1000) }); }
            foreach (var r in Rocks.OrderBy(q => Math.Abs((q.P - Harbor).X * 0.6) + (q.P - Harbor).Len * 0.3).Take(3 * Lv("buoy"))) r.Buoy = true; Flow(); if (redo++ < 12 && !AllReach()) goto again;
            for (int i = 0; i < N.Fogs; i++) Fogs.Add(new Fog { P = new V3(_r.Range(-34, 34), _r.Range(0, 28), 0), R = _r.Range(7.5, 11), V = new V3(_r.Range(-0.6, 0.6), _r.Range(-0.35, 0.2), 0) });
            var l = new List<Kind>(); Action<Kind, int> add = (k, n) => { for (int i = 0; i < n; i++) l.Add(k); }; add(Kind.Boat, N.Boats); add(Kind.Ferry, N.Ferries); add(Kind.Courier, N.Couriers); add(Kind.Ghost, N.Ghosts); for (int i = l.Count - 1; i > 0; i--) { int j = _r.Int(i + 1); var t = l[i]; l[i] = l[j]; l[j] = t; } int bi = l.IndexOf(Kind.Boat); if (bi > 0) { l[bi] = l[0]; l[0] = Kind.Boat; }
            double at = 1; foreach (var k in l) { _plan.Enqueue(new KeyValuePair<double, Kind>(at, k)); at += N.Gap * _r.Range(0.6, 1.35) * (k == Kind.Ghost ? 0.5 : 1); } Total = l.Count(k => k != Kind.Ghost); Cue("night", default(V3), NightN);
        }

        // ── 길 (빛을 본 배가 따라감) ──
        const int GX = 98, GY = 72; const double Cell = 1; readonly double[] _d = new double[GX * GY]; static int Ix(double x) => (int)Math.Floor(x + GX / 2); static int Iy(double y) => (int)Math.Floor(y + 28); static V3 Pos(int i, int j) => new V3(i - GX / 2 + 0.5, j - 28 + 0.5, 0);
        void Flow()
        {
            var cost = new double[GX * GY]; for (int i = 0; i < GX; i++) for (int j = 0; j < GY; j++) { V3 p = Pos(i, j); double c = 1; foreach (var r in Rocks) { double q = (r.P - p).Len - r.R; if (q < 2.3) c = 1e9; else if (q < 4) c = Math.Max(c, 1 + (4 - q) * 2.4); } if ((p - Tower).Len < 8.5 || p.Y < -22 && p.X < 8) c = 1e9; cost[i * GY + j] = c; _d[i * GY + j] = 1e9; }
            var pq = new SortedSet<Tuple<double, int>>(); int h = Ix(Harbor.X) * GY + Iy(Harbor.Y + 1); cost[h] = 1; _d[h] = 0; pq.Add(Tuple.Create(0.0, h)); while (pq.Count > 0) { var m = pq.Min; pq.Remove(m); int c = m.Item2; if (m.Item1 > _d[c]) continue; int i = c / GY, j = c % GY; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { int p = i + a, q = j + b; if (a == 0 && b == 0 || p < 0 || q < 0 || p >= GX || q >= GY) continue; double w = cost[p * GY + q]; if (w > 1e8) continue; if (a != 0 && b != 0 && (cost[i * GY + q] > 1e8 || cost[p * GY + j] > 1e8)) continue; double nd = m.Item1 + w * (a != 0 && b != 0 ? 1.4142 : 1); if (nd < _d[p * GY + q] - 1e-9) { _d[p * GY + q] = nd; pq.Add(Tuple.Create(nd, p * GY + q)); } } }
        }
        bool AllReach() { for (int x = -47; x <= 47; x += 2) if (!Reach(new V3(x, Top, 0))) return false; for (int y = 6; y <= 34; y++) if (!Reach(new V3(-47.5, y, 0)) || !Reach(new V3(47.5, y, 0))) return false; return true; }
        double Dist(int i, int j) => i < 0 || j < 0 || i >= GX || j >= GY ? 1e9 : _d[i * GY + j]; public bool Reach(V3 p) => Dist(Ix(p.X), Iy(p.Y)) < 1e8;
        /// <summary>바위를 피해 항구로 가는 방향 (몇 칸 앞을 봄)</summary>
        V3 Path(V3 p) { V3 q = p; int i = Ix(p.X), j = Iy(p.Y); double best = Dist(i, j); for (int s = 0; s < 5; s++) { int bi = i, bj = j; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { double d = Dist(i + a, j + b); if (d < best) { best = d; bi = i + a; bj = j + b; } } if (bi == i && bj == j) break; i = bi; j = bj; q = Pos(i, j); } V3 v = q - p; return v.Len < 0.3 ? (Harbor - p).Norm : v.Norm; }

        // ── 빛 ──
        public bool Beam(V3 p) { V3 q = p - Tower; double l = q.Len; if (l > Range || Math.Abs(Mth.Wrap(Math.Atan2(q.X, q.Y) - Aim)) > Half + 0.6 / Math.Max(4, l)) return false; return !Blocked(p); }
        /// <summary>등대와 p 사이를 안개가 막는지</summary>
        public bool Blocked(V3 p) { V3 q = p - Tower; double l = q.Len; V3 d = q.Norm; double s = 0; foreach (var f in Fogs) { V3 c = f.P - Tower; double t = Mth.Clamp(c.Dot(d), 0, l); double e = (c - d * t).Len; double r = f.R * Math.Sqrt(Math.Max(0, f.Hp)); if (e < r) { double half = Math.Sqrt(r * r - e * e); s += Math.Max(0, Math.Min(l, c.Dot(d) + half) - Math.Max(0, c.Dot(d) - half)); } } return s > 5.5; }
        public bool Bright(V3 p) { if (Beam(p)) return true; foreach (var f in Flares) if ((f.P - p).Len < 13) return true; foreach (var r in Rocks) if (r.Buoy && (r.P - p).Len < r.R + 7) return true; return Lv("tug") > 0 && (Harbor - p).Len < 9 + 6 * Lv("tug"); }

        public void Step(Cmd c)
        {
            if (Offer != null || Over) return; Time += Dt; PhaseT += Dt; double ts = 2.6 * (1 + 0.3 * Lv("turn")); if (c.Point) Aim = Clamp(Mth.Turn(Aim, c.Aim, ts * Dt)); else Aim = Clamp(Aim + Mth.Clamp(c.Turn, -1, 1) * ts * 0.62 * Dt); Focus = Mth.Clamp(Focus + c.Focus * Dt * 1.5 + c.Wheel * 0.12, 0, 1); HornCd = Math.Max(0, HornCd - Dt); HornT = Math.Max(0, HornT - Dt);
            if (Phase == "ready") { if (PhaseT > 2.2) { Phase = "night"; PhaseT = 0; } } else if (Phase == "end") { if (PhaseT > 2.6) Finish(); return; }
            if (c.Horn && HornCd <= 0 && Phase == "night") { HornCd = HornMax; HornT = 3.2; Cue("horn", Tower); } if (c.Flare && Flare > 0 && Phase == "night") { Flare--; V3 at = new V3(Mth.Clamp(c.At.X, -HalfX, HalfX), Mth.Clamp(c.At.Y, Bottom, Top), 0); Flares.Add(new Flare { P = at, T = 9 }); Cue("flare", at); }
            for (int i = Flares.Count - 1; i >= 0; i--) if ((Flares[i].T -= Dt) <= 0) Flares.RemoveAt(i);
            foreach (var f in Fogs) { f.P = f.P + f.V * Dt; if (Math.Abs(f.P.X) > 36) f.V.X = -Math.Sign(f.P.X) * Math.Abs(f.V.X); if (f.P.Y > 30 || f.P.Y < -6) f.V.Y = (f.P.Y > 0 ? -1 : 1) * Math.Abs(f.V.Y); V3 q = f.P - Tower; if (Math.Abs(Mth.Wrap(Math.Atan2(q.X, q.Y) - Aim)) < Half + 0.12 && q.Len < Range + f.R) f.Hp -= Dt * (0.10 + 0.08 * Lv("fog")); } Fogs.RemoveAll(f => f.Hp <= 0.06);
            if (Phase == "night") { NightT += Dt; while (_plan.Count > 0 && _plan.Peek().Key <= NightT) Spawn(_plan.Dequeue().Value); if (_plan.Count > 0 && Ships.Count == 0 && _plan.Peek().Key - NightT > 1.5) NightT = _plan.Peek().Key - 1.5; }
            for (int i = 0; i < Ships.Count; i++) Sail(Ships[i]); Touch(); Ships.RemoveAll(s => s.Safe && s.Gone > 1.2 || s.Sink > 3 || s.Burn >= 1 && s.K == Kind.Ghost && s.Gone > 1.2);
            if (Phase == "night" && _plan.Count == 0 && !Ships.Any(s => s.K != Kind.Ghost && !s.Safe && s.Sink <= 0) && Lives > 0) { Phase = "end"; PhaseT = 0; Stars = NightLost == 0 ? 3 : NightLost == 1 ? 2 : 1; Score += 300 * Stars; if (Stars == 3 && Lives < 3) { Lives++; Cue("lamp"); } Cue("dawn", default(V3), Stars); }
        }
        static double Clamp(double a) => Mth.Clamp(Mth.Wrap(a), -1.85, 1.85);
        void Finish() { if (Mode == 0 && NightN >= 6) { Won = true; Over = true; Cue("won"); return; } if (Mode == 2 && NightN >= 4) { Won = true; Over = true; Cue("won"); return; } var pool = Def.Upgs.Where(u => Lv(u.Id) < u.Max && (u.Id != "burn" || NightN >= 2) && (u.Id != "fog" || NightN >= 2)).ToList(); var o = new List<Upg>(); while (o.Count < 3 && pool.Count > 0) { int i = _r.Int(pool.Count); o.Add(pool[i]); pool.RemoveAt(i); } Offer = o.ToArray(); Cue("offer"); }
        public void Pick(int i) { if (Offer == null || i < 0 || i >= Offer.Length) return; var u = Offer[i]; Offer = null; Up[u.Id] = Lv(u.Id) + 1; if (u.Id == "life") Lives++; NightN++; Cue("pick"); StartNight(); }

        void Spawn(Kind k)
        {
            V3 p = default(V3); double yaw = 0; for (int t = 0; t < 40; t++) { double q = _r.D(); _side = q < 0.62 ? 0 : q < 0.81 ? 1 : 2; p = _side == 0 ? new V3(_r.Range(-42, 42), Top + 2, 0) : new V3(_side == 1 ? -HalfX - 1 : HalfX + 1, _r.Range(6, 34), 0); V3 d = Harbor - p; yaw = Math.Atan2(d.X, d.Y); if (Ships.All(s => (s.P - p).Len > 8)) break; }
            var u = new Ship { Id = ++_id, K = k, D = Def.Kinds[(int)k], P = p, Yaw = yaw, Side = _side }; u.Speed = u.D.Speed; Ships.Add(u); Cue("ship", p, 0, (int)k);
        }
        void Sail(Ship s)
        {
            s.Age += Dt; if (s.Safe) { s.Gone += Dt; s.P = s.P + V3.Dir(s.Yaw, 0) * (s.Speed * Dt * 0.7); return; } if (s.Sink > 0) { s.Sink += Dt; return; } if (s.Burn >= 1) { s.Gone += Dt; return; }
            bool br = Bright(s.P); s.InBeam = br; s.Lit = Mth.Clamp(s.Lit + (br ? Dt * 5 : -Dt * 2.5), 0, 1); double want = s.D.Speed; V3 dir;
            if (s.K == Kind.Ghost)
            {
                if (Beam(s.P) || Flares.Any(f => (f.P - s.P).Len < 13)) { s.Burn += Dt * (0.42 + 0.17 * Lv("burn")) ; want *= 0.45; if (s.Burn >= 1) { s.Burn = 1; GhostsGone++; Score += s.D.Score; Cue("ghostgone", s.P, s.D.Score); return; } } else s.Burn = Math.Max(0, s.Burn - Dt * 0.06); var t = Ships.Where(o => o.K != Kind.Ghost && !o.Safe && o.Sink <= 0).OrderBy(o => (o.P - s.P).Len).FirstOrDefault(); dir = t != null ? (t.P - s.P).Norm : V3.Dir(s.Yaw, 0); if (t == null && s.Age > 6 && _plan.Count == 0) { s.Burn = 1; return; }
            }
            else
            {
                if (br) { if (s.Know <= 0) Cue("see", s.P, 0, (int)s.K); s.Know = Memory; } else s.Know = Math.Max(0, s.Know - Dt); if (s.Know > 0) { dir = Path(s.P); V3 av = default(V3); foreach (var o in Ships) if (o != s && !o.Safe && o.Sink <= 0) { V3 q = s.P - o.P; double l = q.Len, m = s.D.R + o.D.R + 4.5; if (l < m && l > 0.01) { V3 h = V3.Dir(s.Yaw, 0), side = new V3(h.Y, -h.X, 0); double g = side.Dot(q) >= 0 ? 1 : -1; av = av + (q * (1 / l) * 0.9 + side * g) * ((m - l) / m); if (h.Dot(q) < 0 && (o.P - Harbor).Len < (s.P - Harbor).Len) want *= Mth.Clamp((l - s.D.R - o.D.R - 0.6) / 3.5, 0.12, 1); } } dir = (dir + av * 2.0).Norm; want *= 1 + 0.2 * Lv("fast"); } else dir = (Harbor - s.P).Norm;
                s.Danger = Look(s); if (HornT > 0) want = 0;
            }
            double to = Math.Atan2(dir.X, dir.Y); s.Yaw = Mth.Turn(s.Yaw, to, s.D.Turn * (s.Know > 0 || s.K == Kind.Ghost ? 1 : 0.35) * Dt); s.Speed = Mth.Damp(s.Speed, want * (s.Know > 0 ? 1 - 0.35 * Math.Min(1, Math.Abs(Mth.Wrap(to - s.Yaw))) : 1), 1.8, Dt); s.P = s.P + V3.Dir(s.Yaw, 0) * (s.Speed * Dt);
            if (s.K != Kind.Ghost && (s.P - Harbor).Len < 3.2) { s.Safe = true; Saved++; NightSaved++; Chain++; BestChain = Math.Max(BestChain, Chain); double pt = s.D.Score * (1 + 0.1 * Math.Min(20, Chain - 1)); Score += Math.Round(pt); Cue("safe", s.P, Math.Round(pt), (int)s.K); }
        }
        /// <summary>이대로 가면 몇 초 안에 부딪히는지 (0 안전 .. 1 바로 앞)</summary>
        double Look(Ship s) { if (s.Know > 1) return 0; V3 d = V3.Dir(s.Yaw, 0); double w = 0; foreach (var r in Rocks) { V3 q = r.P - s.P; double t = q.Dot(d); if (t < 0 || t > s.D.Speed * 6) continue; if ((q - d * t).Len < r.R * HitK + s.D.R) w = Math.Max(w, 1 - t / (s.D.Speed * 6)); } return w; }
        void Touch()
        {
            foreach (var s in Ships) { if (s.Safe || s.Sink > 0 || s.K == Kind.Ghost) continue; foreach (var r in Rocks) if ((r.P - s.P).Len < r.R * HitK + s.D.R * 0.7) { Crash(s, "rock"); break; } if (s.Sink <= 0 && (s.P - Tower).Len < 6.2) Crash(s, "rock"); }
            for (int i = 0; i < Ships.Count; i++) for (int j = i + 1; j < Ships.Count; j++) { var a = Ships[i]; var b = Ships[j]; if (a.Safe || b.Safe || a.Sink > 0 || b.Sink > 0 || a.Burn >= 1 || b.Burn >= 1) continue; if ((a.P - b.P).Len > (a.D.R + b.D.R) * 0.85) continue; if (a.K == Kind.Ghost && b.K == Kind.Ghost) continue; if (a.K == Kind.Ghost) { Crash(b, "ghost"); a.Burn = 1; } else if (b.K == Kind.Ghost) { Crash(a, "ghost"); b.Burn = 1; } else { Crash(a, "ship"); Crash(b, "ship"); } }
        }
        void Crash(Ship s, string why) { if (s.Sink > 0) return; s.Sink = Dt; Lost++; NightLost++; Chain = 0; Lives--; Cue("crash", s.P, 0, (int)s.K); if (Lives <= 0 && !Over) { Lives = 0; Over = true; Cue("over", s.P); } }
    }

    /// <summary>시험용 자동 등대지기: 가장 위험한 배를 비추고, 여럿이면 넓힘</summary>
    internal sealed class Bot
    {
        readonly Game _g; readonly Rng _r; readonly double _skill; double _aim, _t; Ship _s; public Bot(Game g, ulong seed, double skill) { _g = g; _r = new Rng(seed); _skill = skill; }
        public Cmd Next()
        {
            var g = _g; if (g.Offer != null) g.Pick(_r.Int(g.Offer.Length)); var c = new Cmd { Point = true }; if ((_t -= Game.Dt) <= 0) { _t = Mth.Lerp(0.8, 0.18, _skill); double b = -1; _s = null; foreach (var s in g.Ships) { if (s.Safe || s.Sink > 0 || s.Burn >= 1) continue; double w = s.K == Kind.Ghost ? 0.9 + s.Burn : s.Danger * 3 + (s.Know <= 0 ? 0.5 : -0.4 * s.Know / 3) + 0.2 * (1 - (s.P - Game.Harbor).Len / 70); if (g.Blocked(s.P)) w *= 0.7; if (w > b) { b = w; _s = s; } } if (_s != null) { V3 q = _s.P + V3.Dir(_s.Yaw, 0) * 0.6 - Game.Tower; _aim = Math.Atan2(q.X, q.Y) + (_r.D() - 0.5) * 0.12 * (1 - _skill); double need = Mth.Clamp((q.Len + 3 - 27) / 39.0, 0, 1); c.Wheel = (need - g.Focus) / 0.12; if (g.HornCd <= 0 && g.Ships.Count(s => s.Danger > 0.72) >= 2) c.Horn = true; if (g.Flare > 0 && _s.Danger > 0.75 && !g.Bright(_s.P)) { c.Flare = true; c.At = _s.P; } } } c.Aim = _aim; return c;
        }
    }
}
