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
        public bool ShowHostCombat { get; private set; }
        public bool ShowJoinCombat { get; private set; }
        public bool ShowCreateSession { get; private set; }
        public bool ShowListSession { get; private set; }
        public bool ShowSettingMenu { get; private set; }
        public bool ShowSignIn { get; private set; }
        public bool ShowSignUp { get; private set; }
        public bool ShowHUD { get; private set; }
        public CursorType CurrentCursor { get; private set; }

        public event Action<UIState> OnUIStateChanged;
        public event Action<(ToastType type, string message)> OnToastRequested;
        public event Action<bool> OnLoadingChanged;
        public event Action<bool> OnGlobalInteractableChanged;
        public event Action<CursorType> OnCursorChanged;
        #endregion

        public UIState() 
        {
            SetCursor(CursorType.Default);
        }

        #region Methods
        public void ApplyGameState(
            IGameState game)
        {
            ShowMainMenu = game.Phase == GamePhase.MainMenu;
            ShowHostCombat = game.Phase == GamePhase.HostCombat;
            ShowJoinCombat = game.Phase == GamePhase.JoinCombat;
            ShowCreateSession = game.Phase == GamePhase.CreateSession;
            ShowListSession = game.Phase == GamePhase.ListSession;
            ShowSettingMenu = game.Phase == GamePhase.SettingMenu;
            ShowSignIn = game.Phase == GamePhase.SignIn;
            ShowSignUp = game.Phase == GamePhase.SignUp;
            ShowHUD = game.Phase == GamePhase.InGame;
            OnUIStateChanged?.Invoke(this);
        }

        public void ShowToast(
            ToastType type,
            string message)
        {
            OnToastRequested?.Invoke((type, message));
        }

        public void ShowLoading(
            bool isShown)
        {
            OnLoadingChanged?.Invoke(isShown);
        }

        public void SetGlobalInteractable(
            bool interactable)
        {
            OnGlobalInteractableChanged?.Invoke(interactable);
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
