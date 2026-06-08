using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Game;
using Contract.DTO.Runtime;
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

        public void SetPlayerEntityID(
            string playerInstanceId)
        {
            playerState.SetPlayerEntityID(playerInstanceId);
        }

        public void LoadPlayerData(
            PlayerRuntimeDTO runtime)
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
            Color skinColor,
            string hairId,
            string eyeId,
            string shirtId,
            string pantId,
            Color hairColor,
            Color pantColor)
        {
            var dto = new UpdatePlayerAppearanceDTO
            {
                SkinID = skinId,
                SkinColor = ColorHelper.ToHSV(skinColor),
                HairID = hairId,
                EyesID = eyeId,
                ShirtID = shirtId,
                PantID = pantId,
                HairColor = ColorHelper.ToHSV(hairColor),
                PantColor = ColorHelper.ToHSV(pantColor),
            };

            await playerNetworkCommand.UpdateAppearance(dto);
        }

        public async Task LogoutAsync()
        {

        }
        #endregion

        #region Receivers
        #endregion
        #endregion
    }
}
