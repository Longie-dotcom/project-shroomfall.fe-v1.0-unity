using Assets.Service;
using Assets.State;
using Assets.UI.Enum;
using Assets.Utility;
using Contract.DTO.Connection;
using Contract.Enum.EntityDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.UI.Screen.SessionRegistry
{
    public class SessionEntryViewModel
    {
        public string SessionId;
        public Sprite SkinSprite;
        public Color SkinColor;
        public Sprite HairSprite;
        public Color HairColor;
        public Sprite EyesSprite;
        public Sprite ShirtSprite;
        public Sprite PantSprite;
        public Color PantColor;
    }

    public class IconSelectViewModel
    {
        public string Id;
        public Sprite Icon;
        public string Name;
        public string Description;
    }

    public class SessionRegistryPresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly SessionService sessionService;
        private readonly GameService gameService;
        private readonly DefinitionService definitionService;
        private readonly SessionRegistryView sessionRegistryView;

        private readonly EntityPartCatalog skinCatalog;
        private readonly EntityPartCatalog hairCatalog;
        private readonly EntityPartCatalog eyesCatalog;
        private readonly EntityPartCatalog shirtCatalog;
        private readonly EntityPartCatalog pantCatalog;
        private readonly RoomIconCatalogSO roomIconCatalog;
        private readonly PlayerIconCatalogSO playerIconCatalog;

        private string selectedPlayerDefinitionId;
        private string selectedRoomDefinitionId;
        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public SessionRegistryPresenter(
            UIService uiService,
            SessionService sessionService,
            GameService gameService,
            DefinitionService definitionService,
            SessionRegistryView sessionRegistryView,
            EntityPartCatalog skinCatalog,
            EntityPartCatalog hairCatalog,
            EntityPartCatalog eyesCatalog,
            EntityPartCatalog shirtCatalog,
            EntityPartCatalog pantCatalog,
            RoomIconCatalogSO roomIconCatalog,
            PlayerIconCatalogSO playerIconCatalog)
        {
            this.uiService = uiService;
            this.sessionService = sessionService;
            this.gameService = gameService;
            this.definitionService = definitionService;
            this.sessionRegistryView = sessionRegistryView;

            this.skinCatalog = skinCatalog;
            this.hairCatalog = hairCatalog;
            this.eyesCatalog = eyesCatalog;
            this.shirtCatalog = shirtCatalog;
            this.pantCatalog = pantCatalog;
            this.roomIconCatalog = roomIconCatalog;
            this.playerIconCatalog = playerIconCatalog;
            
            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            uiService.UIState.OnUIStateChanged -= OnUIStateChanged;

            // Inbound
            sessionRegistryView.OnBackClicked -= OnBackClicked;
            sessionRegistryView.OnLoadSessionRequested -= OnLoadSessionRequested;
            sessionRegistryView.OnListViewShowned -= OnListViewShowned;
            sessionRegistryView.OnCreateSessionRequested -= OnCreateSessionRequested;
            sessionRegistryView.OnCreateViewShowned -= OnCreateViewShowned;
            sessionRegistryView.OnPlayerSelected -= OnPlayerSelected;
            sessionRegistryView.OnRoomSelected -= OnRoomSelected;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(SessionRegistryPresenter));

            // Outbound
            uiService.UIState.OnUIStateChanged += OnUIStateChanged;

            // Inbound
            sessionRegistryView.OnBackClicked += OnBackClicked;
            sessionRegistryView.OnLoadSessionRequested += OnLoadSessionRequested;
            sessionRegistryView.OnListViewShowned += OnListViewShowned;
            sessionRegistryView.OnCreateSessionRequested += OnCreateSessionRequested;
            sessionRegistryView.OnCreateViewShowned += OnCreateViewShowned;
            sessionRegistryView.OnPlayerSelected += OnPlayerSelected;
            sessionRegistryView.OnRoomSelected += OnRoomSelected;
        }

        private void OnLoadSessionRequested(
            string sessionId)
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    await sessionService.LoadSession(sessionId);
                }
                catch (Exception)
                {
                    uiService.ShowPopUp(
                        PopUpType.Error,
                        "Failed to load session."
                    );
                }
            });
        }

        private void OnCreateSessionRequested()
        {
            if (string.IsNullOrEmpty(selectedPlayerDefinitionId))
                return;

            if (string.IsNullOrEmpty(selectedRoomDefinitionId))
                return;

            AsyncHelper.Run(async () =>
            {
                try
                {
                    await sessionService.CreateSession(selectedPlayerDefinitionId, selectedRoomDefinitionId);
                }
                catch
                {
                    uiService.ShowPopUp(
                        PopUpType.Error, 
                        "Failed to create session.");
                }
            });
        }

        private void OnPlayerSelected(
            string v)
        {
            selectedPlayerDefinitionId = v;
        }

        private void OnRoomSelected(
            string v)
        {
            selectedRoomDefinitionId = v;
        }

        private void OnUIStateChanged(
            UIState state)
        {
            sessionRegistryView.SetVisible(state.ShowSessionRegistry);
        }

        private void OnBackClicked()
        {
            gameService.PopPhase();
        }

        private void OnListViewShowned()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    var session = await sessionService.FetchSessions();
                    var models = session.Sessions
                        .Select(MapToViewModel)
                        .ToList();

                    sessionRegistryView.RenderSessions(models);
                }
                catch
                {
                    uiService.ShowPopUp(PopUpType.Error, "Failed to load sessions.");
                }
            });
        }

        private void OnCreateViewShowned()
        {
            sessionRegistryView.RenderCreateIcons(BuildPlayerIcons(), BuildRoomIcons());
        }

        private SessionEntryViewModel MapToViewModel(
            ExistedSessionEntryDTO dto)
        {
            var a = dto.PlayerAppearance;

            var skin = skinCatalog.GetPartFrame(a.SkinID);
            var hair = hairCatalog.GetPartFrame(a.HairID);
            var eyes = eyesCatalog.GetPartFrame(a.EyesID);
            var shirt = shirtCatalog.GetPartFrame(a.ShirtID);
            var pant = pantCatalog.GetPartFrame(a.PantID);

            return new SessionEntryViewModel
            {
                SessionId = dto.PlayerInstanceID,

                SkinSprite = skin?.Sprites?[0],
                SkinColor = ColorHelper.ToColor(a.SkinColor),

                HairSprite = hair?.Sprites?[0],
                HairColor = ColorHelper.ToColor(a.HairColor),

                EyesSprite = eyes?.Sprites?[0],
                ShirtSprite = shirt?.Sprites?[0],

                PantSprite = pant?.Sprites?[0],
                PantColor = ColorHelper.ToColor(a.PantColor)
            };
        }

        private List<IconSelectViewModel> BuildRoomIcons()
        {
            var result = new List<IconSelectViewModel>();

            foreach (var room in definitionService.DefinitionState.Snapshot.Rooms)
            {
                roomIconCatalog.TryGet(room.ID, out var iconAsset);

                result.Add(new IconSelectViewModel
                {
                    Id = room.ID,
                    Icon = iconAsset?.icon,
                    Name = definitionService.GetLocalizedText(room.LocalizedText.NameKey),
                    Description = definitionService.GetLocalizedText(room.LocalizedText.DescriptionKey)
                });
            }

            return result;
        }

        private List<IconSelectViewModel> BuildPlayerIcons()
        {
            var result = new List<IconSelectViewModel>();

            foreach (var entity in definitionService.DefinitionState.Snapshot.Entities)
            {
                if (entity.Type != EntityType.Player) continue;

                playerIconCatalog.TryGet(entity.ID, out var iconAsset);

                result.Add(new IconSelectViewModel
                {
                    Id = entity.ID,
                    Icon = iconAsset?.icon,
                    Name = definitionService.GetLocalizedText(entity.LocalizedText.NameKey),
                    Description = definitionService.GetLocalizedText(entity.LocalizedText.DescriptionKey)
                });
            }

            return result;
        }
        #endregion
    }
}