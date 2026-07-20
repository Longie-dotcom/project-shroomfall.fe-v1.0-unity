using Assets.Service;
using Assets.UI.Screen.SignUp;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class SignUpBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private SignUpView signUpView;
    private SignUpPresenter signUpPresenter;

    private UIService uiService;
    private GameService gameService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("sign-up-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });
        yield return BindWhenReady<GameService>(game => { gameService = game; });

        // Resolve dependencies
        signUpPresenter = new SignUpPresenter(
            uiService,
            gameService,
            signUpView);

        GameLogger.Info(Channel.System, $"[{nameof(SignUpBinder)}] Sign Up UI components binded successfully");
    }

    private void OnDestroy()
    {
        signUpPresenter?.Dispose();
    }
    #endregion
}
