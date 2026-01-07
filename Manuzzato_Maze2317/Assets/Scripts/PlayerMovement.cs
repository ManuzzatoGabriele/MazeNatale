using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Vector3 MovementInput;
    private Vector2 MouseInput;
    private float xRot;
    private bool IsOnGround = true;
    private float headbobTimer;
    private float originalCameraY;
    private float stepTimer = 0f;

    [Header("Movement")]
    [SerializeField] private Rigidbody PlayerBody;
    [SerializeField] private Transform PlayerCamera;
    [Space]
    [SerializeField] private float Speed;
    [SerializeField] private float Sensitivity;
    [SerializeField] private float JumpForce;

    [Header("Headbob")]
    [SerializeField] private float headbobSpeed = 10f;
    [SerializeField] private float headbobAmount = 0.05f;

    [Header("Footstep Sound")]
    [SerializeField] private AudioSource audioSource; 
    [SerializeField] private AudioClip footstepSound; 
    [SerializeField] private float stepDelay = 0.5f; 


    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (PlayerCamera != null)
        {
            originalCameraY = PlayerCamera.localPosition.y;
        }
    }

    void Update()
    {
        MovementInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        MouseInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        MovePlayer();
        MoveCamera();

        if (PlayerBody.velocity.magnitude > 0.1f && IsOnGround)
        {
            ApplyHeadbob();
            HandleFootsteps();
        }
        else
            ResetHeadbob();
    }

    private void MovePlayer()
    {
        Vector3 MoveVector = transform.TransformDirection(MovementInput) * Speed;
        PlayerBody.velocity = new Vector3(MoveVector.x, PlayerBody.velocity.y, MoveVector.z);

        if (Input.GetKeyDown(KeyCode.Space) && IsOnGround == true)
        {
            PlayerBody.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            IsOnGround = false;
        }
    }

    private void MoveCamera()
    {
        xRot -= MouseInput.y * Sensitivity;

        transform.Rotate(0f, MouseInput.x * Sensitivity, 0f);
        PlayerCamera.transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
    }

    private void ApplyHeadbob()
    {
        headbobTimer += Time.deltaTime * headbobSpeed;

        float bobOffset = Mathf.Sin(headbobTimer) * headbobAmount;

        Vector3 currentPos = PlayerCamera.localPosition;
        PlayerCamera.localPosition = new Vector3(
            currentPos.x,
            originalCameraY + bobOffset,
            currentPos.z
        );
    }


    private void ResetHeadbob()
    {
        Vector3 currentPos = PlayerCamera.localPosition;
        Vector3 targetPos = new Vector3(currentPos.x, originalCameraY, currentPos.z);

        PlayerCamera.localPosition = Vector3.Lerp(currentPos, targetPos, Time.deltaTime * 8f);
    }

    private void HandleFootsteps()
    {
        stepTimer += Time.deltaTime;

        if (stepTimer >= stepDelay)
        {
            PlayFootstepSound();
            stepTimer = 0f; 
        }
    }

    private void PlayFootstepSound()
    {
        audioSource.PlayOneShot(footstepSound, 1f);
    }



    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsOnGround = true;
        }
    }
}
