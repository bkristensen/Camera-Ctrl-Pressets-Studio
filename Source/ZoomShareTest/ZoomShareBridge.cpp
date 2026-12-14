#include <Windows.h>
#include <atomic>
#include <string>
#include "ToolSuiteProxyInterface.h"

using namespace ZMToolSuiteProxy;

namespace
{
    using TestEvent = void(__cdecl*)(int kind, int requestId, int code);
    enum Event { Auth, Connection, Meeting, ShareStarted, ShareStopped, AudioStarted, AudioStopped, PauseChanged, Result };
    enum Command { CanStart, ComputerSound, AudioMode, OptimizeVideo, StartMonitor, Stop, PauseResume };
    enum Dispatch { Rejected, Accepted, ToolkitUnavailable };

    std::atomic<TestEvent> callback{nullptr};
    bool initialized = false;

    void Report(Event kind, int code, int requestId = 0)
    {
        if (const auto notify = callback.load())
            notify(kind, requestId, code);
    }

    class Listener final : public IZMToolSuiteProxyListener
    {
        void OnAuthResult(ZMToolSuiteProxyAuthResult result) override { Report(Auth, result); }
        void OnIPCConnectStatusChanged(ZMToolSuiteIPCConnectStatus status, std::string) override { Report(Connection, status); }
        void OnMeetingStatusChanged(ZMToolSuiteMeetingStatus status) override { Report(Meeting, status); }
        void OnStartSendShare(ZMToolSuiteMeetingInstance instance) override
        {
            if (instance == ZMToolSuiteMeetingInstance_Default) Report(ShareStarted, instance);
        }
        void OnStopSendShare(ZMToolSuiteMeetingInstance instance) override
        {
            if (instance == ZMToolSuiteMeetingInstance_Default) Report(ShareStopped, instance);
        }
        void OnStartShareAudio(ZMToolSuiteMeetingInstance instance) override
        {
            if (instance == ZMToolSuiteMeetingInstance_Default) Report(AudioStarted, instance);
        }
        void OnStopShareAudio(ZMToolSuiteMeetingInstance instance) override
        {
            if (instance == ZMToolSuiteMeetingInstance_Default) Report(AudioStopped, instance);
        }
        void OnShareSendStatusChanged(unsigned int, bool paused, ZMToolSuiteMeetingInstance instance) override
        {
            if (instance == ZMToolSuiteMeetingInstance_Default) Report(PauseChanged, paused);
        }

        void OnUserStatusChanged(ZMToolSuiteUserList, ZMToolSuiteMeetingInstance) override {}
        void OnMeetingShareOptionsChanged(ZMToolSuiteShareOptions&) override {}
        void OnUserRaisedHand(ZMToolSuiteMeetingInstance, unsigned int) override {}
        void OnUserLowerHand(ZMToolSuiteMeetingInstance, unsigned int) override {}
        void OnRecordingStatusChanged(ZMToolSuiteMeetingInstance) override {}
        void OnEmojiReactionReceived(unsigned int, SendEmojiReactionParam, ZMToolSuiteMeetingInstance) override {}
        void OnEmojiReactionReceivedInWebinar(IToolSuiteVector<WebinarEmojiContent>*, ZMToolSuiteMeetingInstance) override {}
        void OnEmojiFeedbackReceived(unsigned int, IPCFeedbackReactionType, ZMToolSuiteMeetingInstance) override {}
        void OnAllHandsLowered(ZMToolSuiteMeetingInstance) override {}
        void OnGroupLayoutUpdate(ZMToolSuiteMeetingInstance) override {}
        void OnMyVideoStatusChange(bool, ZMToolSuiteMeetingInstance) override {}
        void OnStartViewAudio(unsigned int, ZMToolSuiteMeetingInstance) override {}
        void OnStopViewAudio(unsigned int, ZMToolSuiteMeetingInstance) override {}
        void OnShareContentTypeChanged(ZMToolSuiteProxyShareContentType, unsigned int, ZMToolSuiteMeetingInstance) override {}
        void OnShareStatusChanged(unsigned int, ZMToolSuiteShareStatus, ZMToolSuiteMeetingInstance) override {}
        void OnSharedVideoEnded(ZMToolSuiteMeetingInstance) override {}
        void OnVideoFileSharePlayError(ZMToolSuiteProxySharePlayError, ZMToolSuiteMeetingInstance) override {}
        void OnMyAudioStatusChanged(bool, ZMToolSuiteMeetingInstance) override {}
        void OnOriginalSoundStatusChange(bool, ZMToolSuiteMeetingInstance) override {}
        void OnUnreadChatCountChange(unsigned int, ZMToolSuiteMeetingInstance) override {}
        void OnChatWindowStatusChange(bool, ZMToolSuiteMeetingInstance) override {}
        void OnMeetingViewTypeChange(IPCMeetingViewType, ZMToolSuiteMeetingInstance) override {}
        void OnFullScreenStatusChange(bool, ZMToolSuitMonitorType, ZMToolSuiteMeetingInstance) override {}
    };

