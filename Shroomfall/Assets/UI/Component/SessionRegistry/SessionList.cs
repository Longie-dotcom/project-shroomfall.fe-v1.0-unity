using Assets.UI.Screen.SessionRegistry;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionList : MonoBehaviour
{
    #region Attributes
    [Header("Prefab")]
    [SerializeField] private SessionEntry entryPrefab;

    [Header("Container")]
    [SerializeField] private Transform contentRoot;
    #endregion

    #region Properties
    public event Action<string> OnLoadSession;
    #endregion

    #region Methods
    public void SetVisible(
        bool visible)
    {
        gameObject.SetActive(visible);
    }

    public void SetSessions(List<SessionEntryModel> models)
    {
        // Clear old list
        for (int i = contentRoot.childCount - 1; i >= 0; i--)
            DestroyImmediate(contentRoot.GetChild(i).gameObject);

        // Instantiate new items
        for (int i = 0; i < models.Count; i++)
        {
            var entry = Instantiate(entryPrefab, contentRoot);
            entry.OnLoadClicked += (id) => OnLoadSession?.Invoke(id);

            entry.Bind(models[i], i);
        }
    }

    public void SetInteractable(
        bool interactable)
    {
        for (int i = 0; i < contentRoot.childCount; i++)
        {
            SessionEntry entry = contentRoot.GetChild(i).GetComponent<SessionEntry>();

            if (entry != null)
                entry.SetInteractable(interactable);
        }
    }
    #endregion
}

