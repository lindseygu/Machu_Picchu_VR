using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Tooltip("Populated by Parse.cs when XYZ file loads. Order matters.")]
    public List<GameObject> checkpoints = new List<GameObject>();

    [Tooltip("Drone reference for distance calculations.")]
    public Transform drone;

    [Tooltip("Reach radius in meters. 30 ft = 9.144 m.")]
    public float reachRadius = 9.144f;

    public int currentIndex { get; private set; } = 0;
    public bool isFinished { get; private set; } = false;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        if (isFinished || checkpoints == null || checkpoints.Count == 0 || drone == null) return;

        Transform target = checkpoints[currentIndex].transform;
        float dist = Vector3.Distance(drone.position, target.position);

        if (dist <= reachRadius)
        {
            currentIndex++;
            if (currentIndex >= checkpoints.Count)
            {
                isFinished = true;
                currentIndex = checkpoints.Count - 1;
            }
        }
    }

    /// Called from Parse.cs after spawning each sphere.
    public void RegisterCheckpoint(GameObject cp)
    {
        checkpoints.Add(cp);

        if (drone == null) return;

        if (checkpoints.Count == 1)
        {
            drone.position = cp.transform.position;
            drone.rotation = Quaternion.identity;
        }
        else if (checkpoints.Count == 2)
        {
            Vector3 toNext = cp.transform.position - drone.position;
            toNext.y = 0f;
            if (toNext.sqrMagnitude > 0.0001f)
                drone.rotation = Quaternion.LookRotation(toNext.normalized, Vector3.up);
        }
    }

    public Transform GetCurrentCheckpoint()
    {
        if (checkpoints.Count == 0) return null;
        return checkpoints[Mathf.Clamp(currentIndex, 0, checkpoints.Count - 1)].transform;
    }

    public float DistanceToCurrent()
    {
        Transform t = GetCurrentCheckpoint();
        if (t == null || drone == null) return 0f;
        return Vector3.Distance(drone.position, t.position);
    }
}


