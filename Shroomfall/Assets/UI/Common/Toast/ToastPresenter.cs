using Assets.Service;
using Assets.UI.Enum;
using System;

namespace Assets.UI.Common.Toast
{
    public readonly struct ToastData
    {
        public readonly ToastType Type;
        public readonly string Message;

        public ToastData(
            ToastType type, 
            string message)
        {
            Type = type;
            Message = message;
        }
    }

    public class ToastPresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly ToastView toastView;

        private ToastData? current;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public ToastPresenter(
            UIService uiService,
            ToastView toastView)
        {
            this.uiService = uiService;
            this.toastView = toastView;

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Inbound
            toastView.OnOkClicked -= OnOkClicked;

            // Outbound
            uiService.UIState.OnToastRequested -= OnToastRequested;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(ToastPresenter));

            // Inbound
            toastView.OnOkClicked += OnOkClicked;

            // Outbound
            uiService.UIState.OnToastRequested += OnToastRequested;
        }

        private void OnOkClicked()
        {
            current = null;
            toastView.Hide();
        }

        private void OnToastRequested(
            (ToastType type, string message) request)
        {
            current = new ToastData(request.type, request.message);

            switch (current.Value.Type)
            {
                case ToastType.Information:
                    toastView.ShowInformation(current.Value.Message);
                    break;

                case ToastType.Error:
                    toastView.ShowError(current.Value.Message);
                    break;
            }
        }
        #endregion
    }
}
