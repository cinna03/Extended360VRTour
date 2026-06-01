using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLook : MonoBehaviour
{
    float rotationX = 0f;
    float rotationY = 0f;
    public float sensitivity = 2f;

    void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        rotationX += mouseDelta.x * sensitivity * Time.deltaTime * 10f;
        rotationY += mouseDelta.y * sensitivity * Time.deltaTime * 10f;
        rotationY = Mathf.Clamp(rotationY, -90f, 90f);
        transform.rotation = Quaternion.Euler(-rotationY, rotationX, 0f);
    }
}