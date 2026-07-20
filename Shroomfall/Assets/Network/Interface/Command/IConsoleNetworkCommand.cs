using Contract.DTO.Feature.Game.Command;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface IConsoleNetworkCommand
    {
        Task Chat(
            ChatDTO dto);
    }
}
