using Assets.UI.Screen.SessionRegistry;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionListView : MonoBehaviour
{
    #region Attributes
    [Header("Prefab")]
    [SerializeField] private SessionEntryView entryPrefab;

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

    public void Clear()
    {
        for (int i = contentRoot.childCount - 1; i >= 0; i--)
            Destroy(contentRoot.GetChild(i).gameObject);
    }

    public void SetSessions(
        List<SessionEntryViewModel> models)
    {
        Clear();

        foreach (var model in models)
        {
            var entry = Instantiate(entryPrefab, contentRoot);

            entry.OnLoadClicked -= HandleLoadClicked;
            entry.OnLoadClicked += HandleLoadClicked;

            entry.Bind(model, 0);
        }
    }

    private void HandleLoadClicked(string sessionId)
    {
        OnLoadSession?.Invoke(sessionId);
    }
    #endregion
}