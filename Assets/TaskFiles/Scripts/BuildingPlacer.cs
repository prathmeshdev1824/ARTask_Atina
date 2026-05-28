using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class BuildingPlacer : MonoBehaviour
{
    [Header("References")]
    public GameObject buildingPrefab;

    [Header("Editor Testing")]
    public float editorPlacementDistance = 3f;

    private ARRaycastManager raycastManager;
    private ARPlaneManager planeManager;
    private GameObject placedBuilding;
    private bool isPlaced = false;
    public HazardPlacer placer;
    // Public accessor for other scripts
    public bool IsPlaced => isPlaced;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Start()
    {
        raycastManager = FindAnyObjectByType<ARRaycastManager>();
        planeManager = FindAnyObjectByType<ARPlaneManager>();
    }

    void Update()
    {
        if (isPlaced) return;

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 placementPosition = Camera.main.transform.position +
                                        Camera.main.transform.forward * editorPlacementDistance;
            PlaceBuilding(placementPosition);
        }
#else
        var touches = Touch.activeTouches;
        if (touches.Count == 0) return;

        var touch = touches[0];
        if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began) return;

        var hits = new List<ARRaycastHit>();
        if (raycastManager != null && raycastManager.Raycast(touch.screenPosition, hits, TrackableType.AllTypes))
        {
            PlaceBuilding(hits[0].pose.position);
        }
        else
        {
            Vector3 fallbackPosition = Camera.main.transform.position +
                                       Camera.main.transform.forward * editorPlacementDistance;
            PlaceBuilding(fallbackPosition);
        }
#endif
    }

    void PlaceBuilding(Vector3 position)
    {
        placedBuilding = Instantiate(buildingPrefab, position, Quaternion.identity);
        placedBuilding.transform.localEulerAngles = new Vector3(-90f, 0f, 0f);
        placedBuilding.tag = "Building";
        ApplySemiTransparency(placedBuilding);
        isPlaced = true;

        if (planeManager != null)
        {
            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(false);
            planeManager.enabled = false;
        }
        placer.globalCanvas = placedBuilding.gameObject.transform.Find("GlobalCanvas").gameObject;
    }

    void ApplySemiTransparency(GameObject obj)
    {
        foreach (var rend in obj.GetComponentsInChildren<Renderer>())
        {
            foreach (var mat in rend.materials)
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat("_ZWrite", 0f);
                mat.SetFloat("_AlphaClip", 0f);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                Color c = mat.color;
                mat.color = new Color(c.r, c.g, c.b, 0.5f);
            }
        }
    }
}
