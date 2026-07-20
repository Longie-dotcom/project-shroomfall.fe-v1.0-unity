using Assets.Service;
using Assets.Utility;
using System;

namespace Assets.UI.HUD.Console
{
    public class ConsolePresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly ConsoleService consoleService;
        private readonly ConsoleView consoleView;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public ConsolePresenter(
            UIService uiService,
            ConsoleService consoleService,
            ConsoleView consoleView)
        {
            this.uiService = uiService;
            this.consoleService = consoleService;
            this.consoleView = consoleView;

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            consoleService.ConsoleState.OnReceivedChat -= consoleView.AppendMessage;
            uiService.UIState.OnUIStateChanged -= consoleView.HandleUIState;

            // Inbound
            consoleView.OnSendClicked -= OnSendChatClicked;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(ConsolePresenter));

            // Outbound
            consoleService.ConsoleState.OnReceivedChat += consoleView.AppendMessage;
            uiService.UIState.OnUIStateChanged += consoleView.HandleUIState;

            // Inbound
            consoleView.OnSendClicked += OnSendChatClicked;
        }

        private void OnSendChatClicked(string message)
        {
            AsyncHelper.Run(uiService, async () => 
            { 
                await consoleService.PlayerChat(message); 
            });
        }
        #endregion
    }
}
