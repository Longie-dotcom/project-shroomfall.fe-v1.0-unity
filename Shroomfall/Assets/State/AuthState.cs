using Assets.State.Interface;
using Assets.Utility;

namespace Assets.State
{
    public class AuthState : IAuthState
    {
        #region Attributes
        #endregion

        #region Properites
        public string Token { get; private set; }

        #endregion

        public AuthState()
        {

        }

        #region Methods
        public void Set(string token)
        {
            if (Token == token)
                return;

            Token = token;

            HttpCaller.SetBearerToken(token);
        }
        #endregion
    }
}
