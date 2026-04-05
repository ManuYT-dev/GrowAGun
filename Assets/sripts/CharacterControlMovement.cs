using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class CharacterControlMovement : MonoBehaviour
{
    [SerializeField] float gravity = 9.81f;
    [SerializeField] float default_speed;
    [SerializeField] float jumpheight;
    [SerializeField] float dpi;
    [SerializeField] Camera fpcamera;
    private float fallspeed;
    private float cur_speed;
    private float xRotation = 0f;
    private CharacterController CharacterController;
    private Vector2 lookInput;
    private Vector2 moveInput;

    private void Awake()
    {
        if (!TryGetComponent(out this.CharacterController))
            throw new Exception("Player has no CharacterController");
    }

    void Start()
    {
        this.cur_speed = this.default_speed;
        this.fpcamera.tag = "MainCamera";
    }

    void Update()
    {
        Lookaround();
        VerticalMovement();
        HorizontalMovement();
    }
    
    public void Lookaround()
    {
        float mouseX = this.lookInput.x * this.dpi * Time.deltaTime;
        float mouseY = this.lookInput.y * this.dpi * Time.deltaTime;             
        this.xRotation -= mouseY;
        this.xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        this.fpcamera.transform.localRotation = Quaternion.Euler(this.xRotation, 0f, 0f);
        this.CharacterController.transform.Rotate(0f, mouseX, 0f);
    }

    public void VerticalMovement()
    {
        if (this.CharacterController.isGrounded && this.fallspeed <= 0)
        {
             this.fallspeed = -1f;
        }
        else
        {
            this.fallspeed -= this.gravity * Time.deltaTime;
        }
        Vector3 verticalMove = new(0, this.fallspeed, 0);
        this.CharacterController.Move(verticalMove * Time.deltaTime);
    }

    private void HorizontalMovement()
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        Vector3 move_f = forward * this.moveInput.y;
        Vector3 move_r = right * this.moveInput.x;
        Vector3 move = move_f + move_r;
        move.Normalize();
        move *= this.cur_speed;
        this.CharacterController.Move(move * Time.deltaTime);
    }

    // KEYBINDS

    private void OnLook(InputValue value) => this.lookInput = value.Get<Vector2>();
    private void OnVe(InputValue value) => this.moveInput = value.Get<Vector2>();
    private void OnJump()
    {
        bool actuallyGrounded = this.CharacterController.isGrounded ||
                            Physics.Raycast(transform.position, Vector3.down, 1.1f);
        if (actuallyGrounded)
        {
            this.fallspeed = Mathf.Sqrt(this.jumpheight * 2f * this.gravity);
        }
    }

    private void OnSprint(InputValue value)
    {
        if (value.isPressed)
        {
            this.cur_speed = this.default_speed * 1.4f;
            this.fpcamera.fieldOfView = 90;
        }
        else
        {
            this.cur_speed = this.default_speed;
            this.fpcamera.fieldOfView = 80;
        }
    }

    private void OnCrouch(InputValue value)
    {
        if (value.isPressed)
        {
            Vector3 characterHeight = this.CharacterController.transform.localScale;
            characterHeight.y /= 2f;
            this.CharacterController.transform.localScale = characterHeight;

            Transform weapon_handle = this.CharacterController.transform.Find("Cube");  // Cube ist die Hand, in der der Player die Waffe hällt. 
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y *= 2f;
            weapon_handle.localScale = handleHeight;
        }
        else
        {
            Vector3 characterHeight = this.CharacterController.transform.localScale;
            characterHeight.y *= 2f;
            this.CharacterController.transform.localScale = characterHeight;

            Transform weapon_handle = this.CharacterController.transform.Find("Cube");
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y /= 2f;
            weapon_handle.localScale = handleHeight;
        }
    }
}
