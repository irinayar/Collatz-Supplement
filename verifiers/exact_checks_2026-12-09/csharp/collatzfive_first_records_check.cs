// Checks for the first records of the fifth notebook: successor rules, long one-zero horizons at the fixed base,
// the 157-letter realizer, certified targets in joint cylinders, and the four offset lists.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static BigInteger Tk(BigInteger x, int k) { for (int i = 0; i < k; i++) x = T(x); return x; }

    static void Main()
    {
        Successor();
        LongHorizon();
        Realizer();
        Targets();
        Offsets();
        Console.WriteLine($"TOTAL failures {bad}");
    }

    // ---- successor rules for x = n + 1, n mod 32 in {6,14,26,30}
    static void Successor()
    {
        const int J = 14; long period = 81L << J;
        // direct descent: first coefficient crossing j <= J of the class of x modulo 2^J, with T^j(x) <= n at every member
        var desc = new int[1 << J]; int exceptions = 0;
        for (long r = 0; r < (1 << J); r++)
        {
            long x = r == 0 ? 1L << J : r; long y = x; int a = 0;
            for (int j = 1; j <= J; j++)
            {
                if ((y & 1) == 1) { a++; y = (3 * y + 1) / 2; } else y /= 2;
                if (Math.Pow(3, a) < Math.Pow(2, j))
                {
                    long cls = r % (1L << j), least = cls < 2 ? cls + (1L << j) : cls;
                    if (Tk(least, j) <= least - 1) desc[r] = j; else exceptions++;
                    break;
                }
            }
        }
        long[] tot = new long[4], cov = new long[4], atlas = new long[4];
        var classes = new[] { 6, 14, 26, 30 };
        long tailUncovered = 0, tailMembers = 0; int ruleFail = 0;
        for (long n = 6; n < period + 6; n++)
        {
            int c = Array.IndexOf(classes, (int)(n % 32)); if (c < 0) continue;
            long x = n + 1; tot[c]++;
            bool tern = n % 3 == 1 || n % 9 == 3 || n % 81 == 9;
            int k = 0; long u = n + 2; while (u % 2 == 0) { u /= 2; k++; }
            bool tail = k >= J - 1;
            bool c08 = !tail && ((u % 4) == (k % 2 == 0 ? 1 : 3));
            int j = desc[(int)(x % (1L << J))];
            bool d = j > 0, c74 = n % 16384 == 838, c130 = x % 2592 == 2247;
            if (tail) { tailMembers++; if (!tern) tailUncovered++; if (d || c74 || c130) ruleFail++; }
            if (tern || c08 || d || c74 || c130) cov[c]++;
            if (tern || c08 || (n % 128 == 6) || (n % 128 == 58) || (n % 256 == 38) || c74) atlas[c]++;
            if (n < 20000)   // replay every rule on actual integers
            {
                if (d && Tk(x, j) > n) ruleFail++;
                if (c08 && !(Tk(x, k + 2) == Tk(n, k + 2))) ruleFail++;
                if (n % 3 == 1) { BigInteger m = (2 * n + 1) / 3; if (!(m < x - 1 && T(m) == x)) ruleFail++; }
                if (n % 9 == 3 && n > 3) { BigInteger m = (8 * n + 3) / 9; if (!(m < n && Tk(m, 3) == x)) ruleFail++; }
                if (n % 81 == 9 && n > 9) { BigInteger m = (64 * n - 9) / 81; if (!(m < n && Tk(m, 6) == x)) ruleFail++; }
                if (c74) { BigInteger m = 673 + 13122 * ((x - 839) / 16384); if (!(m < n && Tk(x, 14) == T(m))) ruleFail++; }
                if (c130) { BigInteger m = 1775 + 2048 * ((x - 2247) / 2592); if (!(m < n && Tk(x, 5) == Tk(m, 11))) ruleFail++; }
            }
        }
        Check("successor rules replay; no binary rule meets the tail", ruleFail == 0 && exceptions == 0, $"failures {ruleFail}, small exceptions {exceptions}");
        // the all-length C08 tail: relative to one class, sum over k >= J-1 of the C08 cylinders, outside the ternary rules
        // C08 cylinders with k >= J-1 have absolute density 2^-J in total; relative to the class n = 30 mod 32 that is 32 * 2^-J.
        BigInteger Gcd(BigInteger a, BigInteger b) => BigInteger.GreatestCommonDivisor(a, b);
        (BigInteger, BigInteger) Frac(BigInteger num, BigInteger den) { var g = Gcd(num, den); return (num / g, den / g); }
        var parts = new (BigInteger num, BigInteger den)[4]; var old = new (BigInteger num, BigInteger den)[4];
        for (int c = 0; c < 4; c++)
        {
            BigInteger den = tot[c], num = cov[c], onum = atlas[c];
            if (classes[c] == 30)
            {
                // add 32 * 2^-J * 44/81 for the tail; for the comparison atlas the same tail applies (its C08 was complete)
                BigInteger D = den * (BigInteger.One << J) * 81;
                num = num * (BigInteger.One << J) * 81 + den * 32 * 44; onum = onum * (BigInteger.One << J) * 81 + den * 32 * 44; den = D;
            }
            parts[c] = Frac(num, den); old[c] = Frac(onum, tot[c] == den ? den : den);
        }
        (BigInteger, BigInteger) Mean((BigInteger num, BigInteger den)[] f) { BigInteger L = 1; foreach (var q in f) L = L / Gcd(L, q.den) * q.den; BigInteger s = 0; foreach (var q in f) s += q.num * (L / q.den); return Frac(s, 4 * L); }
        var all = Mean(parts); var prev = Mean(old);
        Console.WriteLine($"     successor union by class: 6: {parts[0].num}/{parts[0].den}  14: {parts[1].num}/{parts[1].den}  26: {parts[2].num}/{parts[2].den}  30: {parts[3].num}/{parts[3].den}");
        Console.WriteLine($"     successor union relative to the four classes: {all.Item1}/{all.Item2} = {(double)all.Item1 / (double)all.Item2:F6}");
        Check("the smaller earlier atlas is reproduced as 347/512", prev == (347, 512), $"{prev.Item1}/{prev.Item2}");
        int[] first = new int[J + 1]; for (long r = 7; r < (1 << J); r += 8) if (r % 32 == 7 || r % 32 == 15 || r % 32 == 27 || r % 32 == 31) if (desc[r] > 0) first[desc[r]]++;
        Console.WriteLine("     descent classes modulo 2^14 by first crossing step: " + string.Join(" ", Enumerable.Range(1, J).Where(i => first[i] > 0).Select(i => $"{i}:{first[i]}")));
        bool b3 = true; for (int s = 0; s < 500; s++) { BigInteger x = 199 + 256 * s; if (Tk(x, 8) != 190 + 243 * s || Tk(x, 8) > x - 1) b3 = false; }
        Check("class x = 199 mod 256 descends at step 8", b3);
    }

    static BigInteger M0 = 2075 * (BigInteger.One << 60);

    static bool Origin(BigInteger x, int evens, int odds, List<char> word, ref long calls, BigInteger[] p2, BigInteger[] p3)
    {
        calls++;
        if (x <= M0) return true;
        if (p2[odds] * (x + 1) > p3[odds] * (M0 + 1)) return false;
        if (evens > 0) { word.Add('0'); if (Origin(2 * x, evens - 1, odds, word, ref calls, p2, p3)) return true; word.RemoveAt(word.Count - 1); }
        if (odds > 0 && x % 3 == 2) { word.Add('1'); if (Origin((2 * x - 1) / 3, evens, odds - 1, word, ref calls, p2, p3)) return true; word.RemoveAt(word.Count - 1); }
        return false;
    }

    static void LongHorizon()
    {
        // the fixed-base family n = 50847 + 93312 t, m = 17855 + 32768 t
        BigInteger tmax = (M0 - 17855) / 32768;
        Check("largest affordable parameter", tmax == BigInteger.Parse("73007572084326399"), tmax.ToString());
        BigInteger Res(int H)
        {
            BigInteger mod = BigInteger.One << (H - 7); BigInteger inv = 1; for (int i = 0; i < 8; i++) inv = ((inv * (2 - 531441 * inv)) % mod + mod) % mod;
            return ((-289596 * inv) % mod + mod) % mod;
        }
        var r64 = Res(64); var r65 = Res(65);
        Check("H = 64 occurs exactly once, H = 65 never", r64 <= tmax && r64 + (BigInteger.One << 57) > tmax && r65 > tmax, $"{r64} {r65}");
        BigInteger n = 50847 + 93312 * r64, m = 17855 + 32768 * r64, z = n; int zeros = 0; for (int i = 0; i < 64; i++) { if (z.IsEven) zeros++; z = T(z); }
        Check("the horizon-64 member", n == BigInteger.Parse("2407110320301465729183") && m == BigInteger.Parse("845295256511900173759") && zeros == 1 && z.IsEven && Tk(n, 7) == Tk(m, 15) && m < M0, $"n={n}");
        // all starts n = 159 + 384 u in [M0, 2 M0) with one zero among the first H >= 65 inputs
        BigInteger lo = (M0 - 159 + 383) / 384, hi = (2 * M0 - 1 - 159) / 384, mod = BigInteger.One << 58;
        BigInteger inv2 = 1; for (int i = 0; i < 8; i++) inv2 = ((inv2 * (2 - 2187 * inv2)) % mod + mod) % mod;
        BigInteger res = ((-912 * inv2) % mod + mod) % mod, u = res + ((lo - res + mod - 1) / mod) * mod;
        var starts = new List<BigInteger>(); for (; u <= hi; u += mod) starts.Add(159 + 384 * u);
        Check("21 starts with H >= 65", starts.Count == 21, starts.Count.ToString());
        var p2 = new BigInteger[60]; var p3 = new BigInteger[60]; for (int i = 0; i < 60; i++) { p2[i] = BigInteger.One << i; p3[i] = BigInteger.Pow(3, i); }
        BigInteger Y = BigInteger.Parse("27249930265330660146653");
        Check("cutoff 54 odd inputs", (Y << 82) <= p3[54] * M0 && starts.All(s => Tk(s, 7) <= Y));
        var horizons = new Dictionary<int, int>(); int found = 0; long calls = 0; string info = ""; int maxStep = 0;
        foreach (var s in starts)
        {
            var y = Tk(s, 7); int H = 7; var w = y; while (!w.IsEven) { w = T(w); H++; } horizons[H] = horizons.GetValueOrDefault(H) + 1;
            var word = new List<char>();
            if (Origin(y, 28, 54, word, ref calls, p2, p3))
            {
                found++;
                BigInteger o = y; foreach (var c in word) o = c == '0' ? 2 * o : (2 * o - 1) / 3;
                var f = o; for (int i = 0; i < word.Count; i++) f = T(f);
                info = $"n={s} H={H} m={o} length={word.Count} evens={word.Count(c => c == '0')} odds={word.Count(c => c == '1')} meets={f == y} T^7={y}";
                Check("the affordable start is the stated one", s == BigInteger.Parse("2462450552522594384031") && o == BigInteger.Parse("2305943635832772427295") && word.Count == 18 && f == y, info);
            }
            var v = s; int step = 0; while (v > M0 && step < 5000) { v = T(v); step++; }
            if (v > M0) step = 99999; maxStep = Math.Max(maxStep, step);
        }
        Console.WriteLine("     exact horizons: " + string.Join(" ", horizons.OrderBy(k => k.Key).Select(k => $"{k.Key}:{k.Value}")) + $"; search calls {calls}");
        Check("exactly one of the 21 has an origin <= M0 with at most 28 evens at endpoint 7", found == 1, found.ToString());
        Check("all 21 reach a value at most M0", maxStep < 99999, $"largest first step {maxStep}");
    }

    static void Realizer()
    {
        BigInteger ns = BigInteger.Parse("6920864801696577926132392128895766034591"), N = BigInteger.Parse("1524065297865824632977507078948476019469944164329233119391");
        string w = "1111101" + new string('1', 93) + new string('0', 57);
        BigInteger z = N; bool ok = true; int a = 0, first = 0;
        for (int j = 1; j <= 157; j++) { if ((z.IsEven ? '0' : '1') != w[j - 1]) ok = false; if (!z.IsEven) a++; z = T(z); if (first == 0 && BigInteger.Pow(3, a) < (BigInteger.One << j)) first = j; }
        BigInteger P21 = BigInteger.Pow(3, 21);
        Check("one integer realizes all 157 letters", ok && first == 157 && z < N && (N - ns) % P21 == 0 && (N - BigInteger.Parse("724400142495")) % BigInteger.Parse("3131031158784") == 0, $"crossing {first}, descends {z < N}");
    }

    static void Targets()
    {
        // n = r mod 2^J and s mod 3^B, built from the word of r followed by one odd step ending at a power of two
        int tested = 0, fail = 0;
        for (int J = 0; J <= 5; J++) for (int B = 0; B <= 3; B++)
        for (int r = 0; r < (1 << J); r++) for (int s = 0; s < (int)Math.Pow(3, B); s++)
        {
            int L = J + 1; var word = new List<int>(); BigInteger x = r == 0 ? (BigInteger.One << J) : r;
            for (int i = 0; i < J; i++) { word.Add(x.IsEven ? 0 : 1); x = T(x); }
            word.Add(1); int a = word.Sum(); BigInteger U = 0; for (int i = 0; i < L; i++) if (word[i] == 1) U = 3 * U + (BigInteger.One << i);
            BigInteger mod = BigInteger.Pow(3, a + B), target = (U + BigInteger.Pow(3, a) * s) % mod, Pd = 2 * BigInteger.Pow(3, a + B - 1);
            int e = L + 2 * a; while (BigInteger.ModPow(2, e, mod) != target) e++;
            BigInteger n = ((BigInteger.One << e) - U) / BigInteger.Pow(3, a);
            bool ok = (e < L + 2 * a + Pd) && n > 0 && (n - r) % (1 << J) == 0 && (n - s) % BigInteger.Pow(3, B) == 0 && Tk(n, e) == 1 && e < 3 * (J + 1) + 2 * BigInteger.Pow(3, J + B);
            tested++; if (!ok) fail++;
        }
        Check("certified targets in joint cylinders", fail == 0, $"{tested} cylinders, failures {fail}");
    }

    static void Offsets()
    {
        var words = new SortedSet<string>(StringComparer.Ordinal);
        foreach (int q in new[] { 2, 3 }) for (int j = 1; j <= 12; j++) { var w = "111"; for (int i = 0; i < j; i++) w += "10" + new string('1', 1 + (BitOperations.PopCount((uint)i) % q)); words.Add(w); }
        var want = new[] { (1, 2, 4), (1, 3, 5), (2, 5, 28), (3, 6, 120) };
        bool ok = true; var lists = new string[4];
        foreach (var w in words)
        {
            int len = w.Length, r = w.Count(c => c == '1'), k = len - r; string full = w + "1";
            BigInteger res = 0; for (int bit = 0; bit <= len; bit++) { var x = Tk(res, bit); if ((x.IsEven ? '0' : '1') != full[bit]) res += BigInteger.One << bit; }
            BigInteger Cw = 0; for (int i = 0; i < len; i++) if (w[i] == '1') Cw = 3 * Cw + (BigInteger.One << i);
            BigInteger z = Tk(res, len);
            for (int idx = 0; idx < 4; idx++)
            {
                var (d, K, count) = want[idx]; int E = k + d; var set = new SortedSet<BigInteger>();
                // suffixes with exactly r odd letters: reverse from the endpoint, stopping at the r-th odd inverse
                var suffixes = new List<(int zeros, BigInteger C, int len)>();
                void Rec(BigInteger y, int zeros, int odd, List<char> acc)
                {
                    if (odd == r) { var s = acc.AsEnumerable().Reverse().ToArray(); BigInteger C = 0; for (int i = 0; i < s.Length; i++) if (s[i] == '1') C = 3 * C + (BigInteger.One << i); suffixes.Add((zeros, C, s.Length)); return; }
                    if (zeros < E) { acc.Add('0'); Rec(2 * y, zeros + 1, odd, acc); acc.RemoveAt(acc.Count - 1); }
                    if (y % 3 == 2) { acc.Add('1'); Rec((2 * y - 1) / 3, zeros, odd + 1, acc); acc.RemoveAt(acc.Count - 1); }
                }
                Rec(z, 0, 0, new List<char>());
                foreach (var sf in suffixes)
                {
                    int pz = E - sf.zeros, plen = K + pz;
                    // all prefixes with K odd and pz even letters
                    void Pre(int pos, int ones, int zs, BigInteger C)
                    {
                        if (pos == plen)
                        {
                            BigInteger Cv = BigInteger.Pow(3, r) * C + (BigInteger.One << plen) * sf.C;
                            BigInteger num = Cv - (BigInteger.One << (K + d)) * Cw;
                            if (num % BigInteger.Pow(3, r) != 0) ok = false; else set.Add(num / BigInteger.Pow(3, r));
                            return;
                        }
                        if (ones < K) Pre(pos + 1, ones + 1, zs, 3 * C + (BigInteger.One << pos));
                        if (zs < pz) Pre(pos + 1, ones, zs + 1, C);
                    }
                    Pre(0, 0, 0, 0);
                }
                if (set.Count != count) ok = false;
                var text = string.Join(",", set);
                if (lists[idx] == null) lists[idx] = text; else if (lists[idx] != text) ok = false;
            }
        }
        Check("offset lists of sizes 4,5,28,120, the same for all 21 words", ok);
        Console.WriteLine($"     (1,2): {lists[0]}   (1,3): {lists[1]}");
    }
}
