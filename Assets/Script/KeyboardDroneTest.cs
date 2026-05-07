using UnityEngine;

public class KeyboardDroneTest : MonoBehaviour
{
    public float speed = 20f;

    void Update()
    {
        Vector3 move = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) move += transform.forward;
        if (Input.GetKey(KeyCode.S)) move -= transform.forward;
        if (Input.GetKey(KeyCode.A)) move -= transform.right;
        if (Input.GetKey(KeyCode.D)) move += transform.right;
        if (Input.GetKey(KeyCode.E)) move += Vector3.up;
        if (Input.GetKey(KeyCode.Q)) move -= Vector3.up;

        transform.position += move.normalized * speed * Time.deltaTime;

        // Mouse look
        if (Input.GetMouseButton(1))
        {
            float mx = Input.GetAxis("Mouse X") * 2f;
            float my = Input.GetAxis("Mouse Y") * 2f;
            transform.Rotate(Vector3.up, mx, Space.World);
            transform.Rotate(Vector3.right, -my, Space.Self);
        }
    }
}


