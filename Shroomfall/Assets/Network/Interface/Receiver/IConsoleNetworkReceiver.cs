using Assets.Network.Interface.Base;
using Contract.DTO.Game;

namespace Assets.Network.Interface.Receiver
{
    public interface IConsoleNetworkReceiver : INetworkBase
    {
        void OnPlayerChatted(
            MessageChattedDTO dto);
        void OnPlayerEntityChatted(
            MessageChattedDTO dto);
    }
}
