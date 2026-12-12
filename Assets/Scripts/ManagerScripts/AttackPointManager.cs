using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPointManager : MonoBehaviour
{
    public static AttackPointManager instance;

    [Header("Bubble Prefabs (one is picked at random each time)")]
    public List<GameObject> attackPoints = new List<GameObject>();

    [Header("Spawn Locations")]
    public List<Transform> spawnPoints = new List<Transform>();

    [Tooltip("Minimum distance (metres) required between two spawned bubbles so they never stack.")]
    public float minSpawnSpacing = 0.25f;

    [Header("Round Rules")]
    public int pointCount = 3;
    public float roundDuration = 10f;
    public float respawnDelay = 0.8f;
    public float nextGameDelay = 1.5f;
    public float bubbleDamageScale = 1.5f;

    [Header("Debug / Live State")]
    [SerializeField] private int currentPointCount;
    [SerializeField] private float roundTimer;
    [SerializeField] private bool isCountingTime;

    public EnemyController enemyController;

    // Tracks every currently spawned ATP bubble so old ones can always be cleared cleanly
    private readonly List<GameObject> activeAttackPoints = new List<GameObject>();

    private void Awake()
    {
        if (instance != null) Destroy(this);
        else instance = this;
    }

    private void Start()
    {
        if (roundDuration <= 0f) roundDuration = 10f;
        InitiateNewGame();
    }

    void InitiateNewGame()
    {
        ClearActiveAttackPoints();
        SpawnAttackPoint();
        ActivateTimer();
    }

    public void ClearActiveAttackPoints()
    {
        for (int i = 0; i < activeAttackPoints.Count; i++)
        {
            if (activeAttackPoints[i] != null)
            {
                Destroy(activeAttackPoints[i]);
            }
        }

        activeAttackPoints.Clear();
        currentPointCount = 0;

        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateRemainBallUI(currentPointCount);
        }
    }

    public void DestroyCurrentATP(GameObject atp)
    {
        if (atp == null) return;

        activeAttackPoints.Remove(atp);
        Destroy(atp);

        currentPointCount = activeAttackPoints.Count;
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateRemainBallUI(currentPointCount);
        }

        CheckCurrentSpawnLimit();
    }

    void CheckCurrentSpawnLimit()
    {
        // Deal damage on every bubble hit (drains Guard first, then HP once broken)
        float damage = (PlayerParameter.instance != null) ? PlayerParameter.instance.GetCurrentDamage() : 10f;
        if (GameManager.instance != null && GameManager.instance.enemyHealthscript != null)
        {
            GameManager.instance.enemyHealthscript.TakeDamage(damage);
        }

        if (AudioManager.instance != null)
        {
            AudioManager.instance.Play(1, "hpChangeSfx", false);
        }

        if (currentPointCount <= 0)
        {
            DeactivateTimer();
            InitiateNewGame();
        }
    }

    public void SpawnAttackPoint()
    {
        if (attackPoints.Count == 0 || spawnPoints.Count == 0)
        {
            Debug.LogWarning("[AttackPointManager] Assign attackPoints and spawnPoints in the Inspector.");
            return;
        }

        // Copy valid spawn points and shuffle them so each wave picks unique, varied positions
        List<Transform> candidates = new List<Transform>();
        foreach (Transform sp in spawnPoints)
        {
            if (sp != null && !candidates.Contains(sp))
            {
                candidates.Add(sp);
            }
        }

        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        List<Vector3> usedPositions = new List<Vector3>();
        int targetCount = Mathf.Min(pointCount, candidates.Count);

        for (int i = 0; i < candidates.Count && activeAttackPoints.Count < targetCount; i++)
        {
            Transform sp = candidates[i];

            // Skip any spawn point that overlaps an already-used position
            bool tooClose = false;
            for (int u = 0; u < usedPositions.Count; u++)
            {
                if (Vector3.Distance(sp.position, usedPositions[u]) < minSpawnSpacing)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            GameObject prefab = attackPoints[Random.Range(0, attackPoints.Count)];
            GameObject spawned = Instantiate(prefab, sp.position, prefab.transform.rotation);
            

            activeAttackPoints.Add(spawned);
            usedPositions.Add(sp.position);
        }

        currentPointCount = activeAttackPoints.Count;
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateRemainBallUI(currentPointCount);
        }
    }

    private void Update()
    {
        if (!isCountingTime) return;

        if (roundTimer > 0f)
        {
            roundTimer -= Time.deltaTime;
            if (UIManager.instance != null)
            {
                UIManager.instance.UpdateTimerUI(Mathf.CeilToInt(Mathf.Max(0f, roundTimer)));
            }
        }
        else
        {
            if (EnemyParameter.instance != null && EnemyParameter.instance.enemyController != null)
            {
                EnemyParameter.instance.enemyController.AttackWhenTimeIsOver();
            }

            DeactivateTimer();
            InitiateNewGame();
        }
    }

    void ActivateTimer()
    {
        isCountingTime = true;
        roundTimer = roundDuration;
    }

    void DeactivateTimer()
    {
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateTimerUI(0);
        }
        isCountingTime = false;
        roundTimer = roundDuration;
    }
}