using System;
using System.IO;
using Nocturne.Startup;

string root = Path.Combine(Path.GetTempPath(), "NocturneIsolation-" + Guid.NewGuid().ToString("N"));
string client = Path.Combine(root, "BepInEx");
string source = Path.Combine(client, "unity-libs");
string target = Path.Combine(root, "BepInEx_Server", "unity-libs");
Directory.CreateDirectory(source);
File.WriteAllText(Path.Combine(source, "UnityEngine.CoreModule.dll"), "client-sentinel");
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAILED: " + name);
    Console.WriteLine("PASS: " + name);
}
try
{
    Check(CacheIsolation.IsUnityLibsLink(client, target, source), "exact server cache link");
    Check(!CacheIsolation.IsUnityLibsLink(client, Path.Combine(root,"BepInEx_Server","plugins"),source), "plugin links untouched");
    Check(!CacheIsolation.IsUnityLibsLink(client, target, Path.Combine(root,"other","unity-libs")), "other source untouched");
    CacheIsolation.EnsurePrivateDirectory(client,target,()=>false);
    Check(Directory.Exists(target) && !File.Exists(Path.Combine(target,"UnityEngine.CoreModule.dll")), "fresh private cache");
    File.WriteAllText(Path.Combine(target,"server.txt"),"server");
    CacheIsolation.EnsurePrivateDirectory(client,target,()=>true);
    Check(File.ReadAllText(Path.Combine(target,"server.txt"))=="server", "existing private cache retained");
    Directory.Delete(target,true);
    if (OperatingSystem.IsWindows())
    {
        using var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe",
            "/d /c mklink /J \"" + target + "\" \"" + source + "\"") { UseShellExecute = false });
        p!.WaitForExit();
        Check(p.ExitCode==0,"Windows junction created");
    }
    else Directory.CreateSymbolicLink(target,source);
    bool refused=false;
    try { CacheIsolation.EnsurePrivateDirectory(client,target,()=>true); }
    catch(IOException) { refused=true; }
    Check(refused && (File.GetAttributes(target)&FileAttributes.ReparsePoint)!=0,"active-server repair refused");
    CacheIsolation.EnsurePrivateDirectory(client,target,()=>false);
    Check((File.GetAttributes(target)&FileAttributes.ReparsePoint)==0,"legacy junction migrated");
    Check(File.ReadAllText(Path.Combine(source,"UnityEngine.CoreModule.dll"))=="client-sentinel","client DLL untouched");
    File.WriteAllText(Path.Combine(target,"UnityEngine.CoreModule.dll"),"server-sentinel");
    Check(File.ReadAllText(Path.Combine(source,"UnityEngine.CoreModule.dll"))=="client-sentinel","server writes cannot alter client");
}
finally
{
    foreach(var link in Directory.GetDirectories(root,"Nocturne-server-unity-link-backup-*"))
        Directory.Delete(link,false);
    if (Directory.Exists(target) && (File.GetAttributes(target)&FileAttributes.ReparsePoint)!=0)
        Directory.Delete(target,false);
    Directory.Delete(root,true);
}
