using UnityEngine;

public class DragFloatingObject : MonoBehaviour
{
    private Rigidbody rb;
    private bool dragging = false;
    private float dragHeight;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Touch или мышь
        bool isDown = Input.GetMouseButtonDown(0);
        bool isHeld = Input.GetMouseButton(0);
        bool isUp   = Input.GetMouseButtonUp(0);

        if (isDown)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    dragging = true;
                    dragHeight = transform.position.y;
                }
            }
        }

        if (dragging && isHeld)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Plane dragPlane = new Plane(Vector3.up, new Vector3(0, dragHeight, 0));

            if (dragPlane.Raycast(ray, out float distance))
            {
                Vector3 point = ray.GetPoint(distance);
                rb.MovePosition(point);
            }
        }

        if (isUp)
        {
            dragging = false;
        }
    }
}
