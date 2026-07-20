using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Feature.Connection.Response;
using Contract.DTO.Feature.Game.Command;
using Contract.DTO.Runtime.EntityDomain;
using Contract.DTO.Runtime.WorldDomain;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Service
{
    public class PlayerService : IService
    {
        #region Attributes
        private readonly PlayerState playerState;

        private IPlayerNetworkCommand playerNetworkCommand;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public IPlayerState PlayerState { get { return playerState; } }
        #endregion

        public PlayerService()
        {
            playerState = new PlayerState();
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

        public void BindNetworkCommand(
            IPlayerNetworkCommand command)
        {
            playerNetworkCommand = command;
        }

        public void LoadPlayerData(
            EntityInstanceDTO runtime)
        {
            playerState.LoadPlayerData(runtime);
        }

        public void UnloadPlayerData()
        {
            playerState.UnloadPlayerData();
        }

        #region Senders
        public async Task MoveAsync(
            Vector2 direction)
        {
            var dto = new MoveDTO
            {
                X = direction.x,
                Y = direction.y
            };

            await playerNetworkCommand.Move(dto);
        }

        public async Task UpdateAppearanceAsync(
            string skinId,
            Color skinColor)
        {
            var dto = new UpdatePlayerAppearanceDTO
            {
                SkinID = skinId,
                SkinColor = ColorHelper.ToHSV(skinColor),
            };

            await playerNetworkCommand.UpdateAppearance(dto);
        }

        public async Task UseItem(
            Vector2 targetDirection)
        {
            var itemInstanceId =
                playerState.SelectedInventoryItemID;

            if (string.IsNullOrEmpty(itemInstanceId))
            {
                GameLogger.Warning(
                    Channel.Service,
                    "[UseItem] No item selected.");

                return;
            }

            var dto = new UseItemDTO
            {
                ItemInstanceID = itemInstanceId,
                TargetPositionX = targetDirection.x,
                TargetPositionY = targetDirection.y
            };

            await playerNetworkCommand.UseItem(dto);
        }

        public async Task<SaveGameDTO> BackHomeAsync()
        {
            return await playerNetworkCommand.BackHome();
        }

        public async Task<SaveGameDTO> EnterHubAsync(
            string hubRoomSpatialId)
        {
            return await playerNetworkCommand.EnterHub(hubRoomSpatialId);
        }
        #endregion

        #region Receivers
        #endregion
        #endregion
    }
}
