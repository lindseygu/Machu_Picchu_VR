using UnityEngine;
using TMPro;

public class WorldLineIndicator : MonoBehaviour
{
    [Tooltip("The drone — line starts here.")]
    public Transform drone;

    [Tooltip("LineRenderer on this GameObject.")]
    public LineRenderer line;

    [Tooltip("Optional distance label that floats at midpoint.")]
    public TextMeshPro distanceLabel;

    [Tooltip("Player's head, for billboarding the label.")]
    public Transform headTransform;

    void LateUpdate()
    {
        var cm = CheckpointManager.Instance;
        if (cm == null || line == null) return;

        if (cm.isFinished)
        {
            line.enabled = false;
            if (distanceLabel != null) distanceLabel.gameObject.SetActive(false);
            return;
        }

        Transform target = cm.GetCurrentCheckpoint();
        if (target == null || drone == null) return;

        line.enabled = true;
        line.positionCount = 2;
        line.SetPosition(0, drone.position);
        line.SetPosition(1, target.position);

        if (distanceLabel != null)
        {
            distanceLabel.gameObject.SetActive(true);

            Vector3 midpoint = (drone.position + target.position) * 0.5f;
            midpoint += Vector3.up * 3f;
            distanceLabel.transform.position = midpoint;

            float feet = cm.DistanceToCurrent() * 3.28084f;
            distanceLabel.text = $"CP {cm.currentIndex + 1}\n{feet:F0} ft";

            if (headTransform != null)
            {
                Vector3 dir = distanceLabel.transform.position - headTransform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f)
                    distanceLabel.transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }
}


