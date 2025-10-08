using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    private Camera cam;
    public float zoomSpeed = 2f;       // kecepatan zoom
    public float minZoom = 1f;         // batas paling dekat
    public float maxZoom = 5f;        // batas paling jauh

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        // zoom pakai scroll wheel (mouse)
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0.0f)
        {
            cam.orthographicSize -= scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }

        // contoh tambahan: tombol keyboard +/-
        if (Input.GetKey(KeyCode.Equals)) // tombol "=" (plus)
        {
            cam.orthographicSize -= zoomSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.Minus)) // tombol "-"
        {
            cam.orthographicSize += zoomSpeed * Time.deltaTime;
        }

        // clamp lagi biar aman
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
    }
}
