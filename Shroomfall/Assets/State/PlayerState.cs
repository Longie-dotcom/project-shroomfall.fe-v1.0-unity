using Assets.State.Interface;
using Contract.DTO.Feature.Game.Response;
using Contract.DTO.Runtime.EntityDomain;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.DTO.Runtime.MetaDomain;
using Contract.Enum.MetaDomain.Item;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.State
{
    public class PlayerState : IPlayerState
    {
        #region Attributes
        #endregion

        #region Properties
        public bool HasJoined { get { return Runtime != null; } }
        public string SelectedInventoryItemID { get; set; }

        public EntityInstanceDTO Runtime { get; private set; }

        public event Action<CharacteristicInstanceDTO> OnCharacteristicSync;
        public event Action OnInventoryChanged;
        public event Action<ItemInventorySyncEvent, ItemInstanceDTO> OnInventoryItemUpdated;
        #endregion

        #region Methods
        public void LoadPlayerData(
            EntityInstanceDTO runtime)
        {
            Runtime = runtime;
            OnInventoryChanged?.Invoke();
        }

        public void UnloadPlayerData()
        {
            Runtime = null;
        }

        public void SyncCharacteristic(
            CharacteristicInstanceDTO dto)
        {
            if (Runtime == null || dto == null)
                return;

            var existingComp = Runtime.Components
                .OfType<CharacteristicInstanceDTO>()
                .FirstOrDefault();

            if (existingComp != null)
            {
                // Update properties directly
                existingComp.Cores = dto.Cores ?? new List<AttributeValueInstanceDTO>();
                existingComp.Vitals = dto.Vitals ?? new List<AttributeValueInstanceDTO>();
                existingComp.CurrentLevel = dto.CurrentLevel;
            }
            else
            {
                Runtime.Components.Add(dto);
            }

            OnCharacteristicSync?.Invoke(dto);
        }

        public void UpdateInventoryItem(
            InventoryItemChangedDTO dto)
        {
            if (Runtime == null || dto?.Item == null)
                return;

            var inventory = Runtime.Components.OfType<InventoryInstanceDTO>().FirstOrDefault();
            if (inventory == null)
                return;

            ItemInstanceDTO affectedItem = null;
            switch (dto.EventType)
            {
                case ItemInventorySyncEvent.Added:
                    if (!inventory.Items.Any(i => i != null && i.ID == dto.Item.ID))
                    {
                        inventory.Items.Add(dto.Item);
                    }
                    affectedItem = dto.Item;
                    break;

                case ItemInventorySyncEvent.Updated:
                    var existingItem = inventory.Items.FirstOrDefault(i => i != null && i.ID == dto.Item.ID);
                    if (existingItem == null)
                        return;

                    existingItem.DefinitionID = dto.Item.DefinitionID;
                    existingItem.Amount = dto.Item.Amount;
                    existingItem.Quality = dto.Item.Quality;
                    existingItem.Durability = dto.Item.Durability;
                    existingItem.EquippedSlot = dto.Item.EquippedSlot;

                    affectedItem = existingItem;
                    break;

                case ItemInventorySyncEvent.Removed:
                    inventory.Items.RemoveAll(i => i != null && i.ID == dto.Item.ID);
                    affectedItem = dto.Item;
                    break;
            }

            if (affectedItem != null)
                OnInventoryItemUpdated?.Invoke(dto.EventType, affectedItem);
        }

        public void ClearInventory()
        {
            if (Runtime == null)
                return;

            var inventory = Runtime.Components?.OfType<InventoryInstanceDTO>().FirstOrDefault();
            if (inventory?.Items == null || inventory.Items.Count == 0)
                return;

            inventory.Items.Clear();

            SelectedInventoryItemID = null;

            OnInventoryChanged?.Invoke();
        }
        #endregion
    }
}
