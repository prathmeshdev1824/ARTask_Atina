using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FloorNavigator : MonoBehaviour
{
    [Header("Building Settings")]
    public int totalFloors = 4;
    public float buildingHeight = 4f;
    public float floorBottomOffset = 0f;

    [Header("UI References")]
    public Button upButton;
    public Button downButton;
    public Button toggleFullViewButton;
    public TextMeshProUGUI floorLabel;

    // State
    private int currentFloor = 0; // 0 = Full View
    private bool isFullView = true;

    public int CurrentFloor => isFullView ? 0 : currentFloor;

    private float floorHeight => buildingHeight / totalFloors;

    // Marker registry
    public static List<HazardMarker> AllMarkers = new List<HazardMarker>();

    void Start()
    {
        if (upButton)
            upButton.onClick.AddListener(GoUp);

        if (downButton)
            downButton.onClick.AddListener(GoDown);

        if (toggleFullViewButton)
            toggleFullViewButton.onClick.AddListener(ToggleFullView);

        RefreshUI();
        ApplyFullView();
    }

    public void GoUp()
    {
        if (isFullView)
        {
            isFullView = false;
            currentFloor = 1;
        }
        else if (currentFloor < totalFloors)
        {
            currentFloor++;
        }

        RefreshUI();
        ApplyFloorView();
    }

    public void GoDown()
    {
        if (isFullView)
            return;

        if (currentFloor > 1)
        {
            currentFloor--;
            RefreshUI();
            ApplyFloorView();
        }
        else
        {
            isFullView = true;
            currentFloor = 0;

            RefreshUI();
            ApplyFullView();
        }
    }

    public void ToggleFullView()
    {
        isFullView = !isFullView;

        if (isFullView)
        {
            currentFloor = 0;
            ApplyFullView();
        }
        else
        {
            currentFloor = 1;
            ApplyFloorView();
        }

        RefreshUI();
    }

    void ApplyFloorView()
    {
        float floorBottom = floorBottomOffset + (currentFloor - 1) * floorHeight;
        float floorTop = floorBottom + floorHeight;

        GameObject building = GameObject.FindWithTag("Building");

        if (building != null)
        {
            foreach (Renderer r in building.GetComponentsInChildren<Renderer>(true))
            {
                float y = r.bounds.center.y;

                r.enabled = (y >= floorBottom - 0.1f &&
                             y <= floorTop + 0.1f);
            }
        }

        UpdateMarkerVisibility();
    }

    void ApplyFullView()
    {
        GameObject building = GameObject.FindWithTag("Building");

        if (building != null)
        {
            foreach (Renderer r in building.GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = true;
            }
        }

        UpdateMarkerVisibility();
    }

    void UpdateMarkerVisibility()
    {
        AllMarkers.RemoveAll(hm => hm == null);

        for (int i = AllMarkers.Count - 1; i >= 0; i--)
        {
            HazardMarker hm = AllMarkers[i];

            if (hm == null)
            {
                AllMarkers.RemoveAt(i);
                continue;
            }

            bool shouldBeVisible =
                isFullView || hm.floor == currentFloor;

            if (hm.gameObject.activeSelf != shouldBeVisible)
            {
                hm.gameObject.SetActive(shouldBeVisible);
            }
        }
    }

    void RefreshUI()
    {
        if (floorLabel)
        {
            floorLabel.text = isFullView
                ? "Full View"
                : $"Floor {currentFloor} / {totalFloors}";
        }

        if (upButton)
        {
            upButton.interactable =
                isFullView || currentFloor < totalFloors;
        }

        if (downButton)
        {
            downButton.interactable = !isFullView;
        }

        if (toggleFullViewButton)
        {
            toggleFullViewButton
                .GetComponentInChildren<TextMeshProUGUI>().text =
                isFullView ? "Floor View" : "Full View";
        }
    }
}