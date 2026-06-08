using System;
using Assets.Service;

namespace Assets.UI.HUD.Inventory
{
    public class InventoryItemViewModel
    {
        public ItemAsset Item { get; }
        public int Quantity { get; }

        public InventoryItemViewModel(ItemAsset item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }
    }

    public class InventoryPresenter : IDisposable
    {
        #region Attributes
        private readonly PlayerService playerService;
        private readonly InventoryView inventoryView;

        private readonly ItemCatalogSO itemCatalog;
        private int[] slotOrder;
        private bool disposed;
        #endregion

        public InventoryPresenter(
            PlayerService playerService,
            InventoryView inventoryView,
            ItemCatalogSO itemCatalog)
        {
            this.playerService = playerService;
            this.inventoryView = inventoryView;
            this.itemCatalog = itemCatalog;

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Inbound
            inventoryView.UnsubscribeToDrop(OnItemDropped);
            inventoryView.OnSelectedItemChanged -= OnSelectedItemChanged;

            // Outbound
            playerService.PlayerState.OnInventoryChanged -= RefreshView;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(InventoryPresenter));

            // Inbound
            inventoryView.SubscribeToDrop(OnItemDropped);
            inventoryView.OnSelectedItemChanged += OnSelectedItemChanged;

            // Outbound
            playerService.PlayerState.OnInventoryChanged += RefreshView;
        }

        private void OnItemDropped(
            int fromIndex,
            int toIndex)
        {
            if (fromIndex == toIndex)
                return;

            (slotOrder[fromIndex], slotOrder[toIndex]) =
            (
                slotOrder[toIndex],
                slotOrder[fromIndex]
            );

            RefreshView();
        }

        private void OnSelectedItemChanged(int visualIndex)
        {
            var items = playerService.PlayerState.Runtime.Inventory.Items;

            int runtimeIndex = slotOrder[visualIndex];

            var item = items[runtimeIndex];

            playerService.PlayerState.SelectedInventoryItemID = item.ID;
        }

        private void RefreshView()
        {
            var items = playerService.PlayerState.Runtime.Inventory.Items;

            if (slotOrder == null || slotOrder.Length != items.Count)
            {
                slotOrder = new int[items.Count];

                for (int i = 0; i < items.Count; i++)
                    slotOrder[i] = i;
            }

            var displayItems = new InventoryItemViewModel[items.Count];

            for (int visualIndex = 0; visualIndex < items.Count; visualIndex++)
            {
                // Retrive UI item and runtime data item
                int runtimeIndex = slotOrder[visualIndex];
                var runtimeItem = items[runtimeIndex];

                if (runtimeItem == null) continue;
                if (!itemCatalog.TryGet(runtimeItem.DefinitionID, out var itemAsset)) continue;

                displayItems[visualIndex] = new InventoryItemViewModel(itemAsset, runtimeItem.Count);
            }

            inventoryView.Bind(displayItems);
        }
        #endregion
    }
}