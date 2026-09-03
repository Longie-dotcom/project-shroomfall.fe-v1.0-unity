using Contract.DTO.Feature.Identity.Response;
using System;
using System.Threading.Tasks;

namespace Assets.Network.Interface.Command
{
    public interface IAuthNetworkCommand
    {
        Task<TokenDTO> Login(
            string email, 
            string password);
        Task<TokenDTO> Register(
            string email,
            string password,
            string fullName);
        Task<TokenDTO> SteamAuth();
        Task<TokenDTO> RefreshToken(
            string refreshToken);
        Task UpdateProfile(
            string name,
            DateTime dob);
    }
}
