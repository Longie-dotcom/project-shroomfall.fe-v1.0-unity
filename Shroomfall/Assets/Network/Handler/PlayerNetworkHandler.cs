using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Assets.Utility;
using Contract;
using Contract.DTO.Feature.Connection.Response;
using Contract.DTO.Feature.Game.Command;
using Contract.DTO.Feature.Game.Response;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.DTO.Runtime.WorldDomain;
using System.Threading.Tasks;

namespace Assets.Network.Handler
{
    public class PlayerNetworkHandler :
        IPlayerNetworkReceiver,
        IPlayerNetworkCommand
    {
        #region Attributes
        private PlayerService playerService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        #region Methods
        public void BindService(
            PlayerService service,
            NetworkService network)
        {
            playerService = service;
            sender.BindNetwork(network);
        }

        public Task Move(
            MoveDTO dto)
        {
            return sender.Send(
                NetworkMethod.Move, dto);
        }

        public Task UpdateAppearance(
            UpdatePlayerAppearanceDTO dto)
        {
            return HttpCaller.PutAsync<UpdatePlayerAppearanceDTO, VoidResponse>(
                $"{Configuration.GAME_CONTROLLER}appearance",
                dto
            );
        }

        public Task<SaveGameDTO> BackHome()
        {
            return HttpCaller.PostAsync<object, SaveGameDTO>(
                $"{Configuration.GAME_CONTROLLER}back-home",
                new { }
            );
        }

        public Task<SaveGameDTO> EnterHub(
            string hubRoomSpatialId)
        {
            return HttpCaller.PostAsync<object, SaveGameDTO>(
                $"{Configuration.GAME_CONTROLLER}enter-hub/{hubRoomSpatialId}",
                new { }
            );
        }

        public Task<CombatRunDTO> EnterCombat(
            CreateCombatRunDTO dto)
        {
            return HttpCaller.PostAsync<CreateCombatRunDTO, CombatRunDTO>(
                $"{Configuration.GAME_CONTROLLER}combat-run",
                dto
            );
        }

        public Task UseItem(
            UseItemDTO dto)
        {
            return HttpCaller.PostAsync<UseItemDTO, VoidResponse>(
                $"{Configuration.GAME_CONTROLLER}use-item",
                dto
            );
        }

        public void OnPlayerCharacteristicSync(
            CharacteristicInstanceDTO dto)
        {
            playerService.OnPlayerCharacteristicSync(dto);
        }

        public void OnInventoryItemChanged(
            InventoryItemChangedDTO dto)
        {
            playerService.OnInventoryItemChanged(dto);
        }

        public void OnInventoryCleared()
        {
            playerService.OnInventoryCleared();
        }
        #endregion
    }
}
