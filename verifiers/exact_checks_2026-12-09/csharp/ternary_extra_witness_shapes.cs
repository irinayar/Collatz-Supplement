// For a = 34 sources: the lifts with a witness but no expanding ancestor of their own. Report how their inverse words
// differ from the reversed forward word.
using System; using System.Collections.Generic; using System.Text;
static class Extra
{
    static readonly UInt128 One = 1;
    public static Dictionary<string, int> shapes = new(); public static Dictionary<string, int> uniq = new(); public static Dictionary<string, int> mods = new();
    static readonly UInt128[] p3 = new UInt128[64];
    static Extra() { p3[0] = 1; for (int i = 1; i < 64; i++) p3[i] = p3[i - 1] * 3; }
    static string fwd; static long target; static string found;
    // search the witness words; keep the shortest word whose cylinder contains t = target
    static void Walk(UInt128 v, UInt128 s, int b, int e, long R, int k, ulong r, StringBuilder w)
    {
        if (target % (long)p3[k] != R) return;
        UInt128 bound = (One << 41) * p3[k];
        if (s < bound || (s == bound && v < (UInt128)r + ((UInt128)R << 41))) { if (found == null || w.Length < found.Length) found = w.ToString(); if (s < bound) return; }
        if (e < 9) { w.Append('D'); Walk(v + v, s + s, b, e + 1, R, k, r, w); w.Length--; }
        if (s % 3 == 0) { if (v % 3 == 2) { w.Append('O'); Walk((2 * v - 1) / 3, 2 * s / 3, b + 1, e, R, k, r, w); w.Length--; } }
        else { int sm = (int)(s % 3), vm = (int)(v % 3), h0 = ((2 - vm + 3) * sm) % 3; w.Append('O'); Walk((2 * (v + s * (UInt128)h0) - 1) / 3, 2 * s, b + 1, e, R + (long)p3[k] * h0, k + 1, r, w); w.Length--; }
    }
    public static void Analyse(ulong r, UInt128 x, int a, byte[] mask, bool[] Sk)
    {
        var path = new StringBuilder(); ulong y = r; var steps = new char[41];
        for (int j = 0; j < 41; j++) { bool odd = (y & 1) == 1; steps[j] = odd ? 'O' : 'D'; y = odd ? (3 * y + 1) / 2 : y / 2; }
        Array.Reverse(steps); fwd = new string(steps);
        long step = (long)((1UL << 41) % 19683), nm = (long)(r % 19683);
        for (int t = 0; t < 81; t++)
        {
            if (mask[t] == 1 && !Sk[nm])
            {
                target = t; found = null; Walk(x, p3[a], 0, 0, 0, 0, r, new StringBuilder());
                int c = 0; while (c < found.Length && c < fwd.Length && found[c] == fwd[c]) c++;
                // equal-count rejoin: after the common part, compare the next segments of both words
                string tail = found.Substring(c), ftail = fwd.Substring(c);
                int ob = 0, db = 0; foreach (var ch in found) if (ch == 'O') ob++; else db++;
                string key = $"b={ob} e={db} shared={c} fwdRest={ftail.Length} newRest={tail.Length}";
                shapes[key] = shapes.GetValueOrDefault(key) + 1;
                string uni = $"fwdRest={ftail} newRest={tail} n mod 81 = {(long)(((System.Numerics.BigInteger)r + (System.Numerics.BigInteger)t * (System.Numerics.BigInteger.One << 41)) % 81)} r mod 8192 = {r % 8192}";
                uniq[uni] = uniq.GetValueOrDefault(uni) + 1;
                if (uniq.Count == 1 && uniq[uni] == 1) Console.WriteLine($"example r={r} t={t} word={found}");
                long m = (long)((r + (ulong)t * (1UL << 41) % 3) % 3);
                mods[$"n mod 3 = {nm % 3}"] = mods.GetValueOrDefault($"n mod 3 = {nm % 3}") + 1;
            }
            nm += step; if (nm >= 19683) nm -= 19683;
        }
    }
}
