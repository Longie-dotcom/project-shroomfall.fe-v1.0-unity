using Contract.DTO.Design;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface IDefinitionNetworkCommand
    {
        #nullable enable
        Task<DefinitionSnapshotDTO?> Refresh(
            long version);
        Task<ExistLocalesDTO> FetchLocales();
    }
}
