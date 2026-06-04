using Assets.Service.Enum;
using Assets.State.Interface;
using Assets.UI.Enum;
using System;

namespace Assets.State
{
    public class UIState : IUIState
    {
        #region Attributes
        #endregion

        #region Properites
        public bool ShowMenu { get; private set; }
        public bool ShowHUD { get; private set; }
        public bool ShowLoading { get; private set; }

        public event Action<UIState> OnUIStateChanged;
        public event Action<(PopUpType type, string message)> OnPopUpRequested;

        public CursorType CurrentCursor { get; private set; }

        public event Action<CursorType> OnCursorChanged;
        #endregion

        public UIState() 
        {
            SetCursor(CursorType.Default);
        }

        #region Methods
        public void ShowPopUp(
            PopUpType type, 
            string message)
        {
            OnPopUpRequested?.Invoke((type, message));
        }

        public void ApplyGameState(
            IGameState game)
        {
            ShowMenu = game.Phase == GamePhase.Menu;
            ShowHUD = game.Phase == GamePhase.InGame;
            ShowLoading = game.Phase == GamePhase.Loading;

            OnUIStateChanged?.Invoke(this);
        }

        public void SetCursor(
            CursorType type)
        {
            if (CurrentCursor == type) return;

            CurrentCursor = type;
            OnCursorChanged?.Invoke(type);
        }
        #endregion
    }
}
