using Assets.Service;
using Assets.UI.Enum;
using Assets.Utility;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.Enum.EntityDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.UI.HUD.CustomizeCharacter
{
    public class CharacterAppearancePreview
    {
        public string SkinID;
        public Color SkinColor;

        public CharacterAppearancePreview Clone()
        {
            return (CharacterAppearancePreview)MemberwiseClone();
        }
    }

    public class CustomizeCharacterPresenter
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly PlayerService playerService;
        private readonly CustomizeCharacterView customizeCharacterView;

        private readonly EntityCatalogSO entityCatalog;

        private EntityDirection direction = EntityDirection.DOWN;
        private CharacterAppearancePreview preview;
        private CharacterAppearancePreview original;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public CustomizeCharacterPresenter(
            UIService uiService,
            PlayerService playerService,
            CustomizeCharacterView customizeCharacterView,

            EntityCatalogSO entityCatalog)
        {
            this.uiService = uiService;
            this.playerService = playerService;
            this.customizeCharacterView = customizeCharacterView;

            this.entityCatalog = entityCatalog;

            Bind();

            customizeCharacterView.SetSkinValues(BuildScrollValues(entityCatalog));
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            uiService.UIState.OnGlobalInteractableChanged -= customizeCharacterView.SetInteractable;

            // Inbound
            customizeCharacterView.OnFinishClicked -= OnFinishClicked;
            customizeCharacterView.OnViewShown -= OnViewShown;
            customizeCharacterView.OnSkinToLeftClicked -= OnSkinToLeftClicked;
            customizeCharacterView.OnSkinToRightClicked -= OnSkinToRightClicked;

            customizeCharacterView.OnSkinChanged -= OnSkinChanged;
            customizeCharacterView.OnSkinColorChanged -= OnSkinColorChanged;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(CustomizeCharacterPresenter));

            // Outbound
            uiService.UIState.OnGlobalInteractableChanged += customizeCharacterView.SetInteractable;

            // Inbound
            customizeCharacterView.OnFinishClicked += OnFinishClicked;
            customizeCharacterView.OnViewShown += OnViewShown;
            customizeCharacterView.OnSkinToLeftClicked += OnSkinToLeftClicked;
            customizeCharacterView.OnSkinToRightClicked += OnSkinToRightClicked;

            customizeCharacterView.OnSkinChanged += OnSkinChanged;
            customizeCharacterView.OnSkinColorChanged += OnSkinColorChanged;
        }

        private void OnFinishClicked()
        {
            AsyncHelper.Run(uiService, async () =>
            {
                await playerService.UpdateAppearanceAsync(preview.SkinID, preview.SkinColor);
                uiService.ShowToast(ToastType.Information, "Change character successful!");
            });
        }

        private void OnSkinToLeftClicked()
        {
            RotateDirection(-1);
        }

        private void OnSkinToRightClicked()
        {
            RotateDirection(+1);
        }

        private void RotateDirection(int delta)
        {
            int count = 4;

            int value = ((int)direction + delta) % count;
            if (value < 0) value += count;

            direction = (EntityDirection)value;

            RefreshPreview();
        }

        private void OnSkinChanged(
            string id)
        {
            if (preview == null) return;
            preview.SkinID = id;
            RefreshPreview();
        }

        private void OnSkinColorChanged(
            Color color)
        {
            if (preview == null) return;
            preview.SkinColor = color;
            RefreshPreview();
        }

        private void OnViewShown()
        {
            var appearance = playerService.PlayerState.Runtime.Components
                .OfType<AppearanceInstanceDTO>()
                .FirstOrDefault();

            original = FromAppearance(appearance);
            preview = original.Clone();

            customizeCharacterView.ApplyCurrentSelection(
                appearance.SkinID,
                ColorHelper.ToColor(appearance.SkinColor));

            RefreshPreview();
        }

        private List<ScrollValue> BuildScrollValues(EntityCatalogSO catalog)
        {
            var list = new List<ScrollValue>();

            foreach (var part in catalog.GetAll())
            {
                list.Add(new ScrollValue
                {
                    ID = part.id,
                    Name = part.id,
                });
            }

            return list;
        }

        private CharacterAppearancePreview FromAppearance(
            AppearanceInstanceDTO appearance)
        {
            return new CharacterAppearancePreview
            {
                SkinID = appearance.SkinID,
                SkinColor = ColorHelper.ToColor(appearance.SkinColor)
            };
        }

        private void RefreshPreview()
        {
            if (preview == null)
                return;

            if (entityCatalog.TryGet(preview.SkinID, out var entity))
            {
                customizeCharacterView.SetSkinPreview(
                    entity,
                    preview.SkinColor,
                    direction);
            }
        }
        #endregion
    }
}
