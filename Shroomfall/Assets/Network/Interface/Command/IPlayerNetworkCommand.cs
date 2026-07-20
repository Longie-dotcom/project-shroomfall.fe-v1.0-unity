using Contract.DTO.Feature.Connection.Response;
using Contract.DTO.Feature.Game.Command;
using Contract.DTO.Runtime.WorldDomain;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface IPlayerNetworkCommand
    {
        Task Move(
            MoveDTO dto);
        Task UpdateAppearance(
            UpdatePlayerAppearanceDTO dto);
        Task UseItem(
            UseItemDTO dto);
        Task<SaveGameDTO> BackHome();
        Task<SaveGameDTO> EnterHub(
            string hubRoomSpatialId);
    }
}
