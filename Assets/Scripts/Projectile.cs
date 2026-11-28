using UnityEngine;
using UnityEngine.Pool;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    public float disappearTime = 5f;
    public Vector3 forceMin = new Vector3(-1, -1, 50);
    public Vector3 forceMax = new Vector3(1, 1, 100);
    public LayerMask layers;
    public float collisionForceMultiplier = 2f;
    public float radius = .1f;

    [Header("Decal")]
    public GameObject spawnOnCollide;
    public float decalLifetime = 10f;
    public float decalOffset = 0.01f;

    [HideInInspector]
    public Rigidbody rb;
    [HideInInspector]
    public GameObject root;

    ObjectPool<Projectile> pool;
    Vector3 startLocalPosition;
    Quaternion startLocalRotation;
    Vector3 lastPos;
    float releaseTime;
    bool active;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;
    }

    public void Setup(GameObject rootObject, ObjectPool<Projectile> ownerPool)
    {
        root = rootObject;
        pool = ownerPool;
    }

    public void Launch(Vector3 position, Quaternion rotation)
    {
        root.transform.SetPositionAndRotation(position, rotation);
        root.SetActive(true);

        transform.SetLocalPositionAndRotation(startLocalPosition, startLocalRotation);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = transform.position;
        rb.rotation = transform.rotation;

        rb.AddRelativeForce(new Vector3(
            Random.Range(forceMin.x, forceMax.x),
            Random.Range(forceMin.y, forceMax.y),
            Random.Range(forceMin.z, forceMax.z)));

        lastPos = transform.position;
        releaseTime = Time.time + disappearTime;
        active = true;
    }

    void FixedUpdate()
    {
        if (!active)
        {
            return;
        }

        if (Time.time >= releaseTime)
        {
            ReleaseToPool();
            return;
        }

        Vector3 dir = transform.position - lastPos;

        if (Physics.SphereCast(lastPos, radius, dir, out RaycastHit hit, dir.magnitude, layers))
        {
            Hitted(hit);
            return;
        }

        lastPos = transform.position;
    }

    void Hitted(RaycastHit hit)
    {
        if (hit.rigidbody != null)
        {
            hit.rigidbody.AddForceAtPosition(rb.linearVelocity * rb.mass * collisionForceMultiplier, transform.position);
        }

        if (spawnOnCollide != null)
        {
            Vector3 pos = hit.point + hit.normal * decalOffset;
            Quaternion rot = Quaternion.LookRotation(hit.normal);
            GameObject decal = Instantiate(spawnOnCollide, pos, rot);
            if (hit.rigidbody != null)
            {
                decal.transform.SetParent(hit.collider.transform);
            }
            Destroy(decal, decalLifetime);
        }

        ReleaseToPool();
    }

    void ReleaseToPool()
    {
        if (!active)
        {
            return;
        }
        active = false;

        if (pool != null)
        {
            pool.Release(this);
        }
        else if (root != null)
        {
            Destroy(root);
        }
    }
}