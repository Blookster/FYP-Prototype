using UnityEngine;

public class LockHeadPosition : MonoBehaviour
{
    public GameObject headCamera;
    public Vector3 fixedPosition = new Vector3(0, 1.6f, 0);

    void LateUpdate()
    {
        headCamera.transform.position = fixedPosition;
    }
}
