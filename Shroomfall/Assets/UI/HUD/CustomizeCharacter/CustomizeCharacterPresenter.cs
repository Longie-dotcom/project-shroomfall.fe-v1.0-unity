using Assets.Data.Enum;
using Assets.Service;
using Assets.UI.Enum;
using Assets.Utility;
using Contract.DTO.Runtime;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.UI.HUD.CustomizeCharacter
{
    public class CharacterAppearancePreview
    {
        public string HairID;
        public string EyesID;
        public string ShirtID;
        public string PantID;
        public string SkinID;

        public Color HairColor;
        public Color PantColor;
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
        private readonly GameService gameService;
        private readonly PlayerService playerService;
        private readonly CustomizeCharacterView customizeCharacterView;

        private readonly EntityPartCatalog hairCatalog;
        private readonly EntityPartCatalog eyesCatalog;
        private readonly EntityPartCatalog shirtCatalog;
        private readonly EntityPartCatalog pantCatalog;
        private readonly EntityPartCatalog skinCatalog;

        private EntityDirection direction = EntityDirection.DOWN;
        private CharacterAppearancePreview preview;
        private CharacterAppearancePreview original;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public CustomizeCharacterPresenter(
            UIService uiService,
            GameService gameService,
            PlayerService playerService,
            CustomizeCharacterView customizeCharacterView,

            EntityPartCatalog hairCatalog,
            EntityPartCatalog eyesCatalog,
            EntityPartCatalog shirtCatalog,
            EntityPartCatalog pantCatalog,
            EntityPartCatalog skinCatalog)
        {
            this.uiService = uiService;
            this.gameService = gameService;
            this.playerService = playerService;
            this.customizeCharacterView = customizeCharacterView;

            this.hairCatalog = hairCatalog;
            this.eyesCatalog = eyesCatalog;
            this.shirtCatalog = shirtCatalog;
            this.pantCatalog = pantCatalog;
            this.skinCatalog = skinCatalog;

            Bind();

            customizeCharacterView.SetHairValues(BuildScrollValues(hairCatalog));
            customizeCharacterView.SetEyesValues(BuildScrollValues(eyesCatalog));
            customizeCharacterView.SetShirtValues(BuildScrollValues(shirtCatalog));
            customizeCharacterView.SetPantValues(BuildScrollValues(pantCatalog));
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Inbound
            customizeCharacterView.OnFinishClicked -= OnFinishClicked;
            customizeCharacterView.OnViewShown -= OnViewShown;
            customizeCharacterView.OnSkinToLeftClicked -= OnSkinToLeftClicked;
            customizeCharacterView.OnSkinToRightClicked -= OnSkinToRightClicked;

            customizeCharacterView.OnHairChanged -= OnHairChanged;
            customizeCharacterView.OnEyesChanged -= OnEyesChanged;
            customizeCharacterView.OnShirtChanged -= OnShirtChanged;
            customizeCharacterView.OnPantChanged -= OnPantChanged;

            customizeCharacterView.OnHairColorChanged -= OnHairColorChanged;
            customizeCharacterView.OnPantColorChanged -= OnPantColorChanged;
            customizeCharacterView.OnSkinColorChanged -= OnSkinColorChanged;

            // Outbound
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(CustomizeCharacterPresenter));

            // Inbound
            customizeCharacterView.OnFinishClicked += OnFinishClicked;
            customizeCharacterView.OnViewShown += OnViewShown;
            customizeCharacterView.OnSkinToLeftClicked += OnSkinToLeftClicked;
            customizeCharacterView.OnSkinToRightClicked += OnSkinToRightClicked;

            customizeCharacterView.OnHairChanged += OnHairChanged;
            customizeCharacterView.OnEyesChanged += OnEyesChanged;
            customizeCharacterView.OnShirtChanged += OnShirtChanged;
            customizeCharacterView.OnPantChanged += OnPantChanged;

            customizeCharacterView.OnHairColorChanged += OnHairColorChanged;
            customizeCharacterView.OnPantColorChanged += OnPantColorChanged;
            customizeCharacterView.OnSkinColorChanged += OnSkinColorChanged;

            // Outbound
        }

        private void OnFinishClicked()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    // Request create appearance
                    await playerService.UpdateAppearance(
                        preview.SkinID,
                        preview.SkinColor,
                        preview.HairID,
                        preview.EyesID,
                        preview.ShirtID,
                        preview.PantID,
                        preview.HairColor,
                        preview.PantColor);

                    // Show success and return to previous view
                    uiService.ShowPopUp(
                        PopUpType.Information,
                        "Change character successful!"
                    );

                    gameService.PopPhase();
                }
                catch (Exception)
                {
                    uiService.ShowPopUp(
                        PopUpType.Error,
                        "Unexpected error. Please try again."
                    );
                }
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

        private void OnHairChanged(string id)
        {
            if (preview == null) return;
            preview.HairID = id;
            RefreshPreview();
        }

        private void OnEyesChanged(string id)
        {
            if (preview == null) return;
            preview.EyesID = id;
            RefreshPreview();
        }

        private void OnShirtChanged(string id)
        {
            if (preview == null) return;
            preview.ShirtID = id;
            RefreshPreview();
        }

        private void OnPantChanged(string id)
        {
            if (preview == null) return;
            preview.PantID = id;
            RefreshPreview();
        }

        private void OnHairColorChanged(Color color)
        {
            if (preview == null) return;
            preview.HairColor = color;
            RefreshPreview();
        }

        private void OnPantColorChanged(Color color)
        {
            if (preview == null) return;
            preview.PantColor = color;
            RefreshPreview();
        }

        private void OnSkinColorChanged(Color color)
        {
            if (preview == null) return;
            preview.SkinColor = color;
            RefreshPreview();
        }

        private void OnViewShown()
        {
            // Reload current player appearance
            var appearance = playerService.PlayerState.PlayerRuntime.PlayerAppearance;

            // Clone preview
            original = FromAppearance(appearance);
            preview = original.Clone();

            // Apply on the UI components
            customizeCharacterView.ApplyCurrentSelection(
                appearance.HairID,
                appearance.EyesID,
                appearance.ShirtID,
                appearance.PantID,

                ColorHelper.ToColor(appearance.HairColor),
                ColorHelper.ToColor(appearance.PantColor),
                ColorHelper.ToColor(appearance.SkinColor)
            );

            // Apply on preview
            RefreshPreview();
        }

        private List<ScrollValue> BuildScrollValues(EntityPartCatalog catalog)
        {
            var list = new List<ScrollValue>();

            foreach (var descriptor in catalog.GetDescriptors())
            {
                list.Add(new ScrollValue
                {
                    ID = descriptor.ID,
                    Name = descriptor.Name,
                });
            }

            return list;
        }

        private Sprite GetSprite(EntityPartCatalog catalog, string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                var descriptor = catalog.GetPartFrame(id);
                var sprite = descriptor != null ? descriptor
                    .Sprites[descriptor.FramesPerAction * (int)direction] : null;

                return sprite;
            }
            else
            {
                var descriptor = skinCatalog.GetDefault();
                var sprite = descriptor != null ? descriptor
                    .Sprites[descriptor.FramesPerAction * (int)direction] : null;

                return sprite;
            }
        }

        private CharacterAppearancePreview FromAppearance(
            PlayerAppearanceRuntimeDTO appearance)
        {
            return new CharacterAppearancePreview
            {
                HairID = appearance.HairID,
                EyesID = appearance.EyesID,
                ShirtID = appearance.ShirtID,
                PantID = appearance.PantID,
                SkinID = appearance.SkinID,

                HairColor = ColorHelper.ToColor(appearance.HairColor),
                PantColor = ColorHelper.ToColor(appearance.PantColor),
                SkinColor = ColorHelper.ToColor(appearance.SkinColor)
            };
        }

        private void RefreshPreview()
        {
            if (preview == null) return;

            customizeCharacterView.SetHairPreview(
                GetSprite(hairCatalog, preview.HairID), preview.HairColor);

            customizeCharacterView.SetEyesPreview(
                GetSprite(eyesCatalog, preview.EyesID));

            customizeCharacterView.SetShirtPreview(
                GetSprite(shirtCatalog, preview.ShirtID));

            customizeCharacterView.SetPantPreview(
                GetSprite(pantCatalog, preview.PantID), preview.PantColor);

            customizeCharacterView.SetSkinPreview(
                GetSprite(skinCatalog, preview.SkinID), preview.SkinColor);

            customizeCharacterView.SetFinishButtonEnabled(IsDirty());
        }

        private bool IsDirty()
        {
            if (preview == null || original == null)
                return false;

            return
                preview.HairID != original.HairID ||
                preview.EyesID != original.EyesID ||
                preview.ShirtID != original.ShirtID ||
                preview.PantID != original.PantID ||

                preview.HairColor != original.HairColor ||
                preview.PantColor != original.PantColor ||
                preview.SkinColor != original.SkinColor;
        }
        #endregion
    }
}
