using System;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface ISettingNetworkCommand
    {
        Task UpdateProfile(
            string name,
            string gender,
            DateTime? dob);
        Task UpdatePreferredLocale(
            string preferredLocale);
    }
}