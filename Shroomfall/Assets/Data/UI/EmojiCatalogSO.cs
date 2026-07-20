using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[Serializable]
public class EmojiAsset
{
    public string id;        // sad
    public Sprite icon;
    public string unicode;   // :sad:
}

[CreateAssetMenu(menuName = "UI/Emoji Catalog")]
public class EmojiCatalogSO : ScriptableObject
{
    #region Attributes
    [SerializeField]
    private List<EmojiAsset> emojis;
    private Dictionary<string, string> unicodeToSpriteTag;
    #endregion

    #region Properties
    #endregion

    #region Methods
    private void OnEnable()
    {
        BuildLookup();
    }

    public string ParseToSpriteTags(
        string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        if (unicodeToSpriteTag == null)
            BuildLookup();

        StringBuilder result = new StringBuilder(input);

        foreach (var pair in unicodeToSpriteTag)
        {
            result.Replace(pair.Key, pair.Value);
        }

        return result.ToString();
    }

    public string ParseToUnicode(
        string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        foreach (var emoji in emojis)
        {
            string tag = $"<sprite name=\"{emoji.id}\">";
            input = input.Replace(tag, emoji.unicode);
        }

        return input;
    }

    public IReadOnlyCollection<EmojiAsset> GetAll()
    {
        return emojis;
    }

    private void BuildLookup()
    {
        unicodeToSpriteTag = new Dictionary<string, string>();

        foreach (var emoji in emojis)
        {
            if (!string.IsNullOrEmpty(emoji.unicode))
            {
                unicodeToSpriteTag[emoji.unicode] =
                    $"<sprite name=\"{emoji.id}\">";
            }
        }
    }
    #endregion
}
