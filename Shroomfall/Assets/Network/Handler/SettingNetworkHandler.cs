using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Assets.Utility;
using Contract.DTO.Identity;
using System;
using System.Threading.Tasks;

namespace Assets.Network.Handler
{
    public class SettingNetworkHandler :
        ISettingNetworkReceiver,
        ISettingNetworkCommand
    {
        #region Attributes
        private SettingService sessionService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        #region Methods
        public void BindService(
            SettingService service,
            NetworkService network)
        {
            sessionService = service;
            sender.BindNetwork(network);
        }

        public async Task UpdateProfile(
            string name,
            string gender,
            DateTime? dob)
        {
            var dto = new UpdateProfileDTO
            {
                Name = name,
                Gender = gender,
                Dob = dob
            };

            await HttpCaller.PutAsync<UpdateProfileDTO, VoidResponse>(
                $"{Configuration.IDENTITY_CONTROLLER}profile",
                dto
            );
        }

        public async Task UpdatePreferredLocale(
            string preferredLocale)
        {
            await HttpCaller.PutAsync<object, VoidResponse>(
                $"{Configuration.IDENTITY_CONTROLLER}preferred-locale/{preferredLocale}",
                new { }
            );
        }
        #endregion
    }
}