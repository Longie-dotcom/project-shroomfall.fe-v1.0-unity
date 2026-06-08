using Assets.LocalStorage;
using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Identity;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class AuthService : IService
    {
        #region Attributes
        private readonly AuthState authState;
        
        public IAuthNetworkCommand authNetworkCommand;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public IAuthState AuthState { get { return authState; } }
        #endregion

        public AuthService()
        {
            authState = new AuthState();
        }

        #region Methods
        public Task InitializeAsync()
        {
            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            return Task.CompletedTask;
        }

        public void BindNetworkCommand(
            IAuthNetworkCommand command)
        {
            authNetworkCommand = command;
        }

        #region Senders
        public async Task Login(
            string email, 
            string password)
        {
            var result = await authNetworkCommand.Login(
                email, 
                password);

            ConfigToken(result);
        }

        public async Task Register(
            string email,
            string password,
            string fullName,
            string preferredLocale)
        {
            var result = await authNetworkCommand.Register(
                email: email, 
                password: password, 
                fullName: fullName,
                preferredLocale: preferredLocale);

            ConfigToken(result);
        }

        public async Task<bool> Refresh(
            TokenDTO cachedToken)
        {
            try
            {
                // Prime the HTTP client header with the old access token so the backend permits the call
                HttpCaller.SetBearerToken(cachedToken.AccessToken);

                var result = await authNetworkCommand.RefreshToken(cachedToken.RefreshToken);

                ConfigToken(result);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task SteamAuth()
        {
            var result = await authNetworkCommand.SteamAuth();

            ConfigToken(result);
        }

        public void ApplyCachedToken(
            TokenDTO token)
        {
            ConfigToken(token);
        }
        #endregion

        #region Receivers
        #endregion

        private void ConfigToken(
            TokenDTO token)
        {
            // Persist token
            SecureStorage.Save(token);
            
            // Configure http
            HttpCaller.SetBearerToken(token.AccessToken);
            
            // Apply runtime
            authState.Set(token.AccessToken);
        }
        #endregion
    }
}
