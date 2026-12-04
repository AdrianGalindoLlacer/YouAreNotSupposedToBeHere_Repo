using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MAN_CameraController : MonoBehaviour
{
    private float rotation;
    [SerializeField] float speed;
    private float currentRotation;

    // Update is called once per frame
    void Update()
    {
        Rotation();    
    }

    private void Rotation()
    {
        currentRotation += rotation * speed * Time.deltaTime;

        currentRotation = Mathf.Clamp(currentRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, currentRotation, transform.localEulerAngles.x);
    }
    public void OnRotation(InputAction.CallbackContext context)
    {
        rotation = context.ReadValue<float>();

        if (context.canceled)
        {
            rotation = 0f;
        }
    }
}
