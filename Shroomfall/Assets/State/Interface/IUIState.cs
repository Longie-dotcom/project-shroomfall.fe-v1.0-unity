using Assets.UI.Enum;
using System;

namespace Assets.State.Interface
{
    public interface IUIState
    {
        bool ShowMainMenu { get; }
        bool ShowHostCombat { get; }
        bool ShowJoinCombat { get; }
        bool ShowCreateSession { get; }
        bool ShowListSession { get; }
        bool ShowSettingMenu { get; }
        bool ShowSignIn { get; }
        bool ShowSignUp { get; }
        bool ShowHUD { get; }
        CursorType CurrentCursor { get; }

        event Action<UIState> OnUIStateChanged;
        event Action<(ToastType type, string message)> OnToastRequested;
        event Action<bool> OnLoadingChanged;
        event Action<bool> OnGlobalInteractableChanged;
        event Action<CursorType> OnCursorChanged;
    }
}
