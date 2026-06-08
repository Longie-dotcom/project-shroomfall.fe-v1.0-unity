using Assets.UI.Enum;
using System;

namespace Assets.State.Interface
{
    public interface IUIState
    {
        bool ShowMainMenu { get; }
        bool ShowSessionRegistry { get; }
        bool ShowSettingMenu { get; }
        bool ShowSignIn { get; }
        bool ShowSignUp { get; }

        event Action<UIState> OnUIStateChanged;
        event Action<(PopUpType type, string message)> OnPopUpRequested;
        event Action<CursorType> OnCursorChanged;
    }
}
