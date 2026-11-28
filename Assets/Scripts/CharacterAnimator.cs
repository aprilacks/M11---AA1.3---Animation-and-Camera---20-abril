using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CharacterAnimator : MonoBehaviour
{
    public GroundDetector gd;
    public CharacterMover cm;
    public Camera cam;
    Animator anim;
    public float rotationScale;
    public Transform gunPivot;
    public Transform gunRightHand;
    public Transform gunLeftHand;

    [Header("Caída")]
    public float maxFallSpeed = 10f;

    [Header("IK cabeza")]
    [Range(0f, 1f)] public float lookWeight = 1f;
    [Range(0f, 1f)] public float lookBodyWeight = 0.2f;
    [Range(0f, 1f)] public float lookHeadWeight = 1f;
    [Range(0f, 1f)] public float lookEyesWeight = 0.5f;
    [Range(0f, 1f)] public float lookClampWeight = 0.5f;

    [Header("IK manos")]
    [Range(0f, 1f)] public float handsWeight = 1f;

    [Range(0f, 1f)]
    public float lookAtMaxAngle = 0.5f;
    public RaycastLookAt cameraLookAt;
    public float lookAtSpeed = 10;
    Vector3 lookat;

    private void Start()
    {
        anim = GetComponent<Animator>();
        if (cam == null)
        {
            cam = Camera.main;
        }

        if (cameraLookAt != null)
        {
            lookat = cameraLookAt.lookingAt;
        }
    }

    void Update()
    {
        if (anim == null || cm == null || gd == null)
        {
            return;
        }

        anim.SetFloat("Sideways", cm.velocity.x);
        anim.SetFloat("Forward", cm.velocity.z);
        anim.SetFloat("Rotation", cm.velocityAngular * rotationScale);
        anim.SetBool("Grounded", gd.grounded);

        float fallSpeed = (!gd.grounded && cm.velocity.y < 0f) ? Mathf.Abs(cm.velocity.y) : 0f;
        anim.SetFloat("Upwards", Mathf.InverseLerp(0f, maxFallSpeed, fallSpeed));

        if (cameraLookAt != null)
        {
            FixLookat();
        }

        if (gunPivot != null)
        {
            gunPivot.LookAt(lookat);
        }
    }

    private void FixLookat()
    {
        lookat = Vector3.Lerp(lookat, cameraLookAt.lookingAt, lookAtSpeed * Time.deltaTime);

        Vector3 forwardLookAt = (lookat - cameraLookAt.transform.position).normalized;
        float dot = Vector3.Dot(forwardLookAt, transform.forward);
        if (dot < lookAtMaxAngle)
        {
            Vector3 axis = Vector3.Cross(forwardLookAt, transform.forward);
            float angle = Vector3.SignedAngle(forwardLookAt, transform.forward, axis);
            float distance = Vector3.Distance(lookat, cameraLookAt.transform.position);
            float maxAngle = Mathf.Acos(lookAtMaxAngle) * Mathf.Rad2Deg;
            forwardLookAt = Quaternion.AngleAxis(angle > 0 ? -maxAngle : maxAngle, axis) * transform.forward;
            lookat = cameraLookAt.transform.position + forwardLookAt * distance;
        }
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (anim == null)
        {
            return;
        }

        anim.SetLookAtWeight(lookWeight, lookBodyWeight, lookHeadWeight, lookEyesWeight, lookClampWeight);
        anim.SetLookAtPosition(lookat);

        SetHandIK(AvatarIKGoal.RightHand, gunRightHand);
        SetHandIK(AvatarIKGoal.LeftHand, gunLeftHand);
    }

    void SetHandIK(AvatarIKGoal hand, Transform target)
    {
        if (target == null)
        {
            anim.SetIKPositionWeight(hand, 0f);
            anim.SetIKRotationWeight(hand, 0f);
            return;
        }

        anim.SetIKPositionWeight(hand, handsWeight);
        anim.SetIKRotationWeight(hand, handsWeight);
        anim.SetIKPosition(hand, target.position);
        anim.SetIKRotation(hand, target.rotation);
    }
}