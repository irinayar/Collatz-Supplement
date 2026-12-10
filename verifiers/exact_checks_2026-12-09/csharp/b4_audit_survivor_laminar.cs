// Published copy: absolute paths of the author's machine were replaced by relative ones (place the named input in the working directory).
// B4 second-reading audit of seven:survivor-proofs and seven:laminar (CollatzSeven_v7).
// Run: dotnet run -c Release --project ver31.csproj -- <part>   (part = a|b|c)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;

class Rule { public string Id = ""; public long R, M; public int B, V; public long R2 => R % (1L << B); public long R3 => R % P3(V);
    public static long P3(int v) { long p = 1; for (int i = 0; i < v; i++) p *= 3; return p; } }

class Node { public Node? Z, O; public bool Full; }

static class Program
{
    static readonly double ALPHA = Math.Log(2) / Math.Log(3);
    static List<Rule> Rules = new();
    static long[] Pow3 = new long[40];

    static int[] Word(long r, int d)
    {
        var w = new int[d]; long x = r;
        for (int i = 0; i < d; i++) { w[i] = (int)(x & 1); x = w[i] == 1 ? (3 * x + 1) / 2 : x / 2; }
        return w;
    }
    static string WS(int[] w) => string.Concat(w);
    // coefficient test 3^a >= 2^j
    static bool[,] OkT = new bool[1200, 1200];
    static int[] MinA = new int[5001];
    static void InitMinA()
    {
        BigInteger p3 = 1, p2 = 1; int a = 0;
        for (int j = 0; j <= 5000; j++)
        {
            if (j > 0) p2 *= 2;
            while (p3 < p2) { p3 *= 3; a++; }
            MinA[j] = a;
        }
    }
    static bool Passes(int[] w) { int a = 0; for (int j = 0; j < w.Length; j++) { a += w[j]; if (a < MinA[j + 1]) return false; } return true; }

    static void Load()
    {
        Pow3[0] = 1; for (int i = 1; i < 40; i++) Pow3[i] = Pow3[i - 1] * 3;
        var doc = JsonDocument.Parse(File.ReadAllText(@"counting_inventory_updated.json"));
        foreach (var e in doc.RootElement.GetProperty("finite_ledger").EnumerateArray())
        {
            var rl = new Rule { Id = e.GetProperty("id").GetString()!, R = e.GetProperty("residue").GetInt64(), M = e.GetProperty("modulus").GetInt64() };
            long m = rl.M; while (m % 2 == 0) { m /= 2; rl.B++; } while (m % 3 == 0) { m /= 3; rl.V++; }
            if (m != 1) throw new Exception("modulus " + rl.Id);
            Rules.Add(rl);
        }
    }

    // ---------- certification ----------
    static void Tests(long r, int d, out int desc, out int meet, out long meetM, out int a)
    {
        long x = r; a = 0; desc = 0; meet = 0; meetM = 0; long M = 1L << d;
        for (int j = 1; j <= d; j++)
        {
            if ((x & 1) == 1) { x = (3 * x + 1) / 2; a++; } else x /= 2;
            long L = checked(Pow3[a] << (d - j));
            if (desc == 0 && x < r && L < M) desc = j;
            if (meet == 0 && x % 3 == 2) { long m = (2 * x - 1) / 3; if (m > 0 && m < r && checked(2 * L) < 3 * M) { meet = j; meetM = m; } }
        }
    }

    class Pref { public long R; public int D; public int A; public bool Desc, Meet; public int[] W = Array.Empty<int>(); }

    static List<long> Unres27 = new(), Succ27 = new();
    static int[] Desc27 = new int[16384], Meet27 = new int[16384];

    static void Cert27()
    {
        int both = 0, donly = 0, monly = 0, none = 0;
        for (int i = 0; i < 16384; i++)
        {
            long r = 103 + 8192L * i;
            Tests(r, 27, out int d, out int m, out _, out _);
            Desc27[i] = d; Meet27[i] = m;
            if (d > 0 && m > 0) both++; else if (d > 0) donly++; else if (m > 0) monly++; else none++;
            if (d > 0 || m > 0) Succ27.Add(r); else Unres27.Add(r);
        }
        Console.WriteLine($"children: both {both} donly {donly} monly {monly} none {none} certified {Succ27.Count}");
    }

    static List<Pref> Extension(int toDepth)
    {
        var res = new List<Pref>(); var cur = Unres27.ToList();
        for (int d = 28; d <= toDepth; d++)
        {
            var nxt = new List<long>(); int cnt = 0, nd = 0, nm = 0, nb = 0; var aHist = new SortedDictionary<int, int>(); int noCross = 0;
            foreach (var r0 in cur)
                for (int u = 0; u < 2; u++)
                {
                    long r = r0 + ((long)u << (d - 1));
                    Tests(r, d, out int de, out int me, out _, out int a);
                    if (de > 0 || me > 0)
                    {
                        var p = new Pref { R = r, D = d, A = a, Desc = de > 0, Meet = me > 0 }; p.W = Word(r, d); res.Add(p); cnt++;
                        if (de > 0 && me > 0) nb++; else if (de > 0) nd++; else nm++;
                        if (Passes(p.W)) { noCross++; aHist[a] = aHist.GetValueOrDefault(a) + 1; }
                    }
                    else nxt.Add(r);
                }
            cur = nxt;
            Console.WriteLine($"depth {d}: new {cnt} (desc-only {nd}, meet-only {nm}, both {nb}) unresolved {cur.Count}; without crossing {noCross} [{string.Join(" ", aHist.Select(k => "a" + k.Key + ":" + k.Value))}]");
        }
        return res;
    }

    // ---------- tries over parity words ----------
    static Node Build(IEnumerable<int[]> words)
    {
        var root = new Node();
        foreach (var w in words)
        {
            var n = root;
            foreach (var b in w)
            {
                if (n.Full) break;
                if (b == 0) n = n.Z ??= new Node(); else n = n.O ??= new Node();
            }
            n.Full = true; n.Z = n.O = null;
        }
        Merge(root);
        return root;
    }
    static void Merge(Node n)
    {
        if (n.Full) return;
        if (n.Z != null) Merge(n.Z); if (n.O != null) Merge(n.O);
        if (n.Z != null && n.O != null && n.Z.Full && n.O.Full) { n.Full = true; n.Z = n.O = null; }
    }
    static void Maximal(Node n, List<int> pre, List<int[]> outp)
    {
        if (n.Full) { outp.Add(pre.ToArray()); return; }
        if (n.Z != null) { pre.Add(0); Maximal(n.Z, pre, outp); pre.RemoveAt(pre.Count - 1); }
        if (n.O != null) { pre.Add(1); Maximal(n.O, pre, outp); pre.RemoveAt(pre.Count - 1); }
    }
    static string Hist(IEnumerable<int[]> ws) => string.Join(" ", ws.GroupBy(w => w.Length).OrderBy(g => g.Key).Select(g => $"d{g.Key}x{g.Count()}"));

