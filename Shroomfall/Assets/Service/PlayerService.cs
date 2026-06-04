using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Common;
using Contract.DTO.Game;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Service
{
    public class PlayerService : IService
    {
        #region Attributes
        private readonly PlayerState playerState;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public IPlayerNetworkCommand PlayerNetworkCommand { get; private set; }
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
            PlayerNetworkCommand = command;
        }

        public void UnloadPlayerData()
        {
            playerState.UnloadPlayerData();
        }

        public async Task MoveAsync(
            float x, 
            float y)
        {
            var dto = new MoveDTO
            {
                X = x,
                Y = y
            };

            await PlayerNetworkCommand.Move(dto);
        }

        public async Task UpdateAppearance(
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

            await PlayerNetworkCommand.UpdateAppearance(dto);
        }
        #endregion
    }
}
