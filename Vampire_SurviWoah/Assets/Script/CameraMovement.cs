using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] Vector3 offset;


    void Update()
    {
        transform.position = player.position + offset;
    }
}
