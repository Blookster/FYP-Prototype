using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public GameObject camera;
    Vector3 viewPoint = new Vector3(0, 1.5f, 0);

    private void Update()
    {
        camera.transform.position = viewPoint;
    }
}
