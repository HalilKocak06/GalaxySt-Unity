using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;    // UI
    [SerializeField] Canvas uiCanvas;            // Screen Space - Overlay
    [SerializeField] Transform targetPoint;      // Dünya uzayındaki hedef boş objesi
    [SerializeField] float maxAimDistance = 500f;
    [SerializeField] LayerMask aimMask = ~0;     // hangi katmanlara nişan alınsın (Terrain/Enemy vs.)

    bool isFiring;
    Camera cam;

    void Awake()
    {
        cam = Camera.main; // Main Camera tag'li kamera OLMALI
    }

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    void Update()
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPoint();   // ray ile dünya noktasını seç
        AimLasers();
    }

    public void OnFire(InputValue value) => isFiring = value.isPressed;

    void ProcessFiring()
    {
        foreach (var go in lasers)
        {
            var emission = go.GetComponent<ParticleSystem>().emission;
            emission.enabled = isFiring;
        }
    }

    // --- UI Crosshair (Screen Space - Overlay) ---
    void MoveCrosshair()
    {
        if (!crosshair || !uiCanvas) return;

        Vector2 screenPos = Mouse.current != null
            ? Mouse.current.position.ReadValue()
            : (Vector2)UnityEngine.Input.mousePosition; // fallback

        RectTransform canvasRect = (RectTransform)uiCanvas.transform;
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPos,
            null,   // Overlay olduğundan kamera null
            out localPos
        );
        crosshair.anchoredPosition = localPos;
    }

    // --- Dünya hedef noktası (raycast + fallback) ---
    void MoveTargetPoint()
    {
        if (!cam || !targetPoint) return;

        Vector2 screenPos = Mouse.current != null
            ? Mouse.current.position.ReadValue()
            : (Vector2)UnityEngine.Input.mousePosition;

        Ray ray = cam.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimMask, QueryTriggerInteraction.Ignore))
        {
            targetPoint.position = hit.point;                 // zemine/düşmana denk gelirse tam o nokta
        }
        else
        {
            targetPoint.position = ray.GetPoint(maxAimDistance); // hiçbir şeye çarpmadıysa ileriye sabit mesafe
        }
    }

    // --- Lazerleri hedefe çevir ---
    void AimLasers()
    {
        if (!targetPoint) return;

        foreach (var laser in lasers)
        {
            Vector3 dir = (targetPoint.position - laser.transform.position).normalized;

            // Not: bazı asset'lerde mermi yönü local Z değil Y olabilir.
            // Eğer lazer ileri ekseni +Y ise: Quaternion.LookRotation(dir, transform.up) yerine
            // laser.transform.rotation = Quaternion.FromToRotation(laser.transform.up, dir) * laser.transform.rotation;
            laser.transform.rotation = Quaternion.LookRotation(dir, transform.up);
        }
    }
}
