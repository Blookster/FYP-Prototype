using UnityEngine;

public class FistFollower : MonoBehaviour
{
    [Header("Target VR Controller")]
    public Transform controllerTransform;

    [Header("Target VR Controller Offset")]
    public float posOffset_Y;
    public float posOffest_Z;

    [Header("Locked Fist Scale")]
    public Vector3 customScale = new Vector3(0.01f, 0.01f, 0.01f); // Change this to your preferred size

    [Header("Fist Rotation Offset")]
    public Quaternion rotOffset = new Quaternion(180.0f, 0.0f, 0.0f, 0.0f);

    public Vector3 rotOffsetEuler = new Vector3(180f, 0f, 0f);
    void LateUpdate()
    {
        if (controllerTransform == null)
            return;

        // Match the controller's position.
        transform.position = controllerTransform.position;

        Vector3 pos = new Vector3(transform.position.x, transform.position.y - posOffset_Y, transform.position.z - posOffest_Z);
        transform.position = pos;

        // Match the controller's rotation.
        transform.rotation = controllerTransform.rotation * Quaternion.Euler(rotOffsetEuler);

        // Keep the configured glove scale.
        transform.localScale = customScale;
    }

}