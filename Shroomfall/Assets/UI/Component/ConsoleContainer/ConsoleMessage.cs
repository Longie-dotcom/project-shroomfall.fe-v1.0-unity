using TMPro;
using UnityEngine;

public class ConsoleMessageView : MonoBehaviour
{
    #region Attributes
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private EmojiCatalogSO emojiCatalog;
    #endregion

    #region Properties
    #endregion

    #region Methods
    public void Set(
        string message)
    {
        messageText.text = emojiCatalog.ParseToSpriteTags(message);
    }
    #endregion
}
