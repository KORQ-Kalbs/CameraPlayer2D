using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;      // player
    public float smoothSpeed = 0.125f;
    public Vector3 offset;        // jarak kamera dari player

    void LateUpdate()
    {
        if (target == null) return;

        // posisi target + offset
        Vector3 desiredPosition = target.position + offset;

        // haluskan gerakan kamera
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // update posisi kamera
        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
    }
}
