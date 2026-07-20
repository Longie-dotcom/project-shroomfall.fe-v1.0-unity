using Assets.Network.Interface.Base;
using Contract.DTO.Feature.Game.Response;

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
