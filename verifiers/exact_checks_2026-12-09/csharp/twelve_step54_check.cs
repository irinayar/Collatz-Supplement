// Step 49: n = N + S*h (child stride 64*S) with S = 729*2^152; direct descents and fixed affine smaller
// origins with forward word of length <= 14, source steps s <= 158; three sample certificates and shares.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Step54
{
    static BigInteger stride, n0; static long visits, meetings; static int H, Sx; public static SortedDictionary<int, string> first = new SortedDictionary<int, string>();
    static void Dfs(BigInteger A, BigInteger Q, int depth, string word)
    {
        visits++;
        if (depth >= 1 && Q <= stride && A.Sign > 0 && A < n0) { meetings++; if (!first.ContainsKey(H)) first[H] = Sx + "," + depth + "," + word + "," + A + "," + Q; }
        if (depth == 14) return;
        Dfs(A << 1, Q << 1, depth + 1, "0" + word);
        if ((Q % 3).IsZero) { BigInteger num = (A << 1) - 1; if ((num % 3).IsZero) Dfs(num / 3, (Q << 1) / 3, depth + 1, "1" + word); }
    }
    public static string Run()
    {
        BigInteger N = BigInteger.Parse("990653732303799580395522704478831463"), S = BigInteger.Parse("69824328080702061108952186424535962178628801254490374144"); stride = 64 * S;
        StringBuilder sb = new StringBuilder("S=729*2^176 " + (S == 729 * (BigInteger.One << 176)) + " child stride " + stride);
        SortedDictionary<int, int> desc = new SortedDictionary<int, int>(); visits = 0; meetings = 0; first.Clear();
        for (H = 0; H < 64; H++)
        {
            n0 = N + S * H; BigInteger x = n0, y = stride;
            for (Sx = 1; Sx <= 182; Sx++)
            {
                if (!y.IsEven) throw new Exception("parity");
                if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; }
                if (x < n0 && y <= stride && !desc.ContainsKey(H)) desc[H] = Sx;
                Dfs(x, y, 0, "");
            }
        }
        SortedSet<int> covered = new SortedSet<int>(desc.Keys); foreach (int k in first.Keys) covered.Add(k);
        sb.Append("\nvisits " + visits + " meetings " + meetings + " descents " + desc.Count + " covered " + covered.Count);
        sb.Append("\ndescent h@s:"); foreach (KeyValuePair<int, int> p in desc) sb.Append(" " + p.Key + "@" + p.Value);
        sb.Append("\nmeeting only:"); foreach (KeyValuePair<int, string> p in first) if (!desc.ContainsKey(p.Key)) sb.Append("\n " + p.Key + ": " + p.Value);
        return sb.ToString();
    }
}

public static class Table54
{
    // each line: h|s|proof|A|Q  ; checks the affine identity with a positive smaller origin on the whole piece
    public static string Check(string[] rows)
    {
        BigInteger N = BigInteger.Parse("990653732303799580395522704478831463"), S = 729 * (BigInteger.One << 176), stride = 64 * S;
        int good = 0, desc = 0, meet = 0; StringBuilder bad = new StringBuilder();
        foreach (string row in rows)
        {
            string[] f = row.Split('|'); int h = int.Parse(f[0]), s = int.Parse(f[1]); string kind = f[2].Trim();
            BigInteger A = BigInteger.Parse(f[3]), Q = BigInteger.Parse(f[4]);
            BigInteger n0 = N + S * h, x = n0, y = stride;
            for (int i = 0; i < s; i++) { if (!y.IsEven) throw new Exception("parity n"); if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; } }
            bool ok = A.Sign > 0 && A < n0 && Q <= stride;
            if (kind == "descent") { desc++; ok = ok && x == A && y == Q; }
            else
            {
                meet++; BigInteger a = A, q = Q; string word = ""; bool found = false;
                for (int L = 1; L <= 14 && !found; L++)
                {
                    if (!q.IsEven) break;
                    if (a.IsEven) { a >>= 1; q >>= 1; word += "0"; } else { a = (3 * a + 1) >> 1; q = (3 * q) >> 1; word += "1"; }
                    if (a == x && q == y) { found = true; bad.Append("\n h=" + h + " s=" + s + " L=" + L + " word " + word); }
                }
                ok = ok && found;
            }
            if (ok) good++; else bad.Append("\n FAILED h=" + h);
        }
        BigInteger B = stride, g = BigInteger.GreatestCommonDivisor(16, B);
        return "rows " + rows.Length + " good " + good + " descent " + desc + " meeting " + meet + "\n 72/B = " + (16 / g) + "/" + (B / g) + bad.ToString();
    }
}
public static class Rows54
{
    public static string Run()
    {
        BigInteger N = BigInteger.Parse("990653732303799580395522704478831463"), S = 729 * (BigInteger.One << 176), stride = 64 * S;
        StringBuilder sb = new StringBuilder();
        for (int h = 0; h < 64; h++)
        {
            BigInteger n0 = N + S * h, x = n0, y = stride; int found = -1; BigInteger fx = 0, fy = 0;
            for (int s = 1; s <= 182 && found < 0; s++)
            {
                if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; }
                if (x < n0 && y <= stride) { found = s; fx = x; fy = y; }
            }
            if (found > 0) sb.Append(h + "|" + found + "|descent|" + fx + "|" + fy + "\n");
            else if (Step54.first.ContainsKey(h)) { string[] f = Step54.first[h].Split(','); sb.Append(h + "|" + f[0] + "|" + f[2] + "|" + f[3] + "|" + f[4] + "\n"); }
        }
        return sb.ToString();
    }
}