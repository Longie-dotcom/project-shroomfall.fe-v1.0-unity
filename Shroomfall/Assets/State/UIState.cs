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
        public bool ShowMainMenu { get; private set; }
        public bool ShowSessionRegistry { get; private set; }
        public bool ShowSettingMenu { get; private set; }
        public bool ShowSignIn { get; private set; }
        public bool ShowSignUp { get; private set; }
        public bool ShowHUD { get; private set; }
        public bool ShowLoading { get; private set; }
        public CursorType CurrentCursor { get; private set; }

        public event Action<UIState> OnUIStateChanged;
        public event Action<(PopUpType type, string message)> OnPopUpRequested;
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
            ShowMainMenu = game.Phase == GamePhase.MainMenu;
            ShowSessionRegistry = game.Phase == GamePhase.SessionRegistry;
            ShowSettingMenu = game.Phase == GamePhase.SettingMenu;
            ShowSignIn = game.Phase == GamePhase.SignIn;
            ShowSignUp = game.Phase == GamePhase.SignUp;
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
