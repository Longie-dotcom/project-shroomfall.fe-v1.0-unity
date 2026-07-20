using Assets.Service;
using Assets.State;
using Assets.UI.Enum;
using Assets.Utility;
using Contract.DTO.Feature.Connection.Response;
using Contract.Enum.WorldDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.UI.Screen.SessionRegistry
{
    public class SessionEntryModel
    {
        public string SessionId;
        public EntityAsset Entity;
        public Color SkinColor;
    }

    public class SessionRegistryPresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly SessionService sessionService;
        private readonly GameService gameService;
        private readonly DefinitionService definitionService;
        private readonly SessionRegistryView sessionRegistryView;

        private readonly EntityCatalogSO entityCatalog;
        private readonly RoomCatalogSO roomCatalog;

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

            EntityCatalogSO entityCatalog,
            RoomCatalogSO roomCatalog)
        {
            this.uiService = uiService;
            this.sessionService = sessionService;
            this.gameService = gameService;
            this.definitionService = definitionService;
            this.sessionRegistryView = sessionRegistryView;

            this.entityCatalog = entityCatalog;
            this.roomCatalog = roomCatalog;

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            uiService.UIState.OnUIStateChanged -= OnUIStateChanged;
            uiService.UIState.OnGlobalInteractableChanged -= sessionRegistryView.SetInteractable;

            // Inbound
            sessionRegistryView.OnBackClicked -= OnBackClicked;
            sessionRegistryView.OnLoadSessionRequested -= OnLoadSessionRequested;
            sessionRegistryView.OnListViewShowned -= OnListViewShowned;
            sessionRegistryView.OnCreateSessionRequested -= OnCreateSessionRequested;
            sessionRegistryView.OnCreateViewShowned -= OnCreateViewShowned;
            sessionRegistryView.OnRoomSelected -= OnRoomSelected;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(SessionRegistryPresenter));

            // Outbound
            uiService.UIState.OnUIStateChanged += OnUIStateChanged;
            uiService.UIState.OnGlobalInteractableChanged += sessionRegistryView.SetInteractable;

            // Inbound
            sessionRegistryView.OnBackClicked += OnBackClicked;
            sessionRegistryView.OnLoadSessionRequested += OnLoadSessionRequested;
            sessionRegistryView.OnListViewShowned += OnListViewShowned;
            sessionRegistryView.OnCreateSessionRequested += OnCreateSessionRequested;
            sessionRegistryView.OnCreateViewShowned += OnCreateViewShowned;
            sessionRegistryView.OnRoomSelected += OnRoomSelected;
        }

        private void OnUIStateChanged(
            UIState state)
        {
            sessionRegistryView.SetVisible(state.ShowSessionRegistry);
        }

        private void OnBackClicked()
        {
            gameService.BackToMenu();
        }

        private void OnLoadSessionRequested(
            string sessionId)
        {
            AsyncHelper.Run(uiService, async () =>
            {
                await gameService.LoadSessionAndWorld(sessionId);
            });
        }

        private void OnListViewShowned()
        {
            AsyncHelper.Run(uiService, async () =>
            {
                var session = await sessionService.FetchSessions();
                var models = session.Sessions.Select(MapToViewModel).ToList();
                sessionRegistryView.RenderSessions(models);
            });
        }

        private void OnCreateSessionRequested()
        {
            if (string.IsNullOrEmpty(selectedRoomDefinitionId))
                return;

            AsyncHelper.Run(uiService, async () =>
            {
                GameLogger.Info(
                    Channel.Service,
                    $"[{nameof(SessionRegistryPresenter)}] Creating session for room '{selectedRoomDefinitionId}'...");

                await sessionService.CreateSession(selectedRoomDefinitionId);

                GameLogger.Info(
                    Channel.Service,
                    $"[{nameof(SessionRegistryPresenter)}] Session created successfully for room '{selectedRoomDefinitionId}'.");

                uiService.ShowToast(
                    ToastType.Information,
                    "Session created successfully!");
            });
        }

        private void OnCreateViewShowned()
        {
            selectedRoomDefinitionId = null;
            sessionRegistryView.RenderCreateIcons(BuildRoomIcons());
        }

        private void OnRoomSelected(
            string id, 
            bool isSelected)
        {
            if (isSelected)
                selectedRoomDefinitionId = id;
            else if (selectedRoomDefinitionId == id)
                selectedRoomDefinitionId = null; 
        }

        private SessionEntryModel MapToViewModel(
            ExistedSessionEntryDTO dto)
        {
            var entry = new SessionEntryModel
            {
                SessionId = dto.PlayerInstanceID,
                SkinColor = ColorHelper.ToColor(dto.PlayerAppearance.SkinColor),
            };

            if (entityCatalog.TryGet(dto.PlayerAppearance.SkinID, out var entityAsset))
            {
                entry.Entity = entityAsset;
            }

            return entry;
        }

        private List<IconSelectModel> BuildRoomIcons()
        {
            var result = new List<IconSelectModel>();

            foreach (var room in definitionService.DefinitionState.Snapshot.Rooms)
            {
                if (room.Type != RoomType.PersonalSpace) continue;

                if(roomCatalog.TryGet(room.Id, out var iconAsset))
                {
                    result.Add(new IconSelectModel
                    {
                        Id = room.Id,
                        Icon = iconAsset?.icon,
                        Name = definitionService.GetLocalizedText(room.Presentation.LocalizedText.NameKey),
                        Description = definitionService.GetLocalizedText(room.Presentation.LocalizedText.DescriptionKey)
                    });
                }
            }

            return result;
        }
        #endregion
    }
}