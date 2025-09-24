using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screen : MonoBehaviour
{
    public Transform target;
    public float distance = 10f;
    public float zoomSpeed = 10f;
    public float rotationSpeed = 10f;
    public float panSpeed = 0.5f;

    private float currentX = 0f;
    private float currentY = 0f;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, 0.5f, 50f);

        if (Input.GetMouseButton(1))
        {
            currentX += Input.GetAxis("Mouse X") * rotationSpeed;
            currentY -= Input.GetAxis("Mouse Y") * rotationSpeed;
            currentY = Mathf.Clamp(currentY, -89f, 89f);
        }

        if (Input.GetMouseButton(2))
        {
            Vector3 right = transform.right;
            Vector3 up = transform.up;
            Vector3 panMovement = -right * Input.GetAxis("Mouse X") * panSpeed
                                  - up * Input.GetAxis("Mouse Y") * panSpeed;
            target.position += panMovement;
        }
    }

    void LateUpdate()
    {
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 dir = new Vector3(0, 0, -distance);
        transform.position = target.position + rotation * dir;
        transform.LookAt(target.position);
    }
}
