using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement2 : MonoBehaviour
{
    public float _speed = 3f;
    public float _mouseSensivity = 5f;
    public float _jumpForce = 12f;
    
    private float _horizontalInput;
    private float _forwardInput;

    private float _mouseXInput;
    private float _mouseYInput;

    public Transform cameraTransform;
    private float xRotation = 0f;
    public float minYAngle = -90f;
    public float maxYAngle = 90f;

    private bool _isOnGround = true;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCamera();
        HandleMovement();
        HandleJump();
    }

    private void HandleCamera()
    {
        _mouseXInput = Input.GetAxis("Mouse X") * _mouseSensivity;
        _mouseYInput = Input.GetAxis("Mouse Y") * _mouseSensivity;

        xRotation -= _mouseYInput;
        xRotation = Mathf.Clamp(xRotation, minYAngle, maxYAngle);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        transform.Rotate(Vector3.up * _mouseXInput);
    }

    private void HandleMovement()
    {
        _horizontalInput = Input.GetAxis("Horizontal");
        _forwardInput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * _speed * _forwardInput * Time.deltaTime);
        transform.Translate(Vector3.right * _speed * _horizontalInput * Time.deltaTime);
    }

    private void HandleJump()
    {
        if (Input.GetKey(KeyCode.Space) && _isOnGround)
        {
            rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
            _isOnGround = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isOnGround = true;
        }
    }
}
