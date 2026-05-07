using UnityEngine;
using TMPro;

public class DroneController : MonoBehaviour
{
    public OVRHand rightHand;
    public OVRSkeleton rightSkeleton;
    public OVRHand leftHand;
    public OVRSkeleton leftSkeleton;
    public Transform headTransform;
    public TextMeshProUGUI statusText;
    public Parse parseScript;

    public AudioSource audioSource;
    public AudioSource motorAudio;
    public AudioClip motorClip;
    public AudioClip countdownSound;
    public AudioClip checkpointSound;
    public AudioClip crashSound;
    public AudioClip finishSound;
    public float minMotorPitch = 0.5f;
    public float maxMotorPitch = 2f;

    public float maxSpeed = 12f;
    public float maxTurnSpeed = 60f;
    public float maxVerticalSpeed = 8f;
    public float minHandDistance = 0.2f;
    public float maxHandDistance = 0.7f;
    public float countdownDuration = 3f;
    public float verticalDeadzone = 0.15f;
    public float crashPenaltyDuration = 3f;

    private bool raceStarted = false;
    private bool countdownActive = false;
    private float countdownTimer = 0f;
    private float raceTime = 0f;
    private bool wasPinching = false;
    private int lastCountdownSecond = -1;

    private bool crashed = false;
    private float crashTimer = 0f;
    private Vector3 lastCheckpointPosition;
    private Quaternion lastCheckpointRotation;
    private int currentCheckpointIndex = 0;

    private bool raceFinished = false;

    void Update()
    {
        if (raceFinished)
        {
            UpdateStatusText("FINISHED! Time: " + raceTime.ToString("F2") + "s");
            if (motorAudio != null && motorAudio.isPlaying) motorAudio.Stop();
            return;
        }

        if (!raceStarted && !countdownActive)
        {
            if (LeftPinchTap())
            {
                StartCountdown();
            }
            UpdateStatusText("Pinch left hand to start");
            if (motorAudio != null && motorAudio.isPlaying) motorAudio.Stop();
            return;
        }

        if (countdownActive)
        {
            countdownTimer -= Time.deltaTime;
            int currentSecond = Mathf.CeilToInt(countdownTimer);

            if (currentSecond != lastCountdownSecond && currentSecond > 0)
            {
                if (audioSource != null && countdownSound != null)
                    audioSource.PlayOneShot(countdownSound);
                lastCountdownSecond = currentSecond;
            }

            UpdateStatusText("Starting in: " + currentSecond);
            if (countdownTimer <= 0f)
            {
                countdownActive = false;
                raceStarted = true;
                lastCheckpointPosition = transform.position;
                lastCheckpointRotation = transform.rotation;
            }
            return;
        }

        raceTime += Time.deltaTime;

        if (crashed)
        {
            crashTimer -= Time.deltaTime;
            UpdateStatusText("CRASHED! Wait: " + Mathf.Ceil(crashTimer) + " | Time: " + raceTime.ToString("F2"));
            if (motorAudio != null && motorAudio.isPlaying) motorAudio.Stop();
            if (crashTimer <= 0f)
            {
                crashed = false;
            }
            return;
        }

        UpdateStatusText("Time: " + raceTime.ToString("F2") + "s");
        HandleFlight();
        CheckCheckpoints();
    }

    void StartCountdown()
    {
        countdownActive = true;
        countdownTimer = countdownDuration;
        lastCountdownSecond = -1;
    }

    void UpdateStatusText(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }

    bool LeftPinchTap()
    {
        if (leftHand == null || !leftHand.IsTracked) return false;
        bool isPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
        bool justTapped = isPinching && !wasPinching;
        wasPinching = isPinching;
        return justTapped;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered with: " + other.gameObject.name);
        if (raceStarted && !crashed && !countdownActive && !raceFinished)
        {
            Crash();
        }
    }

    void Crash()
    {
        crashed = true;
        crashTimer = crashPenaltyDuration;
        transform.position = lastCheckpointPosition;
        transform.rotation = lastCheckpointRotation;

        if (audioSource != null && crashSound != null)
            audioSource.PlayOneShot(crashSound);

        Debug.Log("Crashed! Resetting to last checkpoint.");
    }