    // C08 state: 0 = all ones so far; 1 = first zero just read; 2 = escaped; -1 dead
    static int Step08(int s, int b) => s == 2 ? 2 : s == 0 ? (b == 1 ? 0 : 1) : (b == 1 ? 2 : -1);
    // first letter even: 1^0 0.. is not in the family (k >= 1)
    static int Step08At(int s, int b, int depth) => (depth == 0 && b == 0) ? 2 : Step08(s, b);

    // whole = true: the whole family 1^k00 is excluded; else only members of length <= T
    static (long cost, bool req, bool forb) MinCover(Node? u, int len, int a, int s, int T, bool whole, List<int> pre, List<int[]>? outp)
    {
        // node alive on entry
        if (u != null && u.Full) { outp?.Add(pre.ToArray()); return (1, true, false); }
        if (u == null) return (0, false, true);
        long cost = 0; bool req = false, forb = false; int mark = outp?.Count ?? 0;
        for (int b = 0; b < 2; b++)
        {
            int na = a + b, nl = len + 1;
            if (nl <= T && na < MinA[nl]) continue;
            int ns = Step08At(s, b, len);
            if (ns < 0) { if (whole || nl <= T) continue; ns = 2; }
            pre.Add(b);
            var c = MinCover(b == 0 ? u.Z : u.O, nl, na, ns, T, whole, pre, outp);
            pre.RemoveAt(pre.Count - 1);
            cost += c.cost; req |= c.req; forb |= c.forb;
        }
        if (!req) return (0, false, forb);
        if (!forb) { if (outp != null) { outp.RemoveRange(mark, outp.Count - mark); outp.Add(pre.ToArray()); } return (1, true, false); }
        return (cost, true, true);
    }

    static bool InTrie(Node? u, int[] w) { var n = u; foreach (var b in w) { if (n == null) return false; if (n.Full) return true; n = b == 0 ? n.Z : n.O; } return n != null && n.Full; }

    // point of the cylinder c in E_T (all T) with prescribed membership in U, as a word of length 60 (then ones)
    static int[]? Point(Node U, int[] c, bool wantInU)
    {
        var w = new List<int>(); int a = 0, s = 0;
        for (int i = 0; i < c.Length; i++) { int b = c[i]; a += b; if (a < MinA[i + 1]) return null; s = Step08At(s, b, i); if (s < 0) return null; w.Add(b); }
        int[]? Rec(int a2, int s2)
        {
            var arr = w.ToArray();
            // decide membership once the trie is left or full
            Node? n = U; foreach (var b in arr) { if (n == null || n.Full) break; n = b == 0 ? n.Z : n.O; }
            if (n != null && n.Full) return wantInU ? arr : null;
            if (n == null) return wantInU ? null : arr;
            for (int b = 1; b >= 0; b--)
            {
                int na = a2 + b, nl = w.Count + 1; if (na < MinA[nl]) continue; int ns = Step08At(s2, b, w.Count); if (ns < 0) continue;
                w.Add(b); var r = Rec(na, ns); w.RemoveAt(w.Count - 1); if (r != null) return r;
            }
            return null;
        }
        return Rec(a, s);
    }

    // number of words of length T in E_T \ U, in units 2^-T; whole family => pending words weigh 1/2
    static BigInteger Theta(Node U, int T, bool whole)
    {
        var cur = new Dictionary<(Node?, int, int), BigInteger> { [(U, 0, 0)] = 1 };
        for (int l = 0; l < T; l++)
        {
            var nxt = new Dictionary<(Node?, int, int), BigInteger>();
            foreach (var kv in cur)
            {
                var (u, a, s) = kv.Key;
                for (int b = 0; b < 2; b++)
                {
                    int na = a + b; if (na < MinA[l + 1]) continue;
                    int ns = Step08At(s, b, l); if (ns < 0) continue;
                    Node? nu = u == null ? null : (b == 0 ? u.Z : u.O);
                    if (nu != null && nu.Full) continue;
                    var key = (nu, na, ns);
                    nxt[key] = nxt.GetValueOrDefault(key) + kv.Value;
                }
            }
            cur = nxt;
        }
        // twice the count, so that halves are exact
        BigInteger tot = 0;
        foreach (var kv in cur)
        {
            if (kv.Key.Item1 != null) { /* U cylinders deeper than T */ }
            tot += kv.Value * ((whole && kv.Key.Item3 != 2) ? 1 : 2);
        }
        return tot; // units 2^-(T+1)
    }
    // exact measure of E_T\U when U may be deeper than T (whole family), units 2^-D
    static BigInteger ThetaDeep(Node U, int T, bool whole, int D)
    {
        var memo = new Dictionary<(Node?, int, int, int), BigInteger>();
        BigInteger Rec(Node? u, int len, int a, int s)
        {
            if (u != null && u.Full) return 0;
            if (len >= T && u == null)
            {
                BigInteger v = BigInteger.One << (D - len);
                if (whole && s != 2) v >>= 1;
                return v;
            }
            var key = (u, len, a, s); if (memo.TryGetValue(key, out var m)) return m;
            BigInteger tot = 0;
            for (int b = 0; b < 2; b++)
            {
                int na = a + b; if (len < T && na < MinA[len + 1]) continue;
                int ns = Step08At(s, b, len); if (ns < 0) { if (whole || len < T) continue; ns = 2; }
                tot += Rec(u == null ? null : (b == 0 ? u.Z : u.O), len + 1, na, ns);
            }
            memo[key] = tot; return tot;
        }
        return Rec(U, 0, 0, 0);
    }

    // F(T,d,a0): continuations without crossing
    static BigInteger F(int T, int d, int a0)
    {
        var cur = new Dictionary<int, BigInteger> { [a0] = 1 };
        for (int j = d + 1; j <= T; j++)
        {
            var nxt = new Dictionary<int, BigInteger>();
            foreach (var kv in cur) for (int b = 0; b < 2; b++) { int a = kv.Key + b; if (a < MinA[j]) continue; nxt[a] = nxt.GetValueOrDefault(a) + kv.Value; }
            cur = nxt;
        }
        BigInteger s = 0; foreach (var v in cur.Values) s += v; return s;
    }

