using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public GameObject camera;
    public Vector3 viewPoint = new Vector3(0, 1.095f, 0);

    private void LateUpdate()
    {
        
        camera.transform.position = viewPoint;
        
    }
}
