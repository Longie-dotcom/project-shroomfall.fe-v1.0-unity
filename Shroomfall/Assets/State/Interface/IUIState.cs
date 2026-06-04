using Assets.UI.Enum;
using System;

namespace Assets.State.Interface
{
    public interface IUIState
    {
        bool ShowMenu { get; }
        bool ShowHUD { get; }
        bool ShowLoading { get; }

        event Action<UIState> OnUIStateChanged;
        event Action<(PopUpType type, string message)> OnPopUpRequested;

        CursorType CurrentCursor { get; }

        event Action<CursorType> OnCursorChanged;
    }
}