    Listener listener;
}

#define TEST_EXPORT extern "C" __declspec(dllexport)

TEST_EXPORT int __cdecl ZoomShareBridgeVersion()
{
    return 1;
}

TEST_EXPORT int __cdecl ConnectZoom(const wchar_t* token, TestEvent notify)
{
    if (!initialized)
    {
        InitZMToolSuite();
        initialized = true;
    }
    callback.store(notify);
    SetToolSuiteProxyListener(&listener);
    ZMToolSuiteProxyAuthContext context;
    context.domain = L"https://zoom.us";
    context.accessToken = token;
    return StartToolSuiteAuth(context);
}

TEST_EXPORT void __cdecl DisconnectZoom()
{
    callback.store(nullptr);
    if (initialized)
    {
        SetToolSuiteProxyListener(nullptr);
        UninitZMToolSuite();
        initialized = false;
    }
}

TEST_EXPORT int __cdecl GetZoomMeetingStatus()
{
    const auto meetingToolkit = initialized ? meeting::GetMeetingToolkit() : nullptr;
    return meetingToolkit ? meetingToolkit->GetMeetingStatus() : -1;
}

TEST_EXPORT int __cdecl GetZoomShareOptions()
{
    const auto share = initialized ? meeting::GetShareToolkit() : nullptr;
    if (!share)
        return -1;
    return (share->IsSupportShareComputerSound() ? 1 : 0)
        | (share->IsShareComputerSoundFeatureOn() ? 2 : 0)
        | (share->IsSupportOptimizeForSharedVideo() ? 4 : 0)
        | (share->IsOptimizeForSharedVideoFeatureOn() ? 8 : 0);
}

TEST_EXPORT int __cdecl RunZoomShareCommand(int command, int requestId, int option, const wchar_t* monitor)
{
    const auto share = initialized ? meeting::GetShareToolkit() : nullptr;
    if (!share)
        return ToolkitUnavailable;

    const auto completed = [requestId](const BaseResult& result) { Report(Result, result.error_code, requestId); };
    switch (command)
    {
        case CanStart: return share->CanStartShare(completed);
        case ComputerSound: return share->EnableShareComputerSoundFeature(option != 0, completed);
        case AudioMode: return share->SetAudioShareMode(static_cast<ZMToolSuiteAudioShareMode>(option), completed);
        case OptimizeVideo: return share->EnableOptimizeForSharedVideoFeature(option != 0, completed);
        case StartMonitor:
        {
            std::wstring device(monitor);
            return share->StartMonitorShare(device.data(), completed);
        }
        case Stop: return share->StopShare(completed);
        case PauseResume: return share->PauseResumeShareToggle(completed);
        default: return Rejected;
    }
}
