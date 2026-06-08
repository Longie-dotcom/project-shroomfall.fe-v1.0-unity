using Assets.UI.Screen.SessionRegistry;
using System;
using System.Collections.Generic;
using UnityEngine;

public class IconGridView : MonoBehaviour
{
    #region Attributes
    [SerializeField] private IconItemView prefab;
    [SerializeField] private Transform root;

    private IconItemView selectedView;
    private IconItemView hoveredView;
    private readonly List<IconItemView> spawned = new();
    #endregion

    #region Properties
    public event Action<IconSelectViewModel> OnHover;
    public event Action<IconSelectViewModel> OnSelect;
    #endregion

    #region Methods
    public void Bind(List<IconSelectViewModel> items)
    {
        Clear();

        foreach (var item in items)
        {
            var view = Instantiate(prefab, root);
            view.Bind(item);

            spawned.Add(view);

            view.OnHoverEnter += () =>
            {
                HandleHover(view, item);
            };

            view.OnSelect += () =>
            {
                HandleSelect(view, item);
            };
        }
    }

    private void HandleHover(
        IconItemView view, 
        IconSelectViewModel model)
    {
        // Unhovered previous
        if (hoveredView != null && hoveredView != view)
            hoveredView.SetHover(false);

        // Update new hovered
        hoveredView = view;
        hoveredView.SetHover(true);

        OnHover?.Invoke(model);
    }

    private void HandleSelect(
        IconItemView view, 
        IconSelectViewModel model)
    {
        // Unselect previous
        if (selectedView != null && selectedView != view)
            selectedView.SetSelected(false);

        // Update new selected
        selectedView = view;
        selectedView.SetSelected(true);

        OnSelect?.Invoke(model);
    }

    private void Clear()
    {
        foreach (var v in spawned)
            Destroy(v.gameObject);

        spawned.Clear();
        selectedView = null;
    }
    #endregion
}