using UnityEngine;

public class LoadingView : MonoBehaviour
{
    #region Attributes
    #endregion

    #region Properties
    #endregion

    #region Methods
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetActive(
        bool active)
    {
        gameObject.SetActive(active);
    }
    #endregion
}