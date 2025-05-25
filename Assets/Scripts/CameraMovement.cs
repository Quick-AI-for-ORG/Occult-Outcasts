using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] float CameraSpeed = 5f; 

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * CameraSpeed * Time.deltaTime;
    }
}
