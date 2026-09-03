using Assets.Service;
using Assets.Service.Enum;
using Assets.UI.Model;
using Assets.UI.Screen.SettingMenu;
using Contract;
using System;
using System.Collections.Generic;

namespace Assets.UI.HUD.HUDSetting
{
    public class HUDSettingPresenter : IDisposable
    {
        #region Attributes
        private readonly SettingService settingService;
        private readonly HUDSettingView hudSettingView;

        private readonly LocaleCatalogSO localeCatalog;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public HUDSettingPresenter(
            SettingService settingService,
            HUDSettingView hudSettingView,

            LocaleCatalogSO localeCatalog)
        {
            this.settingService = settingService;
            this.hudSettingView = hudSettingView;

            this.localeCatalog = localeCatalog;

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Inbound
            hudSettingView.OnScreenSelectionChanged -= OnScreenSelectionChanged;
            hudSettingView.OnLocaleSelectionChanged -= OnLocaleSelectionChanged;
            hudSettingView.OnShown -= OnShown;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(SettingMenuPresenter));

            // Inbound
            hudSettingView.OnScreenSelectionChanged += OnScreenSelectionChanged;
            hudSettingView.OnLocaleSelectionChanged += OnLocaleSelectionChanged;
            hudSettingView.OnShown += OnShown;
        }

        private void OnScreenSelectionChanged(
            string value,
            bool isSelected)
        {
            if (!isSelected) return;
            if (System.Enum.TryParse<ScreenPreset>(value, true, out var preset)) settingService.SetScreenPreset(preset);
        }

        private void OnLocaleSelectionChanged(
            string value,
            bool isSelected)
        {
            if (!isSelected) return;
            settingService.ChangeLocale(value);
        }

        private void OnShown()
        {
            List<IconModel> selectorItems = new List<IconModel>();

            foreach (var locale in Constraint.SUPPORTED_LOCALES)
            {
                if (localeCatalog.TryGet(locale.code, out var asset))
                {
                    selectorItems.Add(
                        new IconModel()
                        {
                            Description = locale.name,
                            Id = locale.code,
                            Name = locale.name,
                            Icon = asset.icon
                        });
                }
            }

            hudSettingView.BindLocaleIcons(selectorItems, settingService.SettingState.CurrentLocale);
            hudSettingView.BindScreenSelector(settingService.SettingState.ScreenPreset.ToString());
        }
        #endregion
    }
}
