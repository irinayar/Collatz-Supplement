// Runner for the programs that are written as a static class with public static methods (no Main of their own).
// Usage: copy this file as Program.cs next to the class file and template.csproj, then
//   dotnet run -c Release -- ClassName                  runs ClassName.Run() if it exists, otherwise lists the public static methods
//   dotnet run -c Release -- ClassName Method a b c     calls ClassName.Method(a, b, c); arguments are converted to the parameter types
//                                                       (int, long, double, bool, string, System.Numerics.BigInteger); string[] gets all remaining arguments
using System;
using System.Linq;
using System.Numerics;
using System.Reflection;

public static class RunClass
{
    static object Conv(string s, Type t)
    {
        if (t == typeof(BigInteger)) return BigInteger.Parse(s);
        return Convert.ChangeType(s, t);
    }

    public static int Main(string[] args)
    {
        if (args.Length == 0) { Console.WriteLine("usage: dotnet run -c Release -- ClassName [Method args...]"); return 2; }
        Type t = AppDomain.CurrentDomain.GetAssemblies().SelectMany(a => { try { return a.GetTypes(); } catch { return new Type[0]; } })
            .FirstOrDefault(x => x.Name == args[0] && x != typeof(RunClass));
        if (t == null) { Console.WriteLine("class not found: " + args[0]); return 3; }
        const BindingFlags F = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly;
        string name = args.Length > 1 ? args[1] : "Run";
        MethodInfo m = t.GetMethods(F).FirstOrDefault(x => x.Name == name && !x.IsSpecialName);
        if (m == null)
        {
            Console.WriteLine("methods of " + t.Name + ":");
            foreach (var x in t.GetMethods(F).Where(x => !x.IsSpecialName && !x.Name.StartsWith("<")))
                Console.WriteLine("  " + x.ReturnType.Name + " " + x.Name + "(" + string.Join(", ", x.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name)) + ")");
            return args.Length > 1 ? 4 : 0;
        }
        var ps = m.GetParameters();
        var rest = args.Skip(2).ToArray();
        object[] callArgs;
        if (ps.Length == 1 && ps[0].ParameterType == typeof(string[])) callArgs = new object[] { rest };
        else callArgs = ps.Select((p, i) => i < rest.Length ? Conv(rest[i], p.ParameterType) : (p.HasDefaultValue ? p.DefaultValue : null)).ToArray();
        object r = m.Invoke(null, callArgs);
        if (r != null) Console.WriteLine(r);
        return 0;
    }
}