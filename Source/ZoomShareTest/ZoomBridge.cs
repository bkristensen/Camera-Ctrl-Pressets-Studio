using System.Runtime.InteropServices;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.ApplicationDirectory |
    DllImportSearchPath.UseDllDirectoryForDependencies | DllImportSearchPath.System32)]

namespace ZoomShareTest
{
    internal static class ZoomBridge
    {
        private const string Library = "ZoomShareBridge.dll";

        internal enum Event
        {
            Auth, Connection, Meeting, ShareStarted, ShareStopped, AudioStarted, AudioStopped, PauseChanged, Result
        }

        internal enum Command
        {
            CanStart, ComputerSound, AudioMode, OptimizeVideo, StartMonitor, Stop, PauseResume
        }

        internal enum Dispatch { Rejected, Accepted, ToolkitUnavailable }
        internal enum AuthResult { Success, NetworkError, VerifyUserFailed, Failed }
        internal enum ConnectionStatus { Idle, Timeout, Connected, Disconnected }
        internal enum AudioMode { ZoomDefault, Mono, Stereo }
        internal enum Result
        {
            Unknown, Success, NotImplemented, WrongUsage, InvalidArgument, InternalError,
            NoPermission, RateLimitReached, OperationTimeout, VersionIncompatible
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate void Notify(Event kind, int requestId, int code);

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ZoomShareBridgeVersion();

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        internal static extern int ConnectZoom(string token, Notify notify);

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void DisconnectZoom();

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int GetZoomMeetingStatus();

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int GetZoomShareOptions();

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        internal static extern Dispatch RunZoomShareCommand(Command command, int requestId, int option, string monitor);
    }
}
