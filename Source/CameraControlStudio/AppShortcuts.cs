using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Core;
using Windows.UI.Shell;
using Windows.UI.StartScreen;
using ApiInformation = Windows.Foundation.Metadata.ApiInformation;

namespace CameraControlStudio
{
    internal static class AppShortcuts
    {
        const string ShortcutName = "Camera Control Studio.lnk";
        const string TaskbarClass = "Windows.UI.Shell.TaskbarManager";
        const string StartClass = "Windows.UI.StartScreen.StartScreenManager";
        const int InsufficientBuffer = 122;
        const int NoPackage = 15700;
        const int NoApplication = 15703;
        const uint RawPath = 4;
        static readonly Guid DesktopTaskbarSupport = new Guid("CDFEFD63-E879-4134-B9A7-8283F05F9480");
        static readonly Lazy<string> ApplicationId = new Lazy<string>(GetApplicationId);

        internal static bool DesktopShortcutExists() => WithDesktopTarget(false);

        internal static void CreateDesktopShortcut() => WithDesktopTarget(true);

        static bool WithDesktopTarget(bool create) => EnsureDesktopShortcut(
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
            ApplicationId.Value, Application.ExecutablePath, create);

        static bool EnsureDesktopShortcut(string desktop, string commonDesktop, string appId, string executable, bool create)
        {
            IntPtr target = IntPtr.Zero;
            try
            {
                if (appId != null)
                    Marshal.ThrowExceptionForHR(SHParseDisplayName(@"shell:AppsFolder\" + appId, IntPtr.Zero,
                        out target, 0, IntPtr.Zero));

                if (ContainsShortcut(desktop, executable, target) || ContainsShortcut(commonDesktop, executable, target))
                    return true;

                if (!create)
                    return false;

                if (string.IsNullOrEmpty(desktop))
                    throw new DirectoryNotFoundException();

                var link = (IShellLink)new ShellLink();
                string path = Path.Combine(desktop, ShortcutName);
                string temporaryPath = Path.Combine(desktop, Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    if (target != IntPtr.Zero)
                        link.SetIDList(target);
                    else
                    {
                        link.SetPath(executable);
                        link.SetWorkingDirectory(Path.GetDirectoryName(executable));
                    }

                    ((IPersistFile)link).Save(temporaryPath, false);
                    try
                    {
                        File.Move(temporaryPath, path);
                    }
                    catch (IOException) when (File.Exists(path) && MatchesShortcut(path, executable, target))
                    {
                        // Another instance created the same shortcut.
                    }
                }
                finally
                {
                    Marshal.ReleaseComObject(link);
                    File.Delete(temporaryPath);
                }
                return true;
            }
            finally
            {
                Marshal.FreeCoTaskMem(target);
            }
        }

        static bool ContainsShortcut(string desktop, string executable, IntPtr target)
        {
            return Directory.Exists(desktop) && Directory.EnumerateFiles(desktop, "*.lnk")
                .Any(path => MatchesShortcut(path, executable, target));
        }

        static bool MatchesShortcut(string path, string executable, IntPtr target)
        {
            var link = (IShellLink)new ShellLink();
            IntPtr existingTarget = IntPtr.Zero;
            try
            {
                ((IPersistFile)link).Load(path, 0);
                if (target != IntPtr.Zero)
                {
                    link.GetIDList(out existingTarget);
                    return existingTarget != IntPtr.Zero && ILIsEqual(existingTarget, target);
                }

                var existingPath = new StringBuilder(32768);
                var arguments = new StringBuilder(2);
                link.GetPath(existingPath, existingPath.Capacity, IntPtr.Zero, RawPath);
                link.GetArguments(arguments, arguments.Capacity);
                return arguments.Length == 0 && string.Equals(executable,
                    Environment.ExpandEnvironmentVariables(existingPath.ToString()), StringComparison.OrdinalIgnoreCase);
            }
            catch (COMException)
            {
                return false;
            }
            finally
            {
                Marshal.FreeCoTaskMem(existingTarget);
                Marshal.ReleaseComObject(link);
            }
        }

