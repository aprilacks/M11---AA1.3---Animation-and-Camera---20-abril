using UnityEngine;

public class AimControl : MonoBehaviour
{
    public Transform firePoint;
    public Camera cam;
    public RectTransform realAim;
    public float maxDistance = 1000f;
    public LayerMask aimMask;

    RectTransform canvasRect;
    bool visible = true;

    void Start()
    {
        if (cam == null)
        {
            cam = Camera.main;
        }

        if (realAim != null)
        {
            canvasRect = realAim.parent as RectTransform;
        }
    }

    void LateUpdate()
    {
        if (firePoint == null || cam == null || realAim == null || canvasRect == null)
        {
            return;
        }

        Vector3 point;
        if (Physics.Raycast(firePoint.position, firePoint.forward, out RaycastHit hit, maxDistance, aimMask))
        {
            point = hit.point;
        }
        else
        {
            point = firePoint.position + firePoint.forward * maxDistance;
        }

        Vector3 screenPoint = cam.WorldToScreenPoint(point);

        // Punto detrás de la cámara: ocultar la mira
        bool inFront = screenPoint.z > 0f;
        if (inFront != visible)
        {
            visible = inFront;
            realAim.gameObject.SetActive(visible);
        }

        if (!inFront)
        {
            return;
        }

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, screenPoint, cam, out Vector3 worldPos))
        {
            realAim.position = worldPos;
        }
    }
}