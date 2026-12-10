// (1) Step 41 meeting-only certificates and the three covered shares.
// (2) Actual normalized paths 1111110 + M blocks (11100 / 111100) + 0: conditions, greedy piece length, W/O.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Blocks
{
    static BigInteger T(BigInteger n) { return n.IsEven ? n >> 1 : (3 * n + 1) >> 1; }
    static BigInteger Tn(BigInteger n, int k) { for (int i = 0; i < k; i++) n = T(n); return n; }
    public static string Certs()
    {
        BigInteger N = BigInteger.Parse("32641041878667109915951975"), S = BigInteger.Parse("231029321891594808422774159179776"), Q = 64 * S;
        int[] hs = { 8, 32, 49 }, ss = { 103, 104, 103 }; string[] words = { "1", "111110100101", "1" };
        string[] As = { "1251577774600309576589167263543415", "7032184495007319761382751506853663", "7665913756145491179960320477888403" };
        string[] Qs = { "10012622019972966405262287944343396", "14064368927918131137158549869694976", "10012622019972966405262287944343396" };
        StringBuilder sb = new StringBuilder("Q=" + Q);
        for (int k = 0; k < 3; k++)
        {
            BigInteger A = BigInteger.Parse(As[k]), B = BigInteger.Parse(Qs[k]); int l = words[k].Length;
            bool ok = true;
            for (int w = 0; w < 3; w++)
            {
                BigInteger n = N + S * hs[k] + Q * w, m = A + B * w, v = m; string par = "";
                for (int i = 0; i < l; i++) { par += v.IsEven ? "0" : "1"; v = T(v); }
                ok &= v == Tn(n, ss[k]) && m < n && m > 0 && par == words[k];
            }
            sb.Append("\nh=" + hs[k] + " ok " + ok + " Qm " + Qs[k] + " B<Q " + (B < Q) + " n-m " + (N + S * hs[k] - A) + " + " + (Q - B) + "w");
        }
        BigInteger odd = BigInteger.Parse("35146747157046430569305168545451") * 192 + 11;
        sb.Append("\nodd numerator ok " + (odd == BigInteger.Parse("6748175454152914669306592360726603")) + " fine " + (new BigInteger(196633) * 3 == 9217 * 64 + 11) + " parent " + (BigInteger.Parse("62044990472761") * 576 + 11 == BigInteger.Parse("35737914512310347")));
        return sb.ToString();
    }
    static bool Balanced(string s)
    {
        int n = s.Length; int[] pre = new int[n + 1]; for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + (s[i] - '0');
        for (int len = 1; len <= n; len++) { int lo = 999999, hi = -1; for (int i = 0; i + len <= n; i++) { int c = pre[i + len] - pre[i]; if (c < lo) lo = c; if (c > hi) hi = c; } if (hi - lo > 1) return false; }
        return true;
    }
    public static string Paths(int[] Ms)
    {
        StringBuilder sb = new StringBuilder();
        foreach (int M in Ms)
        {
            StringBuilder w = new StringBuilder("1111110"); BigInteger num = 1, den = 1;
            for (int i = 0; i < M; i++)
            {
                if (num * 27 >= den * 32) { w.Append("11100"); num *= 27; den *= 32; } else { w.Append("111100"); num *= 81; den *= 64; }
            }
            bool window = num * 5 > den * 6 && num * 5 < den * 7;
            w.Append("0"); string word = w.ToString(); int len = word.Length; string full = word + "0";
            // lift the residue one parity at a time
            BigInteger z = 0, a = 0, step = 1; // z mod 2^k realizes the first k letters; a = T^k(z)
            int three = 0; BigInteger p3 = 1;
            for (int k = 0; k < full.Length; k++)
            {
                if ((a.IsEven ? '0' : '1') != full[k]) { z += step; a += p3; }
                if (full[k] == '1') { a = (3 * a + 1) >> 1; p3 *= 3; three++; } else a >>= 1;
                step <<= 1;
            }
            z += step * (BigInteger.One << 40);
            List<BigInteger> st = new List<BigInteger>(); BigInteger v = z; bool parity = true;
            for (int k = 0; k <= len; k++) { st.Add(v); parity &= (v.IsEven ? '0' : '1') == full[k]; v = T(v); }
            BigInteger q = st[len], x = (q - 1) / 3;
            bool cond = (q - 1) % 3 == 0 && !x.IsEven && z < x && 3 * z >= 2 * x - 1;
            HashSet<BigInteger> seen = new HashSet<BigInteger>(); bool simple = true;
            for (int k = 1; k <= len; k++) simple &= st[k] >= x && !(st[k] % 3).IsZero && seen.Add(st[k]) && (k == len || st[k] != q);
            string suffix = word.Substring(1); int start = 0, longest = 0;
            while (start < suffix.Length) { int e = start + 1; while (e < suffix.Length && Balanced(suffix.Substring(start, e + 1 - start))) e++; if (e - start > longest) longest = e - start; start = e; }
            BigInteger scale = BigInteger.Pow(10, 30) * z, W = 0, O = 0; int odd = 0;
            for (int k = 1; k <= len; k++) { BigInteger t = scale / st[k]; W += t; if (k < len && !st[k].IsEven) { O += t; odd++; } }
            double ratio = (double)(W * BigInteger.Pow(10, 12) / O) / 1e12;
            sb.Append("M=" + M + " steps " + (len - 1) + " odd " + odd + " r in (6/5,7/5) " + window + " parity " + parity + " conditions " + cond + " simple " + simple + " longest piece " + longest + " W/O " + ratio.ToString("F10") + "\n");
        }
        return sb.ToString();
    }
}
