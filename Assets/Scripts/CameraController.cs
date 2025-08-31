using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float MoveSpeed = 10.0f;
    public float ZoomSpeed = 10.0f;

    private Camera mainCamera;

    private static Vector2 GetMovementInput()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");
        return new Vector2(horizontal, vertical);
    }

    private static float GetZoomInput()
    {
        return Input.GetKey(KeyCode.E) ? 1 :
            Input.GetKey(KeyCode.R) ? -1 : 0;
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    private void Update()
    {
        var move = GetMovementInput();
        MoveCameraPosition(move);

        var zoom = GetZoomInput();
        UpdateFieldOfView(zoom);
    }

    private void MoveCameraPosition(Vector2 move)
    {
        transform.position = new Vector3(
            transform.position.x + move.x * MoveSpeed * Time.deltaTime,
            transform.position.y,
            transform.position.z + move.y * MoveSpeed * Time.deltaTime
        );
    }

    private void UpdateFieldOfView(float zoom)
    {
        mainCamera.fieldOfView += zoom * ZoomSpeed * Time.deltaTime;
    }
}