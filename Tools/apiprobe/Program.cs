using System;
using System.Linq;
using System.Reflection;

class Program
{
    static string Dir = @"C:\Users\alala\Desktop\progect_botn\NEKOPARA_ru\Tools\download\bepinex\BepInEx\core";

    static void DumpAll(string path)
    {
        try
        {
            var asm = Assembly.LoadFrom(path);
            Console.WriteLine("===== " + asm.GetName().Name + " =====");
            Type[] types;
            try { types = asm.GetTypes(); }
            catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
            foreach (var t in types.OrderBy(t => t.FullName))
            {
                Console.WriteLine("TYPE " + t.FullName);
                try
                {
                    foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                    {
                        string p = string.Join(", ", m.GetParameters().Select(x => x.ParameterType.Name + " " + x.Name));
                        Console.WriteLine("   M " + (m.IsStatic ? "static " : "") + m.ReturnType.Name + " " + m.Name + "(" + p + ")");
                    }
                }
                catch { }
            }
        }
        catch (Exception ex) { Console.WriteLine("ERR " + path + ": " + ex.Message); }
    }

    static void Main()
    {
        DumpAll(System.IO.Path.Combine(Dir, "Il2CppInterop.HarmonySupport.dll"));
    }
}
