using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MAN_CameraController : MonoBehaviour
{
    private float rotation;
    [SerializeField] float speed;
    private float currentRotation;
    [SerializeField] Image RotationR;
    [SerializeField] Image RotationL;

    // Update is called once per frame
    void Update()
    {
        Rotation();    
    }

    private void Rotation()
    {
        currentRotation += rotation * speed * Time.deltaTime;

        currentRotation = Mathf.Clamp(currentRotation, 0f, 180f);

        transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, currentRotation, transform.localEulerAngles.x);
    }
    public void OnRotation(InputAction.CallbackContext context)
    {
        if (context.ReadValue<float>() == 1)
        {
            RotationR.color = Color.white;
            RotationL.color = Color.gray;

        }
        else if (context.ReadValue<float>() == -1)
        {
            RotationL.color = Color.white;
            RotationR.color = Color.gray;
        }
        else
        {
            RotationR.color = Color.white;
            RotationL.color = Color.white;
            rotation = context.ReadValue<float>();
        }
        rotation = context.ReadValue<float>();

        if (context.canceled)
        {
            rotation = 0f;
        }
    }
}
