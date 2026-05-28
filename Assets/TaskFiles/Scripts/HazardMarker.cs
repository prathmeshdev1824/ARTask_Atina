using UnityEngine;

public class HazardMarker : MonoBehaviour
{
    public enum MarkerType { Fire, Victim }

    [HideInInspector] public MarkerType markerType;
    [HideInInspector] public int floor;

    private Camera arCamera;
    private float holdTimer = 0f;
    private bool isTouching = false;
    private const float HoldThreshold = 0.8f;

    private const float BaseScale = 0.3f;
    private const float ScaleMultiplier = 0.08f;

    void OnEnable()
    {
        // Register with FloorNavigator when spawned/enabled
        if (!FloorNavigator.AllMarkers.Contains(this))
            FloorNavigator.AllMarkers.Add(this);
    }

    void OnDestroy()
    {
        FloorNavigator.AllMarkers.Remove(this);
    }

    void Start()
    {
        arCamera = Camera.main;
        transform.localScale = Vector3.one * BaseScale;
    }

    void Update()
    {
        // Billboard - always face camera
        if (arCamera != null)
            transform.rotation = Quaternion.LookRotation(
                transform.position - arCamera.transform.position
            );

        // Scale with distance so visible from 20m
        if (arCamera != null)
        {
            float dist = Vector3.Distance(transform.position, arCamera.transform.position);
            float s = Mathf.Max(BaseScale, dist * ScaleMultiplier);
            transform.localScale = Vector3.one * s;
        }

        // Long press to delete
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0)) CheckPressStart(Input.mousePosition);
        if (Input.GetMouseButton(0) && isTouching) HandleHold();
        if (Input.GetMouseButtonUp(0)) isTouching = false;
#else
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)   CheckPressStart(t.position);
            else if (t.phase == TouchPhase.Stationary && isTouching) HandleHold();
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                isTouching = false;
        }
#endif
    }

    void CheckPressStart(Vector3 screenPos)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                isTouching = true;
                holdTimer = 0f;
            }
        }
    }

    void HandleHold()
    {
        holdTimer += Time.deltaTime;
        if (holdTimer >= HoldThreshold)
        {
            isTouching = false;
            Destroy(gameObject);
        }
    }
}