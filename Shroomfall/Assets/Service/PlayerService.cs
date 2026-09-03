using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Feature.Connection.Response;
using Contract.DTO.Feature.Game.Command;
using Contract.DTO.Feature.Game.Response;
using Contract.DTO.Runtime.EntityDomain;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.Enum.MetaDomain.Item;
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
            var itemInstanceId = playerState.SelectedInventoryItemID;

            if (string.IsNullOrEmpty(itemInstanceId))
                return;

            var dto = new UseItemDTO
            {
                ItemInstanceID = itemInstanceId,
                ItemUsageAction = ItemUsageAction.Use,
                UnequippedSlot = null,
                TargetPositionX = targetDirection.x,
                TargetPositionY = targetDirection.y
            };

            await playerNetworkCommand.UseItem(dto);
        }

        public async Task UseEquipmentItem(
            string itemInstanceId,
            EquipmentSlot? unequippedSlot)
        {
            if (string.IsNullOrEmpty(itemInstanceId))
                return;

            var dto = new UseItemDTO
            {
                ItemInstanceID = itemInstanceId,
                ItemUsageAction = unequippedSlot != null ? ItemUsageAction.Unequip : ItemUsageAction.Use,
                UnequippedSlot = unequippedSlot,
                TargetPositionX = 0f,
                TargetPositionY = 0f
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

        public async Task<CombatRunDTO> EnterCombatAsync(
            string combatRunDefinitionId)
        {
            var dto = new CreateCombatRunDTO() { CombatDefinitionID = combatRunDefinitionId };
            
            return await playerNetworkCommand.EnterCombat(dto);
        }
        #endregion

        #region Receivers
        public void OnPlayerCharacteristicSync(
            CharacteristicInstanceDTO dto)
        {
            playerState.SyncCharacteristic(dto);
        }

        public void OnInventoryItemChanged(
            InventoryItemChangedDTO dto)
        {
            playerState.UpdateInventoryItem(dto);
        }

        public void OnInventoryCleared()
        {
            playerState.ClearInventory();
        }
        #endregion
        #endregion
    }
}
