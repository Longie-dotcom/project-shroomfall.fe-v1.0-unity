using Contract.DTO.Connection;
using Contract.DTO.Game;
using Contract.DTO.Runtime;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface IPlayerNetworkCommand
    {
        Task Move(
            MoveDTO dto);
        Task UpdateAppearance(
            UpdatePlayerAppearanceDTO dto);
        Task<RoomSnapshotDTO> TouchEntity(
            string entityInstanceId);
    }
}