        static string GetApplicationId()
        {
            uint length = 0;
            int result;
            try
            {
                result = GetCurrentApplicationUserModelId(ref length, null);
            }
            catch (EntryPointNotFoundException)
            {
                return null;
            }

            if (result == NoPackage || result == NoApplication)
                return null;
            if (result != InsufficientBuffer)
                throw new Win32Exception(result);

            var id = new StringBuilder((int)length);
            result = GetCurrentApplicationUserModelId(ref length, id);
            if (result != 0)
                throw new Win32Exception(result);
            return id.ToString();
        }

        internal static async Task<bool> IsTaskbarPinnedAsync()
        {
            var manager = GetTaskbarManager();
            return manager != null && await manager.IsCurrentAppPinnedAsync();
        }

        internal static async Task<bool> PinTaskbarAsync()
        {
            var manager = GetTaskbarManager();
            return manager != null && manager.IsPinningAllowed && await manager.RequestPinCurrentAppAsync();
        }

        static TaskbarManager GetTaskbarManager()
        {
            if (!ApiInformation.IsTypePresent(TaskbarClass) || !SupportsDesktopTaskbar())
                return null;

            var manager = TaskbarManager.GetDefault();
            return manager.IsSupported ? manager : null;
        }

        static bool SupportsDesktopTaskbar()
        {
            Marshal.ThrowExceptionForHR(WindowsCreateString(TaskbarClass, TaskbarClass.Length, out IntPtr name));
            try
            {
                // Check the Win32 support marker from the Windows SDK on the activation factory.
                Guid marker = DesktopTaskbarSupport;
                if (RoGetActivationFactory(name, ref marker, out IntPtr factory) < 0)
                    return false;
                Marshal.Release(factory);
                return true;
            }
            finally
            {
                WindowsDeleteString(name);
            }
        }

        internal static async Task<bool> IsStartPinnedAsync()
        {
            var entry = await GetStartEntryAsync();
            if (entry == null)
                return false;

            var manager = StartScreenManager.GetDefault();
            return manager.SupportsAppListEntry(entry) && await manager.ContainsAppListEntryAsync(entry);
        }

        internal static async Task<bool> PinStartAsync()
        {
            var entry = await GetStartEntryAsync();
            if (entry == null)
                return false;

            var manager = StartScreenManager.GetDefault();
            return manager.SupportsAppListEntry(entry) && await manager.RequestAddAppListEntryAsync(entry);
        }

        static async Task<AppListEntry> GetStartEntryAsync()
        {
            string id = ApplicationId.Value;
            if (id == null || !ApiInformation.IsMethodPresent(StartClass, "SupportsAppListEntry"))
                return null;

            var entries = await Package.Current.GetAppListEntriesAsync();
            return entries.FirstOrDefault(entry => string.Equals(entry.AppUserModelId, id, StringComparison.Ordinal));
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern int GetCurrentApplicationUserModelId(ref uint length, StringBuilder id);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern int SHParseDisplayName(string name, IntPtr bindContext, out IntPtr target, uint mask, IntPtr attributes);

        [DllImport("shell32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool ILIsEqual(IntPtr first, IntPtr second);

        [DllImport("combase.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern int WindowsCreateString(string text, int length, out IntPtr value);

        [DllImport("combase.dll", ExactSpelling = true)]
        static extern int WindowsDeleteString(IntPtr value);

        [DllImport("combase.dll", ExactSpelling = true)]
        static extern int RoGetActivationFactory(IntPtr className, ref Guid iid, out IntPtr factory);

        [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
        class ShellLink { }

        [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellLink
        {
            void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int length, IntPtr findData, uint flags);
            void GetIDList(out IntPtr target);
            void SetIDList(IntPtr target);
            void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder description, int length);
            void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string description);
            void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder directory, int length);
            void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string directory);
            void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder arguments, int length);
            void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string arguments);
            void GetHotkey(out short hotkey);
            void SetHotkey(short hotkey);
            void GetShowCmd(out int command);
            void SetShowCmd(int command);
            void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int length, out int index);
            void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string path, int index);
            void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string path, uint reserved);
            void Resolve(IntPtr window, uint flags);
            void SetPath([MarshalAs(UnmanagedType.LPWStr)] string path);
        }
    }
}
