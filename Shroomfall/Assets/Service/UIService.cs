using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.UI.Enum;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class UIService : IService
    {
        #region Attributes
        private readonly UIState uiState;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public IUIState UIState { get { return uiState; } }
        #endregion

        public UIService()
        { 
            uiState = new UIState();
        }

        #region Methods
        public Task InitializeAsync()
        {
            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            return Task.CompletedTask;
        }

        public void ShowPopUp(
            PopUpType type,
            string message)
        {
            uiState.ShowPopUp(type, message);
        }

        public void ApplyGameState(
            IGameState game)
        {
            uiState.ApplyGameState(game);
        }

        public void SetCursor(
            CursorType cursorType)
        {
            uiState.SetCursor(cursorType);
        }
        #endregion
    }
}