    void CheckCheckpoints()
    {
        if (parseScript == null) return;

        Vector3 nextCheckpoint = parseScript.GetCheckpointPosition(currentCheckpointIndex);
        if (nextCheckpoint == Vector3.zero) return;

        if (Vector3.Distance(transform.position, nextCheckpoint) < parseScript.checkpointRadius)
        {
            lastCheckpointPosition = nextCheckpoint;
            lastCheckpointRotation = transform.rotation;
            currentCheckpointIndex++;
            Debug.Log("Checkpoint " + currentCheckpointIndex + " reached!");

            if (currentCheckpointIndex >= parseScript.GetCheckpointCount())
            {
                raceFinished = true;
                if (audioSource != null && finishSound != null)
                    audioSource.PlayOneShot(finishSound);
                Debug.Log("RACE FINISHED! Final time: " + raceTime);
            }
            else
            {
                if (audioSource != null && checkpointSound != null)
                    audioSource.PlayOneShot(checkpointSound);
            }
        }
    }

    void HandleFlight()
    {
        if (rightHand == null || !rightHand.IsTracked) return;

        bool isFist = IsFist(rightHand, rightSkeleton);
        bool isStop = IsOpenPalm(rightHand, rightSkeleton);

        Vector3 movement = Vector3.zero;
        float currentSpeed = 0f;

        if (isFist && !isStop)
        {
            float distance = Vector3.Distance(rightHand.transform.position, headTransform.position);
            float t = Mathf.InverseLerp(minHandDistance, maxHandDistance, distance);
            currentSpeed = Mathf.Lerp(0f, maxSpeed, t);
            movement = transform.forward * currentSpeed;
        }

        // Motor sound based on speed
        if (motorAudio != null)
        {
            if (currentSpeed > 0.1f)
            {
                if (!motorAudio.isPlaying && motorClip != null)
                {
                    motorAudio.clip = motorClip;
                    motorAudio.loop = true;
                    motorAudio.Play();
                }
                float speedRatio = currentSpeed / maxSpeed;
                motorAudio.pitch = Mathf.Lerp(minMotorPitch, maxMotorPitch, speedRatio);
            }
            else
            {
                if (motorAudio.isPlaying)
                    motorAudio.Stop();
            }
        }

        if (leftHand != null && leftHand.IsTracked && headTransform != null)
        {
            float heightDiff = leftHand.transform.position.y - headTransform.position.y;
            if (Mathf.Abs(heightDiff) > verticalDeadzone)
            {
                float vertical = Mathf.Clamp(heightDiff, -0.5f, 0.5f) * 2f;
                movement += Vector3.up * vertical * maxVerticalSpeed;
            }
        }

        transform.position += movement * Time.deltaTime;

        if (leftSkeleton != null && leftSkeleton.IsDataValid && leftSkeleton.Bones.Count > 0)
        {
            Vector3 wristPos = leftSkeleton.Bones[(int)OVRSkeleton.BoneId.Hand_WristRoot].Transform.position;
            Vector3 localWrist = headTransform.InverseTransformPoint(wristPos);
            float handX = localWrist.x;

            if (handX < -0.4f)
            {
                float yaw = -maxTurnSpeed * Time.deltaTime;
                transform.Rotate(0, yaw, 0, Space.World);
            }
            else if (handX > 0.05f)
            {
                float yaw = maxTurnSpeed * Time.deltaTime;
                transform.Rotate(0, yaw, 0, Space.World);
            }
        }
    }

    float GetFingerCurl(OVRSkeleton skeleton, OVRSkeleton.BoneId tipBone)
    {
        if (skeleton == null || !skeleton.IsDataValid) return 0f;
        var bones = skeleton.Bones;
        if (bones.Count == 0) return 0f;

        Vector3 wrist = bones[(int)OVRSkeleton.BoneId.Hand_WristRoot].Transform.position;
        Vector3 tip = bones[(int)tipBone].Transform.position;
        float distance = Vector3.Distance(tip, wrist);
        return Mathf.InverseLerp(0.18f, 0.05f, distance);
    }

    bool IsFist(OVRHand hand, OVRSkeleton skeleton)
    {
        if (hand == null || !hand.IsTracked) return false;
        float i = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_IndexTip);
        float m = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_MiddleTip);
        float r = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_RingTip);
        float p = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_PinkyTip);
        return i > 0.6f && m > 0.6f && r > 0.6f && p > 0.6f;
    }

    bool IsOpenPalm(OVRHand hand, OVRSkeleton skeleton)
    {
        if (hand == null || !hand.IsTracked) return false;
        float i = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_IndexTip);
        float m = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_MiddleTip);
        float r = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_RingTip);
        float p = GetFingerCurl(skeleton, OVRSkeleton.BoneId.Hand_PinkyTip);
        return i < 0.3f && m < 0.3f && r < 0.3f && p < 0.3f;
    }
}

