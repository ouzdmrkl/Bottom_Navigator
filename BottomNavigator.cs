using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BottomNavigator : MonoBehaviour
{
    [Serializable]
    private class NavigationItem
    {
        [SerializeField] private Button button;
        [SerializeField] private LayoutElement layoutElement;
        [SerializeField] private Image icon;
        [SerializeField] private RectTransform text;
        [SerializeField] private CanvasGroup canvasGroup;


        public Button Button => button;
        public LayoutElement LayoutElement => layoutElement;
        public Image Icon => icon;
        public RectTransform Text => text;
        public CanvasGroup CanvasGroup => canvasGroup;
    }

    [Header("Navigation Items")]
    [SerializeField] private List<NavigationItem> navigationItems = new();

    [Header("Selection")]
    [SerializeField, Min(0)] private int defaultSelectedIndex = 0;
    [SerializeField] private bool selectDefaultOnStart = true;

    [Header("Button Sprites")]
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private Sprite unselectedSprite;

    [Header("Layout")]
    [SerializeField, Min(0f)] private float normalFlexibleWidth = 1f;
    [SerializeField, Min(0f)] private float selectedFlexibleWidth = 1.5f;

    [Header("Icon Positions")]
    [SerializeField] private float unselectedIconY = 200f;
    [SerializeField] private float selectedIconY = 250f;

    [Header("Text Positions")]
    [SerializeField] private float unselectedTextY = 60f;
    [SerializeField] private float selectedTextY = 100f;

    [Header("Transparency Effect")]
    [SerializeField] private bool useTransparencyEffect = true;

    [SerializeField, Range(0f, 1f)]
    private float selectedAlpha = 1f;

    [SerializeField, Range(0f, 1f)]
    private float unselectedAlpha = 0.5f;

    [Header("Events")]
    [SerializeField] private UnityEvent<int> onSelectionChanged;

    public int SelectedIndex { get; private set; } = -1;

    private void Awake()
    {
        RegisterButtonListeners();
    }

    private void Start()
    {
        if (selectDefaultOnStart)
        {
            SelectButton(defaultSelectedIndex);
        }
        else
        {
            RefreshVisuals();
        }
    }

    private void OnDestroy()
    {
        RemoveButtonListeners();
    }

    public void SelectButton(int index)
    {
        if (!IsValidIndex(index))
        {
            Debug.LogWarning(
                $"Cannot select bottom navigation index {index}.",
                this);

            return;
        }

        if (SelectedIndex == index)
        {
            return;
        }

        SelectedIndex = index;

        RefreshVisuals();
        onSelectionChanged?.Invoke(SelectedIndex);
    }

    public void SelectNext()
    {
        if (navigationItems.Count == 0)
        {
            return;
        }

        int nextIndex = (SelectedIndex + 1) % navigationItems.Count;
        SelectButton(nextIndex);
    }

    public void SelectPrevious()
    {
        if (navigationItems.Count == 0)
        {
            return;
        }

        int previousIndex = SelectedIndex - 1;

        if (previousIndex < 0)
        {
            previousIndex = navigationItems.Count - 1;
        }

        SelectButton(previousIndex);
    }

    private void RefreshVisuals()
    {
        for (int i = 0; i < navigationItems.Count; i++)
        {
            bool isSelected = i == SelectedIndex;
            UpdateItemVisuals(navigationItems[i], isSelected);
        }

        // Forces the layout to update immediately after changing flexible widths.
        LayoutRebuilder.ForceRebuildLayoutImmediate(
            transform as RectTransform);
    }

    private void UpdateItemVisuals(
    NavigationItem item,
    bool isSelected)
{
    if (item == null)
    {
        return;
    }

    if (item.LayoutElement != null)
    {
        item.LayoutElement.flexibleWidth = isSelected
            ? selectedFlexibleWidth
            : normalFlexibleWidth;
    }

    if (item.Button != null)
    {
        Image buttonImage = item.Button.image;

        if (buttonImage != null)
        {
            buttonImage.sprite = isSelected
                ? selectedSprite
                : unselectedSprite;
        }

        item.Button.interactable = !isSelected;
    }

    if (item.CanvasGroup != null)
    {
        item.CanvasGroup.alpha = useTransparencyEffect
            ? isSelected ? selectedAlpha : unselectedAlpha
            : 1f;
    }

    SetAnchoredPositionY(
        item.Icon != null ? item.Icon.rectTransform : null,
        isSelected ? selectedIconY : unselectedIconY);

    SetAnchoredPositionY(
        item.Text,
        isSelected ? selectedTextY : unselectedTextY);
}

    private static void SetAnchoredPositionY(
        RectTransform rectTransform,
        float yPosition)
    {
        if (rectTransform == null)
        {
            return;
        }

        Vector2 position = rectTransform.anchoredPosition;
        position.y = yPosition;
        rectTransform.anchoredPosition = position;
    }

    private void RegisterButtonListeners()
    {
        for (int i = 0; i < navigationItems.Count; i++)
        {
            NavigationItem item = navigationItems[i];

            if (item?.Button == null)
            {
                continue;
            }

            int capturedIndex = i;
            item.Button.onClick.AddListener(
                () => SelectButton(capturedIndex));
        }
    }

    private void RemoveButtonListeners()
    {
        // Only remove listeners registered by this component.
        // Stored UnityEvent listeners from the Inspector are preserved.
        for (int i = 0; i < navigationItems.Count; i++)
        {
            NavigationItem item = navigationItems[i];

            if (item?.Button == null)
            {
                continue;
            }

            int capturedIndex = i;
            item.Button.onClick.RemoveListener(
                () => SelectButton(capturedIndex));
        }
    }

    private bool IsValidIndex(int index)
    {
        return index >= 0 &&
               index < navigationItems.Count &&
               navigationItems[index] != null &&
               navigationItems[index].Button != null;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (navigationItems.Count == 0)
        {
            defaultSelectedIndex = 0;
            return;
        }

        defaultSelectedIndex = Mathf.Clamp(
            defaultSelectedIndex,
            0,
            navigationItems.Count - 1);
    }
#endif
}
