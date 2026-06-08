using Contract.DTO.Connection;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface ISessionNetworkCommand
    {
        Task<ExistedSessionDTO> FetchSessions();
        Task<ExistedSessionEntryDTO> CreateSession(
            string playerDefinitionId,
            string roomDefinitionId);
        Task<SaveGameDTO> LoadSession(
            string playerInstanceId);
    }
}