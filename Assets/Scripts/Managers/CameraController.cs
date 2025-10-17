using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f; // Скорость WASD
    public float dragSpeed = 2f; // Скорость перетаскивания

    private Vector3 dragOrigin;

    void Update()
    {
        // WASD движение
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(horizontal, 0, vertical) * moveSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);

        // Перетаскивание мышью
        if (Input.GetMouseButtonDown(0))
        {
            dragOrigin = Input.mousePosition;
            return;
        }
        if (Input.GetMouseButton(0))
        {
            Vector3 pos = Camera.main.ScreenToViewportPoint(Input.mousePosition - dragOrigin);
            Vector3 moveDrag = new Vector3(-pos.x * dragSpeed, 0, -pos.y * dragSpeed);
            transform.Translate(moveDrag, Space.World);
        }
    }
}