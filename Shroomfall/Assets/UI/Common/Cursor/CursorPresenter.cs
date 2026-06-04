using System;
using Assets.Service;
using Assets.UI.Enum;

namespace Assets.UI.Common.Popup
{
    public class CursorPresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly CursorView cursorView;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public CursorPresenter(
            UIService uiService,
            CursorView cursorView)
        {
            this.uiService = uiService;
            this.cursorView = cursorView;

            Bind();

            cursorView.Apply(CursorType.Default);
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            uiService.UIState.OnCursorChanged -= cursorView.Apply;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(CursorPresenter));

            // Outbound
            uiService.UIState.OnCursorChanged += cursorView.Apply;
        }

        public void BindTarget(
            CursorTarget target)
        {
            target.Bind(uiService.SetCursor);
        }

        public void UnbindTarget(
            CursorTarget target)
        {
            target.Bind(null);
        }
        #endregion
    }
}
