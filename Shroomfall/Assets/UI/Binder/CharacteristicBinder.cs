using Assets.Service;
using Assets.UI.HUD.Characteristic;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class CharacteristicBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private CharacteristicView characteristicView;
    private CharacteristicPresenter characteristicPresenter;

    private PlayerService playerService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("characteristic-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<PlayerService>(player => { playerService = player; });

        // Resolve dependencies
        characteristicPresenter = new CharacteristicPresenter(
            playerService,
            characteristicView);

        GameLogger.Info(Channel.System, "HUD: Characteristic UI components binded successfully");
    }

    private void OnDestroy()
    {
        characteristicPresenter?.Dispose();
    }
    #endregion
}
