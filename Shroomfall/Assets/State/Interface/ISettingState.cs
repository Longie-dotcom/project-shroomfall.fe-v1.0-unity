using System;

namespace Assets.State.Interface
{
    public interface ISettingState
    {
        // Visual
        float AnimationSpeedMultiplier { get; }

        // Input / Networking
        float MoveSendRate { get; }

        // Screen
        int ScreenWidth { get; }
        int ScreenHeight { get; }
        bool Fullscreen { get; }

        event Action<ISettingState> OnChanged;

        string CurrentLocale { get; }
    }
}
