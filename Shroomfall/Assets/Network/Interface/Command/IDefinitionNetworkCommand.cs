using Contract.DTO.Feature.Design.Response;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface IDefinitionNetworkCommand
    {
        #nullable enable
        Task<DefinitionSnapshotDTO?> Refresh(
            long version);
    }
}
