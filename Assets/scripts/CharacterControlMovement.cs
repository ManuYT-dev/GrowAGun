using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class CharacterControlMovement : MonoBehaviour
{
    [SerializeField] float gravity = 9.81f;
    [SerializeField] float default_speed = 5;
    [SerializeField] float jumpheight = 3;
    [SerializeField] float dpi = 15;
    [SerializeField] Camera fpcamera;

    private float fallspeed;
    private float cur_speed;
    private float xRotation = 0f;
    private Vector2 moveInput;
    private CharacterController CharacterController;
    private Renderer Renderer;
    

    private void Awake()
    {
        if (!TryGetComponent(out this.CharacterController))
            throw new Exception("Player has no CharacterController");
        if (!TryGetComponent(out this.Renderer))
            throw new Exception("Player has no Renderer");
    }

    void Start()
    {
        this.cur_speed = this.default_speed;
        this.fpcamera.tag = "MainCamera";
        this.AddKeybinds();
    }

    void Update()
    {
        Debug.Log($"isGrounded: {this.CharacterController.isGrounded} | pos.y: {transform.position.y} | fallspeed: {this.fallspeed}");
        //this.JumpMovement();
        //this.GroundMovement();
        this.Movement();
    }

    //Beide Movements in einem, weil isGrounded machht Fehler beim berechnen wenn zweilmal pro Frame bewegt wird.
    private void Movement()
    {
        if (this.CharacterController.isGrounded)
        {
            if (this.fallspeed <= 0)
                this.fallspeed = -1f;
        }
        else
        {
            this.fallspeed -= this.gravity * Time.deltaTime;
        }

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        Vector3 move_f = forward * this.moveInput.y;
        Vector3 move_r = right * this.moveInput.x;
        Vector3 move = move_f + move_r;
        move.Normalize();
        move *= this.cur_speed;

        move.y = this.fallspeed;
        this.CharacterController.Move(move*Time.deltaTime);
    }

    public void Lookaround(Vector2 lookInput)
    {
        float mouseX = lookInput.x * this.dpi * Time.deltaTime;
        float mouseY = lookInput.y * this.dpi * Time.deltaTime;             
        this.xRotation -= mouseY;
        this.xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        this.fpcamera.transform.localRotation = Quaternion.Euler(this.xRotation, 0f, 0f);
        this.CharacterController.transform.Rotate(0f, mouseX, 0f);
    }

    //public void JumpMovement()
    //{

    //    if (this.CharacterController.isGrounded)
    //    {
    //        if (this.fallspeed<=0) 
    //        this.fallspeed = -20f;
    //    }
    //    else
    //    {
    //        this.fallspeed -= this.gravity * Time.deltaTime;
    //    }
    //    Vector3 verticalMove = new(0, this.fallspeed, 0);
    //    this.CharacterController.Move(verticalMove * Time.deltaTime);
    //}

    //private void GroundMovement()
    //{
    //    Vector3 forward = transform.forward;
    //    Vector3 right = transform.right;

    //    forward.y = 0f;
    //    right.y = 0f;

    //    Vector3 move_f = forward * this.moveInput.y;
    //    Vector3 move_r = right * this.moveInput.x;
    //    Vector3 move = move_f + move_r;
    //    move.Normalize();
    //    move *= this.cur_speed;
    //    this.CharacterController.Move(move * Time.deltaTime);
    //}

    // KEYBINDS
    private void AddKeybinds()
    {
        InputHandler.Player.Look.performed += this.Look;
        InputHandler.Player.Look.canceled += this.Look;
        InputHandler.Player.Move.performed += this.Movement;
        InputHandler.Player.Move.canceled += this.Movement;
        InputHandler.Player.Jump.performed += this.Jump;
        InputHandler.Player.Crouch.performed += this.Crouch;
        InputHandler.Player.Crouch.canceled += this.Crouch;
        InputHandler.Player.Sprint.performed += this.Sprint;
        InputHandler.Player.Sprint.canceled += this.Sprint;
    }
    private void Look(InputAction.CallbackContext context) => this.Lookaround(context.ReadValue<Vector2>());
    private void Movement(InputAction.CallbackContext context) => this.moveInput = context.ReadValue<Vector2>();
    private void Jump(InputAction.CallbackContext _)
    {
        Debug.Log($"isGrounded: {this.CharacterController.isGrounded} | fallspeed: {this.fallspeed}");
        if (this.CharacterController.isGrounded)
        {
            this.fallspeed = Mathf.Sqrt(this.jumpheight * 2f * this.gravity);
        }
    }

    private void Sprint(InputAction.CallbackContext context)
    {
        if (context.performed)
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

    private void Crouch(InputAction.CallbackContext context)
    {
        if (context.performed)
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
