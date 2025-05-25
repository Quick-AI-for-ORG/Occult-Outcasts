using UnityEngine;

public class OutOfBoundsCheck : MonoBehaviour
{
    private Camera MainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 ViewPosition = MainCamera.WorldToViewportPoint(transform.position);
        bool IsOffScreen = ViewPosition.x < 0 || ViewPosition.x > 1;

        if (IsOffScreen)
        {
            var moveScript = GetComponent<PlayerMovement>();
            if (moveScript != null)
            {
                moveScript.enabled = false;
            }
            Debug.Log("YOU DED HEHEHEHEEH");
        }
    }
}
