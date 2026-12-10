using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic;
class P{ static void Main(string[] a){ var L=File.ReadAllLines(a[0]); var h=L[0].Split(',').ToList(); int ik=h.IndexOf("steps"), ir=h.IndexOf("residue_mod_2pow_steps");
 var keys=L.Skip(1).Where(x=>x.Trim()!="").Select(x=>{var c=x.Split(',');return (k:int.Parse(c[ik]),r:BigInteger.Parse(c[ir]));}).Distinct().ToList();
 var set=keys.ToHashSet(); int nested=keys.Count(p=>keys.Select(q=>q.k).Distinct().Any(j=>j<p.k&&set.Contains((j,p.r&((BigInteger.One<<j)-1)))));
 int K=keys.Max(p=>p.k); BigInteger num=0; foreach(var p in keys)num+=BigInteger.One<<(K-p.k);
 var den=BigInteger.One<<K; var dec=(num*BigInteger.Pow(10,14))/den;
 Console.WriteLine($"keys={keys.Count} nested={nested} maxk={K} sum2^-k=0.{dec.ToString().PadLeft(14,'0')}"); }}