    static double Log2Big(BigInteger x) => BigInteger.Log(x) / Math.Log(2);

    static void Main(string[] args)
    {
        InitMinA(); Load();
        string part = args.Length > 0 ? args[0] : "a";
        if (part == "a") PartA();
        else if (part == "b") PartB();
        else if (part == "c") PartC();
        else PartD();
    }

    // per-family form of the tail bound, exact integers
    static void PartD()
    {
        var f33 = new Dictionary<int, BigInteger> { [21] = 1 };
        var f36 = new Dictionary<int, BigInteger> { [23] = 1 };
        void Adv(ref Dictionary<int, BigInteger> d, int j) { var n = new Dictionary<int, BigInteger>(); foreach (var kv in d) for (int b = 0; b < 2; b++) { int a = kv.Key + b; if (a < MinA[j]) continue; n[a] = n.GetValueOrDefault(a) + kv.Value; } d = n; }
        for (int j = 34; j <= 36; j++) Adv(ref f33, j);
        BigInteger p30 = 1, p29 = 1; int v33 = 0, v36 = 0;
        for (int T = 36; T <= 4000; T++)
        {
            if (T > 36) { Adv(ref f33, T); Adv(ref f36, T); p30 *= 30; p29 *= 29; }
            BigInteger s33 = 0, s36 = 0; foreach (var v in f33.Values) s33 += v; foreach (var v in f36.Values) s36 += v;
            // F36 <= 2^(T-36) (29/30)^(T-36);  F33 <= 2^(T-35) (29/30)^(T-36)
            if (s36 * p30 > p29 << (T - 36)) v36++;
            if (s33 * p30 > p29 << (T - 35)) v33++;
        }
        Console.WriteLine($"per-family violations 36..4000: d33 {v33}, d36 {v36}");
    }

    static List<Rule> PureRules() => Rules.Where(r => r.V == 0).ToList();

    static (Node U, Node Pure, List<int[]> pureMin, List<long> aliveSucc, List<int[]> pureAll) Model()
    {
        var pure = PureRules();
        var pureW = pure.Select(r => Word(r.R, r.B)).ToList();
        var pureTrieNoMerge = pureW.Where(w => !pureW.Any(v => v.Length < w.Length && v.SequenceEqual(w.Take(v.Length)))).ToList();
        Console.WriteLine($"rules {Rules.Count}, pure {pure.Count}, pure antichain {pureTrieNoMerge.Count}: {string.Join(" ", pure.Select(r => r.Id + ":d" + r.B + (Passes(Word(r.R, r.B)) ? "(nocross)" : "")))}");
        var succW = Succ27.Select(r => Word(r, 27)).ToList();
        var U = Build(pureW.Concat(succW));
        int c79 = 17; var w79 = Word(65639, c79);
        var alive = Succ27.Where(r => { var w = Word(r, 27); return Passes(w) && !pureW.Any(v => v.Length <= 27 && v.SequenceEqual(w.Take(v.Length))); }).ToList();
        int cross = Enumerable.Range(0, 16384).Count(i => !Passes(Word(103 + 8192L * i, 27)));
        int inC79nocross = Enumerable.Range(0, 16384).Count(i => { var w = Word(103 + 8192L * i, 27); return Passes(w) && w79.SequenceEqual(w.Take(17)); });
        Console.WriteLine($"children with crossing {cross}, further in C79 {inC79nocross}, alive successful {alive.Count}");
        var crossNoDesc = Enumerable.Range(0, 16384).Count(i => !Passes(Word(103 + 8192L * i, 27)) && Desc27[i] == 0);
        Console.WriteLine($"crossing children without descent {crossNoDesc}");
        return (U, Build(pureW), pureTrieNoMerge, alive, pureW);
    }

