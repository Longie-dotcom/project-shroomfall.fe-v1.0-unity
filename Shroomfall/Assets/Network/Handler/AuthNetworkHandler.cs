using System;
using System.Threading.Tasks;
using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Assets.Utility;
using Contract.DTO.Feature.Identity.Command;
using Contract.DTO.Feature.Identity.Response;
using UnityEngine.Analytics;

namespace Assets.Network.Handler
{
    public class AuthNetworkHandler :
        IAuthNetworkReceiver,
        IAuthNetworkCommand
    {
        #region Attributes
        private AuthService authService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        #region Methods
        public void BindService(
            AuthService service,
            NetworkService network)
        {
            authService = service;
            sender.BindNetwork(network);
        }

        public async Task<TokenDTO> Login(
            string email,
            string password)
        {
            var dto = new LoginDTO
            {
                Email = email,
                Password = password
            };

            var result = await HttpCaller.PostAsync<LoginDTO, TokenDTO>(
                $"{Configuration.IDENTITY_CONTROLLER}login",
                dto
            );

            ValidateToken(result);

            return result;
        }

        public async Task<TokenDTO> Register(
            string email,
            string password,
            string fullName)
        {
            var dto = new RegisterDTO
            {
                Email = email,
                Password = password,
                Name = fullName,
            };

            var result = await HttpCaller.PostAsync<RegisterDTO, TokenDTO>(
                $"{Configuration.IDENTITY_CONTROLLER}register",
                dto
            );

            ValidateToken(result);

            return result;
        }

        public async Task<TokenDTO> SteamAuth()
        {
            var steamTicket = SteamHelper.GetAuthTicket();
            
            var dto = new SteamAuthDTO
            {
                SteamTicket = steamTicket,
                SteamName = SteamHelper.SteamName,
            };

            var result = await HttpCaller.PostAsync<SteamAuthDTO, TokenDTO>(
                $"{Configuration.IDENTITY_CONTROLLER}steam",
                dto
            );

            SteamHelper.CancelTicket();

            ValidateToken(result);

            return result;
        }

        public async Task<TokenDTO> RefreshToken(
            string refreshToken)
        {
            var dto = new RefreshTokenDTO
            {
                RefreshToken = refreshToken
            };

            var result = await HttpCaller.PostAsync<RefreshTokenDTO, TokenDTO>(
                $"{Configuration.IDENTITY_CONTROLLER}refresh",
                dto
            );

            ValidateToken(result);

            return result;
        }

        public async Task UpdateProfile(
            string name,
            DateTime dob)
        {
            var dto = new UpdateProfileDTO
            {
                Dob = dob,
                Gender = Gender.Unknown.ToString(),
                Name = name
            };

            await HttpCaller.PutAsync<object, TokenDTO>(
                $"{Configuration.IDENTITY_CONTROLLER}profile",
                dto
            );
        }

        private static void ValidateToken(
            TokenDTO token)
        {
            if (token == null)
                throw new Exception("Token response is null");

            if (string.IsNullOrWhiteSpace(token.AccessToken))
                throw new Exception("Access token is missing");
        }
        #endregion
    }
}