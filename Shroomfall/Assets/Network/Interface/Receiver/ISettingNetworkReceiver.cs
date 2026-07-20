using Assets.Network.Interface.Base;
using Contract.DTO.Runtime.WorldDomain;

namespace Assets.Network.Interface.Receiver
{
    public interface ISettingNetworkReceiver : INetworkBase
    {
        void OnRoomSnapshotUpdated(
            RoomSpatialDTO dto);
    }
}
