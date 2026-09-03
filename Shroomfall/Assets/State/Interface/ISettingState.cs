using Assets.Service.Enum;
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
        ScreenPreset ScreenPreset { get; }

        event Action<ISettingState> OnChanged;

        string CurrentLocale { get; }
    }
}
