using System.Collections.Generic;
using UnityEngine;

public class PlayerHandSpeedDetecter : MonoBehaviour
{
    [Header("Tracking Settings")]
    [Tooltip("Number of recent fist positions stored in the list (at 50Hz FixedUpdate, 6 = 0.10s of travel).")]
    [Min(2)]
    public int historySize = 6;

    [Tooltip("Minimum distance (metres) the fist must move across the list to count as a valid direction.")]
    public float minTravelDistance = 0.05f;

    [Header("Live Output (Visible in Inspector)")]
    public float currentSpeed;
    public Vector3 currentVelocity;
    public Vector3 fistDirection;

    // Stores recent fist positions from oldest [0] to newest [Count - 1]
    [SerializeField]
    private List<Vector3> positionHistory = new List<Vector3>();

    private void OnEnable()
    {
        positionHistory.Clear();
        positionHistory.Add(transform.position);
    }

    private void FixedUpdate()
    {
        // 1. Add the latest fist position to the list
        positionHistory.Add(transform.position);

        // 2. Keep only the most recent positions
        while (positionHistory.Count > historySize)
        {
            positionHistory.RemoveAt(0);
        }

        if (positionHistory.Count < 2)
        {
            currentVelocity = Vector3.zero;
            currentSpeed = 0f;
            fistDirection = Vector3.zero;
            return;
        }

        // 3. Simple vector subtraction: newest minus oldest
        Vector3 oldestPos = positionHistory[0];
        Vector3 newestPos = positionHistory[positionHistory.Count - 1];
        Vector3 displacement = newestPos - oldestPos;

        float elapsedTime = (positionHistory.Count - 1) * Time.fixedDeltaTime;
        currentVelocity = elapsedTime > 0f ? displacement / elapsedTime : Vector3.zero;
        currentSpeed = currentVelocity.magnitude;

        // Ignore tiny controller jitter when standing still
        fistDirection = displacement.magnitude >= minTravelDistance
            ? displacement.normalized
            : Vector3.zero;
    }

    // Draws the stored trail (cyan) and punch direction (green) in Scene view for easy demos
    private void OnDrawGizmos()
    {
        if (positionHistory == null || positionHistory.Count < 2) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < positionHistory.Count - 1; i++)
        {
            Gizmos.DrawLine(positionHistory[i], positionHistory[i + 1]);
        }

        if (fistDirection != Vector3.zero)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, fistDirection * 0.35f);
        }
    }
}