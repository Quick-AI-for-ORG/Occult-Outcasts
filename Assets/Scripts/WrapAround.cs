using UnityEngine;

public class WrapAround : MonoBehaviour
{
    private Camera mainCamera;
    private float screenLeft, screenRight, screenTop, screenBottom;

    void Start()
    {
        mainCamera = Camera.main;

        float verticalExtent = mainCamera.orthographicSize;
        float horizontalExtent = verticalExtent * Screen.width / Screen.height;

        screenLeft = mainCamera.transform.position.x - horizontalExtent;
        screenRight = mainCamera.transform.position.x + horizontalExtent;
        screenBottom = mainCamera.transform.position.y - verticalExtent;
        screenTop = mainCamera.transform.position.y + verticalExtent;
    }

    void Update()
    {
        Vector3 newPosition = transform.position;

        if (transform.position.x < screenLeft)
            newPosition.x = screenRight;
        else if (transform.position.x > screenRight)
            newPosition.x = screenLeft;

        if (transform.position.y < screenBottom)
            newPosition.y = screenTop;
        else if (transform.position.y > screenTop)
            newPosition.y = screenBottom;

        transform.position = newPosition;
    }
}
