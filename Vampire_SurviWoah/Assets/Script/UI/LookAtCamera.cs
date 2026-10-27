using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Vector3 originalScale;
    private Quaternion originalRotation;

    private void Awake()
    {
        originalScale = transform.localScale;
        originalRotation = transform.rotation;
    }

    private void LateUpdate()
    {
        transform.rotation = originalRotation;

        Vector3 fixedScle = originalScale;

        if (transform.parent != null && transform.parent.localScale.x < 0) fixedScle.x = -originalScale.x;

        transform.localScale = fixedScle;
    }
}
