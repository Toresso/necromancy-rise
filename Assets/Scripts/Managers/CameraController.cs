using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{
    public Transform pivot;
    public float moveSpeed = 18f;
    public float edgeSize = 12f;     // панорамирование по краям экрана
    public float zoomSpeed = 240f;
    public float rotSpeed = 120f;

    public float minY = 6f;
    public float maxY = 60f;

    private void Reset()
    {
        if (!pivot) pivot = transform;
    }

    private void Update()
    {
        if (!pivot) pivot = transform;
        if (EventSystem.current && EventSystem.current.IsPointerOverGameObject()) { /* игнор ввода над UI */ }

        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        // панорамирование по краю
        var mp = Input.mousePosition;
        if (mp.x <= edgeSize) input.x -= 1;
        else if (mp.x >= Screen.width - edgeSize) input.x += 1;
        if (mp.y <= edgeSize) input.z -= 1;
        else if (mp.y >= Screen.height - edgeSize) input.z += 1;

        Vector3 move = Vector3.ClampMagnitude(input, 1f) * moveSpeed * Time.deltaTime;
        pivot.position += Quaternion.Euler(0, pivot.eulerAngles.y, 0) * move;

        // поворот
        if (Input.GetMouseButton(2)) // средняя кнопка
        {
            float dx = Input.GetAxis("Mouse X");
            pivot.Rotate(0, dx * rotSpeed * Time.deltaTime, 0, Space.World);
        }

        // зум колесиком
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            Vector3 p = pivot.position;
            p.y = Mathf.Clamp(p.y - scroll * zoomSpeed * Time.deltaTime, minY, maxY);
            pivot.position = p;
        }
    }
}