    static void PartA()
    {
        Cert27();
        var (U, PureT, pureMin, alive, pureW) = Model();
        var a1 = Build(pureMin.Concat(alive.Select(r => Word(r, 27))));
        var m1 = new List<int[]>(); Maximal(a1, new List<int>(), m1);
        Console.WriteLine($"union(14 pure, alive succ): maximal {m1.Count}: {Hist(m1)}");
        var m2 = new List<int[]>(); Maximal(U, new List<int>(), m2);
        Console.WriteLine($"full U: maximal {m2.Count}: {Hist(m2)}");

        // meeting prefixes of the minimal list: maximal classes of the certified set of children
        var sT = Build(Succ27.Select(r => Word(r, 27))); // inside parent
        var mp = new List<int[]>(); Maximal(sT, new List<int>(), mp);
        // classify each maximal class by its first certificate
        var meetPref = new List<int[]>(); int descCount = 0;
        long ResOf(int[] w) { long r = 0; for (int k = 1; k <= w.Length; k++) { for (int u = 0; u < 2; u++) { long c = r + ((long)u << (k - 1)); if (Word(c, k)[k - 1] == w[k - 1]) { r = c; break; } } } return r; }
        foreach (var w in mp)
        {
            long r = ResOf(w); int d = w.Length; long rr = r; if (rr == 0) rr = 1L << d;
            Tests(r, d, out int de, out int me, out _, out _);
            if (de == 0 && me > 0) meetPref.Add(w); else descCount++;
        }
        Console.WriteLine($"maximal certified classes {mp.Count}: descent {descCount}, meeting-only {meetPref.Count}: {Hist(meetPref)}");
        var mids = Rules.Where(r => new[] { "C71", "C72", "C73", "C74", "C81", "C82" }.Contains(r.Id)).Select(r => Word(r.R, r.B)).ToList();
        var c91 = Rules.Where(r => r.Id is "C91" or "C92").Select(r => Word(r.R, r.B)).ToList();
        var R86 = mids.Concat(c91).Concat(meetPref).ToList();
        Console.WriteLine($"R86 count {R86.Count}; C79 among meeting prefixes: {meetPref.Any(w => w.SequenceEqual(Word(65639, 17)))}; hist {Hist(R86)}");
        bool anti = !R86.Any(x => R86.Any(y => !ReferenceEquals(x, y) && x.Length <= y.Length && x.SequenceEqual(y.Take(x.Length))));
        var R86T = Build(R86);
        var rm = new List<int[]>(); Maximal(R86T, new List<int>(), rm);
        Console.WriteLine($"R86 antichain {anti}; maximal of union {rm.Count}; all inside U {R86.All(w => InTrie(U, w))}");
        // identity E_27 ∩ U == E_27 ∩ R86 : no alive point of U outside R86 (check all maximal cylinders of U)
        foreach (bool whole in new[] { true, false })
        {
            // search a word alive through 27 in U but not in R86
            long bad = 0; var seen = new HashSet<(Node?, Node?, int, int, int)>();
            bool Rec(Node? u, Node? r, int len, int a, int s)
            {
                if (r != null && r.Full) return false;
                if (u == null) return false;
                if (len >= 60) return u.Full;
                if (u.Full && r == null && len >= 27) return true;
                for (int b = 0; b < 2; b++)
                {
                    int na = a + b; if (len < 27 && na < MinA[len + 1]) continue;
                    int ns = Step08At(s, b, len); if (ns < 0) { if (whole || len < 27) continue; ns = 2; }
                    var nu = u.Full ? u : (b == 0 ? u.Z : u.O);
                    var nr = r == null ? null : (b == 0 ? r.Z : r.O);
                    if (Rec(nu, nr, len + 1, na, ns)) return true;
                }
                return false;
            }
            Console.WriteLine($"E_27∩U \\ R86 nonempty (whole={whole}): {Rec(U, R86T, 0, 0, 0)}");
        }
        // five early cylinders
        foreach (var r in Rules.Where(r => r.Id is "C01" or "C02" or "C03" or "C04a" or "C04b")) Console.WriteLine($"{r.Id} crossing within depth: {!Passes(Word(r.R, r.B))}");

        // minimality points
        int okP = 0, okQ = 0;
        foreach (var c in R86)
        {
            var p = Point(U, c, true); var sib = (int[])c.Clone(); sib[^1] ^= 1; var q = Point(U, sib, false);
            if (p != null) okP++; if (q != null) okQ++;
        }
        Console.WriteLine($"points p_i {okP}/86, q_i {okQ}/86");
        // Nmin(T)
        foreach (bool whole in new[] { true, false })
        {
            var sb = new StringBuilder();
            for (int T = 0; T <= 28; T++) { var c = MinCover(U, 0, 0, 0, T, whole, new List<int>(), null); sb.Append($"T{T}:{c.cost} "); }
            Console.WriteLine($"Nmin whole={whole}: {sb}");
            int bad = 0; var ref86 = new HashSet<string>(R86.Select(WS));
            for (int T = 27; T <= 300; T++)
            {
                var o = new List<int[]>(); var c = MinCover(U, 0, 0, 0, T, whole, new List<int>(), o);
                if (c.cost != 86 || o.Count != 86 || !o.All(w => ref86.Contains(WS(w)))) bad++;
            }
            Console.WriteLine($"T=27..300 deviations from (86, R86 list): {bad} (whole={whole})");
        }

        // theta
        foreach (int T in new[] { 27, 53, 54, 64, 100 })
        {
            var w1 = Theta(U, T, true); var w0 = Theta(U, T, false);
            Console.WriteLine($"theta T={T}: whole-family units 2^-(T+1): {w1}  => 2^T theta = {w1 / 2}{(w1.IsEven ? "" : "+1/2")} ; truncated 2^T theta = {w0 / 2}");
        }
        // parent part
        var parentWord = Word(103, 13);
        foreach (int T in new[] { 53, 54, 64, 100 })
        {
            BigInteger tot = 0; var hist = new SortedDictionary<int, int>();
            foreach (var r in Unres27) { var w = Word(r, 27); if (!Passes(w)) { Console.WriteLine("unresolved child with crossing!"); break; } int a = w.Sum(); hist[a] = hist.GetValueOrDefault(a) + 1; tot += F(T, 27, a); }
            Console.WriteLine($"parent part T={T}: {tot}; hist {string.Join(" ", hist.Select(k => k.Key + ":" + k.Value))}");
        }
        var ext = Extension(36);
        Console.WriteLine($"new prefixes 33..36: {ext.Count(p => p.D >= 33)}, all depths {ext.Count}");
        var no = ext.Where(p => p.D >= 33 && Passes(p.W)).GroupBy(p => (p.D, p.A)).Select(g => $"d{g.Key.D} a{g.Key.A}: {g.Count()}");
        Console.WriteLine("33..36 without crossing: " + string.Join("; ", no));
        // seed 2441319
        {
            long r = 2441319; var w = Word(r, 33);
            Tests(r, 33, out int de, out int me, out long mm, out int a);
            long r27 = r % (1L << 27);
            bool inU27 = Unres27.Contains(r27);
            var firsts = new List<int>(); for (int d = 14; d <= 32; d++) { Tests(r % (1L << d), d, out int x, out int y, out _, out _); if (x > 0 || y > 0) firsts.Add(d); }
            Console.WriteLine($"seed 2441319: word {WS(w)} a={a} passes={Passes(w)} desc={de} meet={me} m={mm} child-unresolved={inU27} certified prefixes 14..32: {string.Join(",", firsts)}; parent residue {r % 8192}; MinA33={MinA[33]}");
        }
    }

