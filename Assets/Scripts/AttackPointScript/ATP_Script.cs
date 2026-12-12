using System.Collections;
using UnityEngine;

public class ATP_Script : MonoBehaviour
{
    public enum PunchDirection
    {
        Forward,    // Straight punch (+Z)
        FromLeft,   // Hook from left moving right (+X)
        FromRight,  // Hook from right moving left (-X)
        FromBottom, // Uppercut moving up (+Y)
        Custom      // Uses customLocalDirection below
    }

    [Header("Direction Settings")]
    public PunchDirection requiredDirection = PunchDirection.Forward;

    [Tooltip("Only used when Required Direction is set to Custom.")]
    public Vector3 customLocalDirection = Vector3.forward;

    [Header("Detection Tuning")]
    [Tooltip("Max angle difference (degrees) allowed between fist direction and required direction. 55-70 feels responsive in VR.")]
    [Range(5f, 120f)]
    public float maxAllowedAngle = 60f;

    [Tooltip("Minimum fist speed (m/s) required to register a punch.")]
    public float minPunchSpeed = 0.8f;

    [Tooltip("Delay after spawning before this ATP can be hit.")]
    public float activeDelay = 0.1f;

    [Tooltip("Cooldown between miss SFX triggers while a glove remains inside the bubble.")]
    public float missCooldown = 0.35f;

    [Header("VFX")]
    public Transform vFXSpawnPos;

    [SerializeField] private bool isActive;
    private bool isConsumed;
    private float nextMissTime;

    private void Start()
    {
        isActive = false;
        isConsumed = false;
        StartCoroutine(I_WaitToActive());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerHandHitPoint"))
        {
            TryDetectPunch(other);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("PlayerHandHitPoint"))
        {
            TryDetectPunch(other);
        }
    }

    private void TryDetectPunch(Collider other)
    {
        if (!isActive || isConsumed) return;

        PlayerHandSpeedDetecter detector = other.GetComponent<PlayerHandSpeedDetecter>();
        if (detector == null) detector = other.GetComponentInParent<PlayerHandSpeedDetecter>();
        if (detector == null) return;

        // 1. Check minimum punch speed and ensure the fist actually moved
        if (detector.currentSpeed < minPunchSpeed || detector.fistDirection == Vector3.zero) return;

        // 2. Compare stored fist travel direction against the ATP's required direction
        Vector3 requiredDir = GetRequiredDirection();
        float angle = Vector3.Angle(requiredDir, detector.fistDirection);

        Debug.Log("Current Angle: " + angle);

        if (angle <= maxAllowedAngle)
        {
            isConsumed = true;
            DetectionHit();
        }
        else if (Time.time >= nextMissTime)
        {
            nextMissTime = Time.time + missCooldown;
            DetectionMiss(angle);
        }
    }

    private Vector3 GetRequiredDirection()
    {
        switch (requiredDirection)
        {
            case PunchDirection.Forward:
                return transform.forward;
            case PunchDirection.FromLeft:
                return transform.right;
            case PunchDirection.FromRight:
                return -transform.right;
            case PunchDirection.FromBottom:
                return transform.up;
            case PunchDirection.Custom:
                return transform.TransformDirection(customLocalDirection).normalized;
            default:
                return transform.forward;
        }
    }

    private void SpawnHitVFX()
    {
        if (VFXManager.instance == null) return;

        Transform spawnTarget = vFXSpawnPos != null ? vFXSpawnPos : transform;

        switch (requiredDirection)
        {
            case PunchDirection.Forward:
                VFXManager.instance.SpawnHitVFXInFront(spawnTarget);
                break;
            case PunchDirection.FromLeft:
                VFXManager.instance.SpawnHitVFXInLeft(spawnTarget);
                break;
            case PunchDirection.FromRight:
                VFXManager.instance.SpawnHitVFXInRight(spawnTarget);
                break;
            case PunchDirection.FromBottom:
                VFXManager.instance.SpawnHitVFXInBottom(spawnTarget);
                break;
            case PunchDirection.Custom:
                VFXManager.instance.SpawnHitVFXInFront(spawnTarget);
                break;
        }
    }

    private void DetectionHit()
    {
        SpawnHitVFX();

        if (GameManager.instance != null && GameManager.instance.audioManager != null)
        {
            GameManager.instance.audioManager.Play(0, "hitSfx", false);
        }

        if (AttackPointManager.instance != null)
        {
            AttackPointManager.instance.DestroyCurrentATP(gameObject);
        }

        Debug.Log($"[ATP] Hit! ({requiredDirection})");
    }

    private void DetectionMiss(float angle)
    {
        if (GameManager.instance != null && GameManager.instance.audioManager != null)
        {
            GameManager.instance.audioManager.Play(0, "missSfx", false);
        }

        Debug.Log($"[ATP] Miss! Required: {requiredDirection}, Angle off by: {angle:F1} deg");
    }

    private IEnumerator I_WaitToActive()
    {
        yield return new WaitForSeconds(activeDelay);
        isActive = true;
    }

    // Draws the required punch direction (yellow) when the ATP is selected in Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, GetRequiredDirection() * 0.4f);
    }
}