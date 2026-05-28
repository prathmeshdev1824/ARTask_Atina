using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HazardPlacer : MonoBehaviour
{
    [Header("Marker Settings")]
    public HazardMarker.MarkerType selectedType = HazardMarker.MarkerType.Fire;

    [Header("UI Buttons")]
    public Button fireButton;
    public Button victimButton;

    private Camera arCamera;
    private FloorNavigator floorNavigator;

    public GameObject fireMarkerPrefab;
    public GameObject victimMarkerPrefab;
    public GameObject globalCanvas;

    void Start()
    {
        arCamera = Camera.main;
        floorNavigator = FindAnyObjectByType<FloorNavigator>();
        //fireMarkerPrefab   = CreateMarkerPrefab("🔥", new Color(1f, 0.2f, 0.1f));
        //victimMarkerPrefab = CreateMarkerPrefab("🟠", new Color(1f, 0.5f, 0f));
        if (fireButton)   fireButton.onClick.AddListener(() => SelectType(HazardMarker.MarkerType.Fire));
        if (victimButton) victimButton.onClick.AddListener(() => SelectType(HazardMarker.MarkerType.Victim));

        RefreshButtonHighlight();
    }

    void Update()
    {
        var bp = FindAnyObjectByType<BuildingPlacer>();
        if (bp == null || !bp.IsPlaced) return;

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0) && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            TryPlaceMarker(Input.mousePosition);
#else
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began &&
                !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(t.fingerId))
                TryPlaceMarker(t.position);
        }
#endif
    }

    void TryPlaceMarker(Vector3 screenPos)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (!hit.transform.IsChildOf(GameObject.FindWithTag("Building").transform) &&
                hit.transform.tag != "Building") return;

            GameObject prefab = selectedType == HazardMarker.MarkerType.Fire
                ? fireMarkerPrefab : victimMarkerPrefab;

            GameObject marker = Instantiate(prefab, hit.point + Vector3.up * 0.05f, Quaternion.identity);
            marker.transform.SetParent(globalCanvas.transform);
            var hm = marker.AddComponent<HazardMarker>();
            hm.markerType = selectedType;

            hm.floor = floorNavigator != null ? floorNavigator.CurrentFloor : 0;

            marker.AddComponent<SphereCollider>().radius = 0.15f;
        }
    }

    void SelectType(HazardMarker.MarkerType type)
    {
        selectedType = type;
        RefreshButtonHighlight();
    }

    void RefreshButtonHighlight()
    {
        if (fireButton)
            fireButton.GetComponent<Image>().color =
                selectedType == HazardMarker.MarkerType.Fire
                    ? new Color(1f, 0.4f, 0.2f) : Color.white;

        if (victimButton)
            victimButton.GetComponent<Image>().color =
                selectedType == HazardMarker.MarkerType.Victim
                    ? new Color(1f, 0.65f, 0f) : Color.white;
    }

    GameObject CreateMarkerPrefab(string emoji, Color bgColor)
    {
        GameObject root = new GameObject("MarkerPrefab_" + emoji);
        root.SetActive(false); // prefab inactive

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = arCamera;

        var rt = root.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1f, 1f);

        GameObject bg = new GameObject("BG");
        bg.transform.SetParent(root.transform, false);
        var bgImg = bg.AddComponent<Image>();
        bgImg.color = bgColor;
        var bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        GameObject textGo = new GameObject("Label");
        textGo.transform.SetParent(root.transform, false);
        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text = emoji;
        tmp.fontSize = 0.4f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.1f;
        tmp.fontSizeMax = 0.5f;
        var trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        root.SetActive(false);
        DontDestroyOnLoad(root);
        return root;
    }
}
