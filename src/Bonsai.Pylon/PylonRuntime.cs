using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Win32;

namespace Bonsai.Pylon
{
    static class PylonRuntime
    {
        const string AssemblyName = "Basler.Pylon";
        const string AssemblyFileName = AssemblyName + ".dll";
        const string PathEnvironmentVariable = "PATH";
        const int SupportedMajorVersion = 7;

        static Assembly pylonAssembly;

        [ModuleInitializer]
        internal static void Initialize()
        {
            AppDomain.CurrentDomain.AssemblyResolve += ResolvePylonAssembly;
            var runtimeDirectory = GetRuntimeDirectory();
            if (runtimeDirectory != null)
            {
                AddLibraryPath(runtimeDirectory);
            }
        }

        static Assembly ResolvePylonAssembly(object sender, ResolveEventArgs args)
        {
            var requestedName = new AssemblyName(args.Name).Name;
            if (!string.Equals(requestedName, AssemblyName, StringComparison.OrdinalIgnoreCase))
                return null;

            if (pylonAssembly != null)
                return pylonAssembly;

            var assemblyPath = GetAssemblyPath();
            if (assemblyPath == null)
                return null;

            var installedVersion = FileVersionInfo.GetVersionInfo(assemblyPath);
            if (installedVersion.FileMajorPart != SupportedMajorVersion)
            {
                var message = string.Format(
                    "The installed pylon software version {0} is not supported. This build requires " +
                    "pylon major version {1}. Install a compatible pylon software version, or update to a " +
                    "package version targeting the installed one.",
                    installedVersion.FileVersion, SupportedMajorVersion);
                throw new InvalidOperationException(message);
            }

            return pylonAssembly = Assembly.LoadFrom(assemblyPath);
        }

        static string GetAssemblyPath()
        {
            var installDirectory = GetInstallDirectory();
            if (installDirectory == null)
                return null;

            var architecture = Environment.Is64BitProcess ? "x64" : "x86";
            var assemblyPath = Path.Combine(
                installDirectory, "Development", "Assemblies", AssemblyName, architecture, AssemblyFileName);
            return File.Exists(assemblyPath) ? assemblyPath : null;
        }

        static string GetRuntimeDirectory()
        {
            var installDirectory = GetInstallDirectory();
            if (installDirectory == null)
                return null;

            var architecture = Environment.Is64BitProcess ? "x64" : "Win32";
            var runtimeDirectory = Path.Combine(installDirectory, "Runtime", architecture);
            return Directory.Exists(runtimeDirectory) ? runtimeDirectory : null;
        }

        static string GetInstallDirectory()
        {
            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
                return null;

            var view = Environment.Is64BitProcess ? RegistryView.Registry64 : RegistryView.Registry32;
            using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
            using var key = baseKey.OpenSubKey(@"SOFTWARE\Basler\pylon");
            var installDirectory = key?.GetValue("InstallationFolder") as string;
            return string.IsNullOrEmpty(installDirectory) ? null : installDirectory;
        }

        static void AddLibraryPath(string path)
        {
            var currentPath = Environment.GetEnvironmentVariable(PathEnvironmentVariable);
            if (currentPath == null || !currentPath.Contains(path))
            {
                currentPath = string.Join(Path.PathSeparator.ToString(), path, currentPath);
                Environment.SetEnvironmentVariable(PathEnvironmentVariable, currentPath);
            }

            NativeMethods.AddDllDirectory(path);
        }
    }
}
