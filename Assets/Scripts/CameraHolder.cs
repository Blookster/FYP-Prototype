using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public GameObject camera;
    public Vector3 viewPoint = new Vector3(0, 1.095f, 0);

    private void Update()
    {
        if (camera.transform.position.y != viewPoint.y)
        {
            camera.transform.position = new Vector3(0, viewPoint.y, 0);
        }
    }

    private void LateUpdate()
    {
        if (camera.transform.position.y != viewPoint.y)
        {
            camera.transform.position = new Vector3(0, viewPoint.y, 0);
        }
    }
}