    static void PartB()
    {
        Cert27();
        var (U, PureT, pureMin, alive, pureW) = Model();
        // tail bound
        var f33 = new Dictionary<int, BigInteger> { [21] = 1 };
        var f36 = new Dictionary<int, BigInteger> { [23] = 1 };
        void Adv(ref Dictionary<int, BigInteger> d, int j) { var n = new Dictionary<int, BigInteger>(); foreach (var kv in d) for (int b = 0; b < 2; b++) { int a = kv.Key + b; if (a < MinA[j]) continue; n[a] = n.GetValueOrDefault(a) + kv.Value; } d = n; }
        for (int j = 34; j <= 36; j++) Adv(ref f33, j);
        BigInteger p30 = 1, p29 = 1; int viol = 0;
        for (int T = 36; T <= 4000; T++)
        {
            if (T > 36) { Adv(ref f33, T); Adv(ref f36, T); p30 *= 30; p29 *= 29; }
            BigInteger s33 = 0, s36 = 0; foreach (var v in f33.Values) s33 += v; foreach (var v in f36.Values) s36 += v;
            BigInteger N = 5778 * s33 + 35517 * s36;
            if (T == 36) Console.WriteLine($"N_36={N}");
            if (N * p30 > 47073 * p29 << (T - 36)) viol++;
            if (T is 36 or 100 or 256 or 512) Console.WriteLine($"B_{T} = {Math.Pow(2, Log2Big(N) - T):E6}  (2^T B = {(T <= 100 ? N.ToString() : "")})");
        }
        Console.WriteLine($"violations of B_T <= B36 (29/30)^(T-36), 36..4000: {viol}");
        double beta = Math.Log(2) / Math.Log(3) - 0.5, L = Math.Log(30.0 / 29);
        Console.WriteLine($"beta={beta:F6} 2beta^2={2 * beta * beta:F6} ln30/29={L:F6} e^-2b^2={Math.Exp(-2 * beta * beta):F6} 28/29={28.0 / 29:F6} 29/30={29.0 / 30:F6}");
        double H(int T, int d, int a0) { double c = a0 - d / 2.0; double dev = beta * T - c; return dev <= 0 ? 0 : -2 * dev * dev / (T - d); }
        double claim(int T) => Math.Log(47073.0) - 36 * Math.Log(2) - (T - 36) * L;
        double LogSum(double x, double y) => Math.Max(x, y) + Math.Log(1 + Math.Exp(-Math.Abs(x - y)));
        double t33(int T) => Math.Log(5778.0) - 33 * Math.Log(2) + H(T, 33, 21);
        double t36(int T) => Math.Log(35517.0) - 36 * Math.Log(2) + H(T, 36, 23);
        int LastBad(Func<int, bool> bad) { int last = 35; for (int T = 36; T <= 20000; T++) if (bad(T)) last = T; return last + 1; }
        Console.WriteLine($"Hoeffding sum <= claim from T={LastBad(T => LogSum(t33(T), t36(T)) > claim(T))}");
        Console.WriteLine($"term33 <= (11556/2^36)(29/30)^.. from T={LastBad(T => t33(T) > Math.Log(11556.0) - 36 * Math.Log(2) - (T - 36) * L)}");
        Console.WriteLine($"term36 <= (35517/2^36)(29/30)^.. from T={LastBad(T => t36(T) > Math.Log(35517.0) - 36 * Math.Log(2) - (T - 36) * L)}");
        Console.WriteLine($"term33 <= whole claim from T={LastBad(T => t33(T) > claim(T))}; term36 <= whole claim from T={LastBad(T => t36(T) > claim(T))}");
        foreach (var (d, a0) in new[] { (33, 21), (36, 23) })
        {
            Console.WriteLine($"exp(-2(beta T-c)^2/(T-d)) <= (29/30)^(T-36), d={d}: from T={LastBad(T => H(T, d, a0) > -(T - 36) * L)}; <=(29/30)^(T-d): from {LastBad(T => H(T, d, a0) > -(T - d) * L)}; c={a0 - d / 2.0}; zero of beta T-c at {(a0 - d / 2.0) / beta:F2}");
            double deriv = (H(4001, d, a0) - H(4000, d, a0)) + L; Console.WriteLine($"  log ratio slope at 4000: {deriv:E3} (negative means decreasing)");
        }
        // rate
        double al = Math.Log(2) / Math.Log(3);
        double H2 = -al * Math.Log2(al) - (1 - al) * Math.Log2(1 - al);
        double rho = Math.Pow(2, H2 - 1);
        Console.WriteLine($"rho = {rho:F16}; e^-D = {Math.Exp(-(al * Math.Log(2 * al) + (1 - al) * Math.Log(2 * (1 - al)))):F16}");
        // G(m)
        var G = new BigInteger[2001]; var N_ = new BigInteger[2001];
        { var d = new Dictionary<int, BigInteger> { [0] = 1 }; G[0] = 1; for (int j = 1; j <= 800; j++) { Adv(ref d, j); BigInteger s = 0; foreach (var v in d.Values) s += v; G[j] = s; } }
        BigInteger[] row = { 1 }; int badCyc = 0, badC1 = 0;
        for (int m = 1; m <= 700; m++)
        {
            var nr = new BigInteger[m + 1]; for (int k = 0; k <= m; k++) nr[k] = (k < m ? row[k] : 0) + (k > 0 ? row[k - 1] : 0); row = nr;
            BigInteger Nm = 0; int A = (int)Math.Ceiling(m * al); for (int k = A; k <= m; k++) Nm += row[k];
            if (G[m] * m < Nm) badCyc++;
            double lhs = Log2Big(G[m]) - m, rhs = m * Math.Log2(rho) - Math.Log2((double)m * (m + 1));
            if (lhs < rhs) badC1++;
        }
        Console.WriteLine($"G(m)>=N_m/m failures {badCyc}; G/2^m >= rho^m/(m(m+1)) failures (c=1, m<=700) {badC1}");
        int badLow = 0, badUp = 0;
        for (int T = 6; T <= 400; T++)
        {
            var th = Theta(U, T, true); // units 2^-(T+1)
            if (T >= 53 && th < 2 * G[T - 6]) badLow++;
            if (T < 53) { var deep = ThetaDeep(U, T, true, 64); if (deep < (G[T - 6] << (64 - T))) badLow++; th = deep >> (63 - T); }
            if (Log2Big(th) - T - 1 > T * Math.Log2(rho) + 1e-9) badUp++;
            if (T is 50 or 100 or 200 or 400) Console.WriteLine($"T={T}: theta/rho^T = {Math.Pow(2, Log2Big(th) - T - 1 - T * Math.Log2(rho)):E4}; times T^1.5 = {Math.Pow(2, Log2Big(th) - T - 1 - T * Math.Log2(rho)) * Math.Pow(T, 1.5):F4}");
        }
        Console.WriteLine($"G(T-6)/2^T <= theta_T <= rho^T, T=6..400: lower failures {badLow}, upper failures {badUp}");
        // seeds
        var parent = Word(103, 13);
        bool Compatible(int[] w, int[] c) { int n = Math.Min(w.Length, c.Length); for (int i = 0; i < n; i++) if (w[i] != c[i]) return false; return true; }
        bool Escaped(int[] w) { int i = Array.IndexOf(w, 0); return i >= 0 && i + 1 < w.Length && (i == 0 || w[i + 1] == 1); }
        for (int len = 1; len <= 9; len++)
        {
            int cnt = 0; var ex = new List<string>();
            for (long r = 0; r < (1L << len); r++)
            {
                var w = Word(r, len);
                if (!Escaped(w) || !Passes(w) || Compatible(w, parent) || pureW.Any(p => Compatible(w, p))) continue;
                cnt++; if (ex.Count < 2) ex.Add(r + ":" + WS(w));
            }
            Console.WriteLine($"seeds length {len}: {cnt} {string.Join(" ", ex)}");
        }
        BigInteger Binom(int n, int k) { BigInteger c = 1; for (int i = 1; i <= k; i++) c = c * (n - k + i) / i; return c; }
        double P100 = Math.Pow(2, -100);
        Console.WriteLine($"binom(45,29)/45/2^100={(double)Binom(45, 29) / 45 * P100:E3}; binom(47,30)/47/2^100={(double)Binom(47, 30) / 47 * P100:E3}; G45={(double)G[45] * P100:E3}; G47={(double)G[47] * P100:E3}; G94={(double)G[94] * P100:E4}; G67={(double)G[67] * P100:E4}; ceil45a={Math.Ceiling(45 * al)} ceil47a={Math.Ceiling(47 * al)}");
        // seed words used by older bound
        var w53 = Word((1L << 53) - 1, 55); Console.WriteLine($"2^53-1 mod 2^55 word: {WS(w53)}");
        var w51 = Word((1L << 51) - 1, 53); Console.WriteLine($"2^51-1 mod 2^53 word: {WS(w51)}");
        // safe depth 21
        int pass = 0, inPP = 0, safe = 0; var pend = new List<(long, int[])>(); var aH = new SortedDictionary<int, int>(); var safeW = new List<int[]>();
        var par13 = parent;
        for (long r = 0; r < (1L << 21); r++)
        {
            var w = Word(r, 21);
            if (!Passes(w)) continue;
            int i0 = Array.IndexOf(w, 0);
            if (i0 >= 1 && i0 + 1 < 21 && w[i0 + 1] == 0) continue; // C08
            pass++;
            bool inParent = Compatible(w, par13);
            bool inPure = pureW.Any(p => p.Length <= 21 && Compatible(w, p));
            bool meetsDeep = pureW.Any(p => p.Length > 21 && Compatible(w, p));
            if (inParent || inPure) { inPP++; continue; }
            if (!Escaped(w) || meetsDeep) { pend.Add((r, w)); continue; }
            safe++; aH[w.Sum()] = aH.GetValueOrDefault(w.Sum()) + 1;
        }
        Console.WriteLine($"depth21: pass {pass}, in parent/pure {inPP}, safe {safe} [{string.Join(" ", aH.Select(k => k.Key + ":" + k.Value))}], pending {string.Join(" ", pend.Select(p => p.Item1 + "(" + WS(p.Item2) + ")"))}");
        BigInteger lb = 0; foreach (var kv in aH) lb += kv.Value * F(100, 21, kv.Key);
        var theta100 = Theta(U, 100, true) / 2;
        Console.WriteLine($"depth21 lower bound 2^100: {lb}; ratio {(double)lb / (double)theta100 * 100:F4}%");
        // is lb <= theta_T for other T>=21
        int badT = 0; for (int T = 21; T <= 120; T++) { BigInteger l = 0; foreach (var kv in aH) l += kv.Value * F(T, 21, kv.Key); var th = ThetaDeep(U, T, true, 128); if ((l << (128 - T)) > th) badT++; }
        Console.WriteLine($"theta_T >= depth21 bound, T=21..120 failures {badT}");
        // frontier refinement
        foreach (int T in new[] { 53, 54, 64, 100, 150 })
        {
            var front = pend.Select(p => p.Item2).ToList(); var classes = new List<int[]>();
            for (int d = 22; d <= T; d++)
            {
                var nf = new List<int[]>();
                foreach (var w in front) for (int b = 0; b < 2; b++)
                {
                    var v = w.Append(b).ToArray();
                    if (!Passes(v)) continue;
                    int i0 = Array.IndexOf(v, 0);
                    if (i0 >= 1 && i0 + 1 < v.Length && v[i0 + 1] == 0) continue;
                    if (pureW.Any(p => p.Length <= v.Length && Compatible(v, p)) || Compatible(v, par13)) continue;
                    if (!Escaped(v) || pureW.Any(p => p.Length > v.Length && Compatible(v, p))) { nf.Add(v); continue; }
                    classes.Add(v);
                }
                front = nf;
            }
            BigInteger sum = 0; foreach (var c in classes) sum += F(T, c.Length, c.Sum());
            BigInteger sumP = 0; foreach (var w in front) sumP += F(T, w.Length, w.Sum()); // full mass
            BigInteger part2 = 0; foreach (var r in Unres27) part2 += F(T, 27, Word(r, 27).Sum());
            var L21 = BigInteger.Zero; foreach (var kv in aH) L21 += kv.Value * F(T, 21, kv.Key);
            var th = Theta(U, T, true); // 2^-(T+1)
            Console.WriteLine($"T={T}: new safe classes {classes.Count} (T+34={T + 34}) [{Hist(classes)}]; pending {front.Count}: {string.Join(" ", front.Select(w => "1^" + w.TakeWhile(x => x == 1).Count() + (w.Contains(0) ? "0" : "")))}");
            Console.WriteLine($"   safe21={L21}; +134={L21 + sum}; with half pending={L21 + sum + sumP / 2}; parent={part2}; theta(2^T)={th / 2}{(th.IsEven ? "" : ".5")}; safe-only+parent={L21 + sum + part2}");
        }
    }

