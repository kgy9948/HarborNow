// 기록 저장 (data\records.json): 밤마다 별 · 순위 · 오늘의 밤 · 통계
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NowKit;

namespace NowPlay
{
    internal static class Store
    {
        public sealed class Rec { public string Name, Date; public long Score; public int Night; } static readonly int[] _stars = new int[7]; static readonly List<Rec>[] _top = { new List<Rec>(), new List<Rec>(), new List<Rec>() }; static readonly Dictionary<string, double> _st = new Dictionary<string, double>(); static bool _loaded; public static bool ReadOnly; static string FilePath => Path.Combine(Kit.DataDir, "records.json"); public static string Today => DateTime.Now.ToString("yyyy-MM-dd");
        static void Load()
        {
            if (_loaded) return; _loaded = true; if (ReadOnly) return; try { if (!File.Exists(FilePath)) return; var j = MiniJson.Parse(File.ReadAllText(FilePath, Encoding.UTF8)); var s = MiniJson.Arr(MiniJson.Get(j, "stars")) ?? new List<object>(); for (int i = 0; i < 7 && i < s.Count; i++) if (s[i] is double d) _stars[i] = (int)d; for (int m = 0; m < 3; m++) foreach (var r in MiniJson.Arr(MiniJson.Get(MiniJson.Get(j, "top"), m.ToString())) ?? new List<object>()) _top[m].Add(new Rec { Name = MiniJson.Str(r, "name") ?? "", Score = (long)MiniJson.Num(r, 0, "score"), Night = (int)MiniJson.Num(r, 0, "night"), Date = MiniJson.Str(r, "date") ?? "" }); foreach (var kv in MiniJson.Obj(MiniJson.Get(j, "stats")) ?? new Dictionary<string, object>()) if (kv.Value is double v) _st[kv.Key] = v; }
            catch (Exception e) { Kit.Log("기록 읽기 실패: " + e.Message); try { File.Copy(FilePath, FilePath + ".bad", true); } catch { } }
        }
        static void Save() { if (ReadOnly) return; try { var t = new Dictionary<string, object>(); for (int m = 0; m < 3; m++) t[m.ToString()] = _top[m].Select(r => (object)MiniJson.O("name", r.Name, "score", (double)r.Score, "night", (double)r.Night, "date", r.Date)).ToList(); string tmp = FilePath + ".tmp"; File.WriteAllText(tmp, MiniJson.Write(MiniJson.O("stars", _stars.Select(x => (object)(double)x).ToList(), "top", t, "stats", _st.ToDictionary(k => k.Key, k => (object)k.Value))), new UTF8Encoding(false)); if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null); else File.Move(tmp, FilePath); } catch (Exception e) { Kit.Log("기록 저장 실패: " + e.Message); } }
        public static int Star(int n) { Load(); return _stars[n]; } public static void SetStar(int n, int s) { Load(); if (n < 7 && s > _stars[n]) { _stars[n] = s; Save(); } } /// <summary>시작할 수 있는 마지막 밤 (0부터)</summary>
        public static int Open { get { Load(); int n = 0; while (n < 6 && _stars[n] > 0) n++; return n; } }
        public static List<Rec> Top(int m) { Load(); return _top[m]; } public static double Stat(string k) { Load(); double v; return _st.TryGetValue(k, out v) ? v : 0; } public static long TodayBest { get { Load(); return _top[2].Where(r => r.Date == Today).Select(r => r.Score).DefaultIfEmpty(0).Max(); } }
        public static int Add(int m, string name, long score, int night) { Load(); if (score <= 0) return 0; var l = _top[m]; int i = l.FindIndex(x => x.Score < score); if (i < 0) i = l.Count; l.Insert(i, new Rec { Name = name, Score = score, Night = night, Date = Today }); if (l.Count > 10) l.RemoveRange(10, l.Count - 10); Save(); return i < 10 ? i + 1 : 0; } public static void Rename(int m, int rank, string n) { Load(); if (rank >= 1 && rank <= _top[m].Count) { _top[m][rank - 1].Name = n; Save(); } }
        public static void Finish(Game g) { Load(); Action<string, double> add = (k, v) => { double o; _st.TryGetValue(k, out o); _st[k] = o + v; }; add("games", 1); add("secs", g.Time); add("saved", g.Saved); add("lost", g.Lost); add("ghosts", g.GhostsGone); _st["chain"] = Math.Max(Stat("chain"), g.BestChain); if (g.Won && g.Mode == 0) add("won", 1); Save(); } public static void Clear() { Load(); Array.Clear(_stars, 0, 7); foreach (var t in _top) t.Clear(); _st.Clear(); Save(); }
    }
}
