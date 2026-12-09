using System;
using System.IO;

namespace Nocturne.Startup
{
    public static class CacheIsolation
    {
        private static string Full(string path) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        private static bool Same(string left, string right) => string.Equals(Full(left), Full(right),
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

        public static bool IsUnityLibsLink(string clientRoot, string destination, string source)
        {
            try
            {
                string parent = Path.GetDirectoryName(Full(clientRoot))!;
                return Same(source, Path.Combine(clientRoot, "unity-libs")) &&
                    Same(destination, Path.Combine(parent, "BepInEx_Server", "unity-libs"));
            }
            catch (ArgumentException) { return false; }
        }

        public static void EnsurePrivateDirectory(string clientRoot, string destination, Func<bool> serverRunning)
        {
            if (!IsUnityLibsLink(clientRoot, destination, Path.Combine(clientRoot, "unity-libs")))
                throw new InvalidOperationException("Unexpected cache path.");
            string serverRoot = Path.GetDirectoryName(Full(destination))!;
            Directory.CreateDirectory(serverRoot);
            if ((File.GetAttributes(serverRoot) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Server root itself is a directory link.");
            FileAttributes attrs;
            try { attrs = File.GetAttributes(destination); }
            catch (FileNotFoundException) { attrs = 0; }
            catch (DirectoryNotFoundException) { attrs = 0; }

            if (attrs != 0 && (attrs & FileAttributes.ReparsePoint) == 0)
            {
                if ((attrs & FileAttributes.Directory) == 0)
                    throw new IOException("Server cache path is not a directory.");
                return; // Keep a previously generated independent cache.
            }
            if (serverRunning())
                throw new IOException("Another V Rising server is still running. Refusing to modify a shared cache.");
            string? backup = null;
            if ((attrs & FileAttributes.ReparsePoint) != 0)
            {
                // Move the link itself, never delete or traverse the linked client files.
                backup = Path.Combine(Path.GetDirectoryName(serverRoot)!, "Nocturne-server-unity-link-backup-" + Guid.NewGuid().ToString("N"));
                Directory.Move(destination, backup);
            }
            try
            {
                Directory.CreateDirectory(destination);
                if ((File.GetAttributes(destination) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Server cache is still linked.");
            }
            catch
            {
                if (backup != null && !Directory.Exists(destination))
                    Directory.Move(backup, destination);
                throw;
            }
        }
    }
}
