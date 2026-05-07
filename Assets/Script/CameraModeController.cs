using UnityEngine;

public class CameraModeController : MonoBehaviour
{
    public OVRHand rightHand;
    public Transform ovrCameraRig;
    public Transform thirdPersonAnchor;
    public GameObject droneModel;

    private int currentMode = 0;
    private bool wasPinching = false;

    void Start()
    {
        ApplyMode();
    }

    void Update()
    {
        if (RightPinchTap())
        {
            currentMode = (currentMode + 1) % 3;
            ApplyMode();
        }
    }

    bool RightPinchTap()
    {
        if (rightHand == null || !rightHand.IsTracked) return false;
        bool isPinching = rightHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
        bool justTapped = isPinching && !wasPinching;
        wasPinching = isPinching;
        return justTapped;
    }

    void ApplyMode()
    {
        switch (currentMode)
        {
            case 0: // FPV without drone visual
                if (droneModel != null) droneModel.SetActive(false);
                ovrCameraRig.localPosition = new Vector3(0, 1f, 0);
                ovrCameraRig.localRotation = Quaternion.identity;
                Debug.Log("Mode: FPV no cockpit");
                break;

            case 1: // FPV with drone as cockpit
                if (droneModel != null) droneModel.SetActive(true);
                ovrCameraRig.localPosition = new Vector3(0, 0.5f, 0.3f);
                ovrCameraRig.localRotation = Quaternion.identity;
                Debug.Log("Mode: FPV with cockpit");
                break;

            case 2: // 3rd person
                if (droneModel != null) droneModel.SetActive(true);
                ovrCameraRig.localPosition = thirdPersonAnchor.localPosition;
                ovrCameraRig.localRotation = thirdPersonAnchor.localRotation;
                Debug.Log("Mode: 3rd person");
                break;
        }
    }
}


