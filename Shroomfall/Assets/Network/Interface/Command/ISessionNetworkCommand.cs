using Contract.DTO.Feature.Connection.Response;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface ISessionNetworkCommand
    {
        Task<ExistedSessionDTO> FetchSessions();
        Task<ExistedSessionEntryDTO> CreateSession(
            string roomDefinitionId);
        Task<SaveGameDTO> LoadSession(
            string playerInstanceId);
    }
}