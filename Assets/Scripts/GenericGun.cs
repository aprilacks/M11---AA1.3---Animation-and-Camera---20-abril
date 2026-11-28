using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class GenericGun : MonoBehaviour
{
    [Header("Weapon")]
    public int clipMax = 30;
    public int clipCurrent = 30;
    public bool automatic = true;
    [Min(1f / 60f)]
    public float fireRate = 0.1f;
    public float reloadTime = 0.5f;
    [Header("Firing")]
    public UnityEvent onFire;
    public Transform firePoint;
    public GameObject bullet;
    [Header("Pool")]
    public int poolDefaultCapacity = 20;
    public int poolMaxSize = 100;
    [Header("Animation")]
    public float positionRecover;
    public float rotationRecover;
    public Vector3 knockbackPosition;
    public Vector3 knockbackRotation;
    Vector3 originalPosition;
    Quaternion originalRotation;

    InputSystem_Actions input;
    ObjectPool<Projectile> bulletPool;
    bool poolReady;
    float nextFireTime;
    float reloadEndTime;
    bool reloading;

    private void Awake()
    {
        input = new InputSystem_Actions();

        bulletPool = new ObjectPool<Projectile>(CreateBullet, OnGetBullet, OnReleaseBullet, OnDestroyBullet, true, poolDefaultCapacity, poolMaxSize);
        poolReady = true;
        
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        clipCurrent = Mathf.Clamp(clipCurrent, 0, clipMax);

        PrewarmPool();
    }

    void PrewarmPool()
    {
        if (!poolReady)
        {
            return;
        }

        Projectile[] warm = new Projectile[poolDefaultCapacity];
        for (int i = 0; i < warm.Length; i++)
        {
            warm[i] = bulletPool.Get();
        }
        for (int i = 0; i < warm.Length; i++)
        {
            bulletPool.Release(warm[i]);
        }
    }

    Projectile CreateBullet()
    {
        GameObject go = Instantiate(bullet);
        Projectile p = go.GetComponentInChildren<Projectile>(true);
        p.Setup(go, bulletPool);
        go.SetActive(false);
        return p;
    }

    void OnGetBullet(Projectile p)
    {
        //esto hace que se active la bala y haga fiuum
    }

    void OnReleaseBullet(Projectile p)
    {
        p.root.SetActive(false);
    }

    void OnDestroyBullet(Projectile p)
    {
        Destroy(p.root);
    }

    void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalPosition, positionRecover * Time.deltaTime);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRotation, rotationRecover * Time.deltaTime);

        if (reloading)
        {
            if (Time.time >= reloadEndTime)
            {
                clipCurrent = clipMax;
                reloading = false;
            }
            return;
        }

        bool wantsFire = automatic ? input.Player.Attack.IsPressed() : input.Player.Attack.WasPressedThisFrame();
        if (wantsFire)
        {
            Fire();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            StartReload();
        }
    }

    public void Fire()
    {
        if (reloading || firePoint == null || !poolReady)
        {
            return;
        }

        if (Time.time < nextFireTime)
        {
            return;
        }

        if (clipCurrent <= 0)
        {
            StartReload();
            return;
        }

        clipCurrent--;
        nextFireTime = Time.time + fireRate;

        Projectile p = bulletPool.Get();
        p.Launch(firePoint.position, firePoint.rotation);

        onFire.Invoke();
        StartCoroutine(Knockback_Corutine());

        if (clipCurrent <= 0)
        {
            StartReload();
        }
    }

    void StartReload()
    {
        if (reloading || clipCurrent >= clipMax)
        {
            return;
        }

        reloading = true;
        reloadEndTime = Time.time + reloadTime;
    }

    IEnumerator Knockback_Corutine()
    {
        yield return null;
        transform.localPosition -= new Vector3(Random.Range(-knockbackPosition.x, knockbackPosition.x), Random.Range(0, knockbackPosition.y), Random.Range(-knockbackPosition.z, -knockbackPosition.z * .5f));
        transform.localEulerAngles -= new Vector3(Random.Range(knockbackRotation.x * 0.5f, knockbackRotation.x), Random.Range(-knockbackRotation.y, knockbackRotation.y), Random.Range(-knockbackRotation.z, knockbackRotation.z));
    }
}