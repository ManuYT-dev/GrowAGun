using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class CharacterControlMovement : MonoBehaviour
{
    private float fallspeed;
    [SerializeField] private float cur_speed;
    private float xRotation = 0f;
    private Vector2 moveInput;
    private CharacterController CharacterController;

    void Start()
    {
        GlobalVariables.Instance.CurrentCamera = GlobalVariables.Instance.FPCamera;
        if (!TryGetComponent(out this.CharacterController))
            throw new Exception("Player has no CharacterController"); 
        this.cur_speed = GlobalVariables.Instance.CurrentSpeed;
        this.AddKeybinds();
    }

    void Update()
    {
        //Debug.Log($"isGrounded: {this.CharacterController.isGrounded} | pos.y: {transform.position.y} | fallspeed: {this.fallspeed}");
        //this.JumpMovement();
        //this.GroundMovement();
        this.Movement();
        this.CamManager();
    }

    public void Instantiate(bool CreateCharacterController = false)
    {
        if (CreateCharacterController && !TryGetComponent(out this.CharacterController))
        {
            this.CharacterController = this.gameObject.AddComponent<CharacterController>();
        }
    }

    //Beide Movements in einem, weil isGrounded machht Fehler beim berechnen wenn zweilmal pro Frame bewegt wird.
    private void Movement()
    {
        this.cur_speed = GlobalVariables.Instance.CurrentSpeed;
        if (this.CharacterController.isGrounded)
        {
            if (this.fallspeed <= 0)
                this.fallspeed = -1f;
        }
        else
        {
            this.fallspeed -= GlobalVariables.Instance.Gravity * Time.deltaTime;
        }

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;
        Vector3 move_f = new Vector3();
        if (GlobalVariables.Instance.SkateboardUsed && this.moveInput.y < 0)
            move_f = forward * Math.Abs(this.moveInput.y);
        else if (GlobalVariables.Instance.SkateboardUsed && this.moveInput.y == 0)
            move_f = forward * 1f;
        else
            move_f = forward * this.moveInput.y;
        Vector3 move_r = new Vector3();
        if (GlobalVariables.Instance.SkateboardUsed)
        {
            this.CharacterController.transform.Rotate(0f, moveInput.x * Time.deltaTime * 50, 0f);
        }
        else
        {
            move_r = right * this.moveInput.x;
        }
        Vector3 move = move_f + move_r;
        move.Normalize();
        move *= this.cur_speed;

        move.y = this.fallspeed;
        this.CharacterController.Move(move*Time.deltaTime);
    }

    public void Lookaround(Vector2 lookInput)
    {
        if (!GlobalVariables.Instance.SkateboardUsed)
        {
            float mouseX = lookInput.x * GlobalVariables.Instance.DPI * Time.deltaTime;
            float mouseY = lookInput.y * GlobalVariables.Instance.DPI * Time.deltaTime;
            this.xRotation -= mouseY;
            this.xRotation = Mathf.Clamp(xRotation, -80f, 80f);
            GlobalVariables.Instance.CurrentCamera.transform.localRotation = Quaternion.Euler(this.xRotation, 0f, 0f);
            this.CharacterController.transform.Rotate(0f, mouseX, 0f);
        }
        else
            GlobalVariables.Instance.CurrentCamera.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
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
            this.fallspeed = Mathf.Sqrt(GlobalVariables.Instance.JumpHeight * 2f * GlobalVariables.Instance.Gravity);
        }
    }

    private void Sprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            this.cur_speed = GlobalVariables.Instance.CurrentSpeed * 1.4f;
            GlobalVariables.Instance.CurrentCamera.fieldOfView = 90;
        }
        else
        {
            this.cur_speed = GlobalVariables.Instance.CurrentSpeed;
            GlobalVariables.Instance.CurrentCamera.fieldOfView = 80;
        }
    }

    private void Crouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector3 characterHeight = this.CharacterController.transform.localScale;
            characterHeight.y /= 2f;
            this.CharacterController.transform.localScale = characterHeight;

            Transform weapon_handle = this.CharacterController.transform.Find("Hand");  // Cube ist die Hand, in der der Player die Waffe h�llt. 
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y *= 2f;
            weapon_handle.localScale = handleHeight;
        }
        else
        {
            Vector3 characterHeight = this.CharacterController.transform.localScale;
            characterHeight.y *= 2f;
            this.CharacterController.transform.localScale = characterHeight;

            Transform weapon_handle = this.CharacterController.transform.Find("Hand");
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y /= 2f;
            weapon_handle.localScale = handleHeight;
        }
    }
    private void CamManager()
    {
        if(GlobalVariables.Instance.SkateboardUsed)
        {
            GlobalVariables.Instance.FPCamera.enabled = false;
            GlobalVariables.Instance.TPCamera.enabled = true;
            GlobalVariables.Instance.CurrentCamera = GlobalVariables.Instance.TPCamera;
        }
        else
        {
            GlobalVariables.Instance.FPCamera.enabled = true;
            GlobalVariables.Instance.TPCamera.enabled = false;
            GlobalVariables.Instance.CurrentCamera = GlobalVariables.Instance.FPCamera;
        }
    }
}
