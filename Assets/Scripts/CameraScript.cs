using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;
    public LayerMask layerMask;

    [Header("Rotación")]
    public float sensibility = 0.15f;
    public float minPitch = -40f;
    public float maxPitch = 70f;

    [Header("Posición")]
    public float distance = 8f;
    [Tooltip("Altura del punto que sigue la cámara (pecho/cabeza). Ponlo a 0 si 'player' ya es CameraFollow")]
    public float heightOffset = 1.5f;
    [Tooltip("Desplazamiento lateral: la cámara queda sobre el hombro y apunta ligeramente a la derecha")]
    public float rightOffset = 0.5f;

    [Header("Colisión")]
    public float sphereRadius = 0.2f;
    [Tooltip("Velocidad con la que la cámara se recupera tras una colisión")]
    public float speed = 3f;

    private float x;
    private float y;
    private float currentDistance;
    private bool ready;

    void Start()
    {
        //me molesta elr aton
        Cursor.lockState = CursorLockMode.Locked;
        if (player == null)
        {
            Debug.LogWarning("CameraScript: falta asignar 'player' en el Inspector.", this);
            enabled = false;
            return;
        }

        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x > 180f ? angles.x - 360f : angles.x;

        currentDistance = distance;
        ready = true;
    }

    void LateUpdate()
    {
        if (!ready)
        {
            return;
        }

        {
            Vector2 mouse = Mouse.current.delta.ReadValue() * sensibility;
            x += mouse.x;
            y = Mathf.Clamp(y - mouse.y, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(y, x, 0f);

        Vector3 focus = player.position + Vector3.up * heightOffset;

        Vector3 idealOffset = rotation * new Vector3(rightOffset, 0f, -distance);
        float fullDistance = idealOffset.magnitude;
        Vector3 dir = idealOffset / fullDistance;

        float newDistance = Mathf.Lerp(currentDistance, fullDistance, speed * Time.deltaTime);

        if (Physics.SphereCast(focus, sphereRadius, dir, out RaycastHit hit, fullDistance, layerMask, QueryTriggerInteraction.Ignore))
        {
            newDistance = Mathf.Min(newDistance, hit.distance);
        }

        currentDistance = newDistance;

        transform.position = focus + dir * currentDistance;

        transform.rotation = rotation;
    }
}