    static void PartC()
    {
        Cert27();
        var (U, PureT, pureMin, alive, pureW) = Model();
        var mixed = Rules.Where(r => r.V > 0).ToList();
        var pureRules = PureRules();
        Console.WriteLine($"mixed {mixed.Count}; max binary exponent among mixed {mixed.Max(r => r.B)}; max ternary {mixed.Max(r => r.V)}");
        foreach (var r in pureRules) { long m = 1L << Math.Min(13, r.B); if (r.R % m == 103 % m) Console.WriteLine($"pure rule meeting parent: {r.Id} {r.R} mod 2^{r.B}"); }
        var comp = mixed.Where(r => (r.R - 103) % (1L << Math.Min(r.B, 13)) == 0).ToList();
        Console.WriteLine($"compatible {comp.Count}; incompatible: {string.Join(" ", mixed.Except(comp).Select(r => r.Id))}");
        int E = comp.Max(r => r.V); long N = Rule.P3(E);
        Console.WriteLine($"max ternary exponent among compatible {E}");
        // for each ternary point mod 3^E, the set of rules
        var cyl = comp.GroupBy(r => (r.V, r.R3)).ToList();
        Console.WriteLine($"distinct cylinders {cyl.Count}");
        bool Contains((int V, long R3) big, (int V, long R3) small) => big.V <= small.V && small.R3 % Rule.P3(big.V) == big.R3;
        var keys = cyl.Select(g => g.Key).ToList();
        var maxi = keys.Where(k => !keys.Any(o => o != k && Contains(o, k))).ToList();
        Console.WriteLine($"maximal cylinders {maxi.Count}: exps {string.Join(" ", maxi.GroupBy(k => k.V).OrderBy(g => g.Key).Select(g => g.Key + ":" + g.Count()))}");
        foreach (var g in cyl.Where(g => g.Count() > 1)) Console.WriteLine($"equal cylinders: {string.Join("=", g.Select(r => r.Id))} {g.Key.R3} mod 3^{g.Key.V}");
        foreach (var k in keys.Except(maxi)) Console.WriteLine($"non-maximal: {string.Join("=", cyl.First(g => g.Key == k).Select(r => r.Id))} {k.R3} mod {Rule.P3(k.V)} inside {string.Join(",", keys.Where(o => o != k && Contains(o, k)).SelectMany(o => cyl.First(g => g.Key == o).Select(r => r.Id + "(" + o.R3 + " mod " + Rule.P3(o.V) + ")")))}");
        // supports by exhaustion over all residues mod 3^E
        var sig = new int[N]; // bitmask index
        var maskList = new List<bool[]>();
        var supports = new Dictionary<string, long>();
        var arr = new List<int>[N];
        var inRule = new Dictionary<long, string>();
        {
            var cur = new string[N];
            var sets = new int[N];
            var setTable = new List<List<int>> { new List<int>() };
            var trans = new Dictionary<(int, int), int>();
            for (int i = 0; i < comp.Count; i++)
            {
                long mod = Rule.P3(comp[i].V);
                for (long z = comp[i].R3; z < N; z += mod)
                {
                    if (!trans.TryGetValue((sets[z], i), out int t)) { var l = new List<int>(setTable[sets[z]]) { i }; setTable.Add(l); t = setTable.Count - 1; trans[(sets[z], i)] = t; }
                    sets[z] = t;
                }
            }
            var weight = new long[setTable.Count];
            for (long z = 0; z < N; z++) weight[sets[z]]++;
            // early classes
            var early = new (long z, int e)[] { (4, 2), (10, 4), (433, 6), (325, 7), (6805, 9), (91, 6), (205, 7), (1384, 9) };
            var inEarly = new bool[N];
            foreach (var (z0, e) in early) for (long z = z0; z < N; z += Rule.P3(e)) inEarly[z] = true;
            var weightE = new long[setTable.Count];
            for (long z = 0; z < N; z++) if (!inEarly[z]) weightE[sets[z]]++;
            var sup = Enumerable.Range(0, setTable.Count).Where(i => weight[i] > 0).Select(i => (set: setTable[i], w: weight[i], we: weightE[i])).ToList();
            long UNIT = N;
            Console.WriteLine($"3^{E}={N}; support patterns with positive weight {sup.Count} (empty weight {sup.First(s => s.set.Count == 0).w})");
            var singles = sup.Where(s => s.set.Count == 1).ToList(); var multi = sup.Where(s => s.set.Count > 1).ToList();
            Console.WriteLine($"singletons {singles.Count}, multiple {multi.Count}: {string.Join("; ", multi.Select(s => "{" + string.Join(",", s.set.Select(i => comp[i].Id)) + "} " + s.w + "/" + N))}");
            var s61 = singles.FirstOrDefault(s => comp[s.set[0]].Id == "C61"); Console.WriteLine($"C61 singleton weight {s61.w}/{N} = {(double)s61.w / N}");
            long Q = sup.First(s => s.set.Count == 0).w;
            Console.WriteLine($"Q = {Q}/{N}; Delta_all = {N - Q}; early measure outside... ");
            long QE = weightE[0]; long unionE = sup.Where(s => s.set.Count > 0).Sum(s => s.we);
            long gone = sup.Where(s => s.set.Count > 0).Sum(s => s.w - s.we);
            Console.WriteLine($"with early retained: Delta_E(all)={unionE}; removed weight {gone}; vanished supports {sup.Count(s => s.set.Count > 0 && s.we == 0)}; partly reduced {sup.Count(s => s.set.Count > 0 && s.we > 0 && s.we < s.w)}");
            foreach (var s in sup.Where(s => s.set.Count > 0 && s.we < s.w)) Console.WriteLine($"   {{{string.Join(",", s.set.Select(i => comp[i].Id))}}} {s.w} -> {s.we}");
            Console.WriteLine($"remaining supports: singletons {singles.Count(s => s.we > 0)}, multiple {string.Join("; ", multi.Where(s => s.we > 0).Select(s => "{" + string.Join(",", s.set.Select(i => comp[i].Id)) + "} " + s.we))}");
            foreach (var (z0, e) in early) Console.WriteLine($"early {z0} mod 3^{e}: equal rules [{string.Join(",", comp.Where(r => r.V == e && r.R3 == z0).Select(r => r.Id))}] containing [{string.Join(",", comp.Where(r => r.V <= e && z0 % Rule.P3(r.V) == r.R3).Select(r => r.Id))}] all mixed rows containing [{string.Join(",", mixed.Where(r => r.V <= e && z0 % Rule.P3(r.V) == r.R3).Select(r => r.Id))}]");
            // rows without positive effect
            var pos = singles.Select(s => comp[s.set[0]].Id).ToHashSet();
            Console.WriteLine($"rules with positive effect {pos.Count}; none {Rules.Count - pos.Count}; compatible without: {string.Join(" ", comp.Where(r => !pos.Contains(r.Id)).Select(r => r.Id))}");
            // rosters
            var others = comp.Select((r, i) => (r, i)).Where(x => !pos.Contains(x.r.Id)).Select(x => x.i).ToList();
            var req = comp.Select((r, i) => (r, i)).Where(x => pos.Contains(x.r.Id)).Select(x => x.i).ToHashSet();
            void Rosters(bool early_)
            {
                var requ = new HashSet<int>(sup.Where(s => s.set.Count == 1 && (early_ ? s.we : s.w) > 0).Select(s => s.set[0]));
                var rest = Enumerable.Range(0, comp.Count).Where(i => !requ.Contains(i)).ToList();
                var open = sup.Where(s => s.set.Count > 0 && (early_ ? s.we : s.w) > 0 && !s.set.Any(requ.Contains)).ToList();
                var sizes = new SortedDictionary<int, long>();
                // minimum number of further rules needed
                var relevant = open.SelectMany(s => s.set).Distinct().ToList();
                int best = 99; int ways = 0;
                for (int mask = 0; mask < (1 << relevant.Count); mask++)
                {
                    var chosen = new HashSet<int>(); for (int k = 0; k < relevant.Count; k++) if ((mask >> k & 1) != 0) chosen.Add(relevant[k]);
                    if (open.All(s => s.set.Any(chosen.Contains))) { if (chosen.Count < best) { best = chosen.Count; ways = 1; } else if (chosen.Count == best) ways++; }
                }
                Console.WriteLine($"early={early_}: required {requ.Count}; open supports {open.Count} on rules [{string.Join(",", relevant.Select(i => comp[i].Id))}]; minimum roster {requ.Count + best} in {ways} ways");
                if (!early_ && rest.Count <= 12)
                {
                    for (int mask = 0; mask < (1 << rest.Count); mask++)
                    {
                        var chosen = new HashSet<int>(requ); for (int k = 0; k < rest.Count; k++) if ((mask >> k & 1) != 0) chosen.Add(rest[k]);
                        if (sup.Where(s => s.set.Count > 0).All(s => s.set.Any(chosen.Contains))) sizes[chosen.Count] = sizes.GetValueOrDefault(chosen.Count) + 1;
                    }
                    Console.WriteLine($"   subsets of other {rest.Count}: " + string.Join(" ", sizes.Select(k => k.Key + ":" + k.Value)));
                }
            }
            Rosters(false); Rosters(true);
            // deletion formula vs direct recomputation on random subsets of the compatible rules
            var rng = new Random(4); int bad = 0, badE = 0; int NT = 2000;
            var count = new int[N];
            foreach (var r in comp) for (long z = r.R3; z < N; z += Rule.P3(r.V)) count[z]++;
            for (int t = 0; t < NT; t++)
            {
                double p = rng.NextDouble();
                var del = new bool[comp.Count];
                if (t < comp.Count) del[t] = true; else for (int i = 0; i < comp.Count; i++) del[i] = rng.NextDouble() < p;
                var rem = (int[])count.Clone();
                for (int i = 0; i < comp.Count; i++) if (del[i]) for (long z = comp[i].R3; z < N; z += Rule.P3(comp[i].V)) rem[z]--;
                long direct = 0, directE = 0; for (long z = 0; z < N; z++) if (rem[z] == 0 && count[z] > 0) { direct++; if (!inEarly[z]) directE++; }
                long formula = sup.Where(s => s.set.Count > 0 && s.set.All(i => del[i])).Sum(s => s.w);
                long formulaE = sup.Where(s => s.set.Count > 0 && s.set.All(i => del[i])).Sum(s => s.we);
                if (direct != formula) bad++; if (directE != formulaE) badE++;
            }
            Console.WriteLine($"deletion formula: {NT} subsets, failures {bad}, with early retained {badE}");
            // witnesses against all 119 congruences
            int okW = 0, tot = 0;
            for (int i = 0; i < setTable.Count; i++)
            {
                if (weight[i] == 0) continue; tot++;
                long z = 0; while (sets[z] != i) z++;
                // binary: n = 103 mod 2^17 ; ternary: n = z mod 3^E ; check by CRT in BigInteger
                BigInteger B2 = BigInteger.One << 60, T3 = BigInteger.Pow(3, 25);
                BigInteger inv = BigInteger.ModPow(B2 % T3, (T3 / 3) * 2 - 1, T3);
                BigInteger k = ((z - 103) % T3 + T3) % T3 * inv % T3;
                BigInteger n = 103 + B2 * k;
                var sat = Rules.Where(r => n % r.M == r.R % r.M).Select(r => r.Id).OrderBy(s => s).ToList();
                var want = setTable[i].Select(j => comp[j].Id).OrderBy(s => s).ToList();
                if (sat.SequenceEqual(want)) okW++;
            }
            Console.WriteLine($"integer witnesses exact: {okW}/{tot}");
        }
        // high tails against all mixed rows
        double al = Math.Log(2) / Math.Log(3);
        int meetsLate = 0;
        for (int fam = 0; fam <= 2; fam += 2)
            for (int s = 0; s <= 300; s++)
            {
                int r = 2; while (!(BigInteger.Pow(3, r + s) > BigInteger.Pow(2, r + 2 * s + 1 + fam))) r++;
                int e = r + s; BigInteger mod = BigInteger.Pow(3, e);
                BigInteger Inv(BigInteger a) => BigInteger.ModPow(((a % mod) + mod) % mod, mod / 3 * 2 - 1, mod);
                BigInteger z = (1 - BigInteger.Pow(3, s + 1) * Inv(BigInteger.Pow(2, 2 * s + 1))) % mod; z = (z + mod) % mod; z = z * Inv(BigInteger.Pow(2, fam)) % mod;
                var hits = mixed.Where(x => { var g = BigInteger.Pow(3, Math.Min(x.V, e)); return (z % g) == (x.R % (long)g); }).ToList();
                bool late = fam == 0 ? s >= 5 : s >= 3;
                if (late && hits.Count > 0) { meetsLate++; if (meetsLate < 6) Console.WriteLine($"late tail meets: k={fam} s={s} {string.Join(",", hits.Select(h => h.Id))}"); }
                if (!late) Console.WriteLine($"early k={fam} s={s}: {z} mod 3^{e}; contained in {string.Join(",", mixed.Where(x => x.V <= e && z % Rule.P3(x.V) == x.R3).Select(x => x.Id))}");
            }
        Console.WriteLine($"late classes (s<=300) meeting a mixed row: {meetsLate}");
        // Delta_100
        BigInteger B100 = 0; foreach (var r in Unres27) B100 += F(100, 27, Word(r, 27).Sum());
        BigInteger num = B100 * 1661878, den = (BigInteger.One << 100) * 4782969;
        var gg = BigInteger.GreatestCommonDivisor(num, den);
        Console.WriteLine($"B100 num {B100}; Delta_100 = {num / gg}/{den / gg} = {Math.Exp(BigInteger.Log(num) - BigInteger.Log(den)):E6}");
        // backward recurrence for B100
        var memo = new Dictionary<(int, int), BigInteger>();
        BigInteger Back(int d, int a) { if (d == 100) return 1; if (memo.TryGetValue((d, a), out var v)) return v; BigInteger t = 0; for (int b = 0; b < 2; b++) if (a + b >= MinA[d + 1]) t += Back(d + 1, a + b); memo[(d, a)] = t; return t; }
        BigInteger B100b = 0; foreach (var r in Unres27) B100b += Back(27, Word(r, 27).Sum());
        Console.WriteLine($"backward B100 equal {B100 == B100b}");
        // C79
        int c79ch = 0, c79cert = 0, c79meet = 0, c79m = 0;
        for (int i = 0; i < 16384; i++) { long r = 103 + 8192L * i; if (r % 131072 == 65639) { c79ch++; if (Desc27[i] > 0 || Meet27[i] > 0) c79cert++; Tests(r, 27, out _, out int me, out long mm, out _); if (me > 0) c79meet++; } }
        Console.WriteLine($"C79 children {c79ch}, certified {c79cert}, with meeting {c79meet}");
        // survivor union inside parent: is E_T∩parent a finite union (all parent words escaped)
        Console.WriteLine($"parent word {WS(Word(103, 13))}; passes {Passes(Word(103, 13))}");
    }
}
