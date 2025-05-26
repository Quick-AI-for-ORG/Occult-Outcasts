using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] Transform Player;
    [SerializeField] float CameraSpeed = 5f; 

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x + CameraSpeed * Time.deltaTime, Player.position.y, -10);
    }
}
