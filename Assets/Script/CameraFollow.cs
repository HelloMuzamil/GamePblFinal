using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float offset = -5f;
    private Transform playerCarTransform;

    // 🔴 ye function pehle nahi tha
    public void SetTarget(Transform target)
    {
        playerCarTransform = target;
    }

    void LateUpdate()
    {
        if (playerCarTransform == null) return;

        Vector3 camerapos = transform.position;
        camerapos.z = playerCarTransform.position.z + offset;
        transform.position = camerapos;
    }
}
