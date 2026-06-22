using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterControlMovement : BaseBehaviour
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
        this.Movement();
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

    public void LookAround(Vector2 lookInput)
    {
        if (!GlobalVariables.Instance.SkateboardUsed && !GlobalVariables.Instance.InUI)
        {
            float currentDPI = GlobalVariables.Instance.BaseDPI / 100f;

            if (GlobalVariables.Instance != null && GlobalVariables.Instance.scoopingGun)
            {
                currentDPI *= (GlobalVariables.Instance.ScopeDPI / 100);
            }

            float mouseX = lookInput.x * currentDPI;
            float mouseY = lookInput.y * currentDPI;

            this.xRotation -= mouseY;
            this.xRotation = Mathf.Clamp(this.xRotation, -80f, 80f);

            GlobalVariables.Instance.CurrentCamera.transform.localRotation = Quaternion.Euler(this.xRotation, 0f, 0f);
            this.CharacterController.transform.Rotate(0f, mouseX, 0f);
        }
        else
            if (!GlobalVariables.Instance.InUI)
                GlobalVariables.Instance.CurrentCamera.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);         
    }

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

        Debug.Log("[i] Initiating Inputs");
    }
    private void Look(InputAction.CallbackContext context) => this.LookAround(context.ReadValue<Vector2>());
    private void Movement(InputAction.CallbackContext context) => this.moveInput = context.ReadValue<Vector2>();
    private void Jump(InputAction.CallbackContext _)
    {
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
            GlobalVariables.Instance.CurrentCamera.fieldOfView = PlayerPrefs.GetFloat(Enum_PlayerPrefs.PlayerFOV.ToString(), 90) * 1.1f;
        }
        else
        {
            this.cur_speed = GlobalVariables.Instance.CurrentSpeed;
            GlobalVariables.Instance.CurrentCamera.fieldOfView = PlayerPrefs.GetFloat(Enum_PlayerPrefs.PlayerFOV.ToString(), 90);
        }
    }

    private void Crouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Transform body = this.transform.Find("Main").Find("Body");
            body.localScale = new(1f, body.localScale.y * 0.65f, 1f);

            Transform accesories = this.transform.Find("Accesories");
            accesories.localPosition = new(0f, accesories.localPosition.y - (1f - body.localScale.y), 0f);

            this.CharacterController.height = 1f;
        }
        else
        {
            Transform body = this.transform.Find("Main").Find("Body");

            Transform accesories = this.transform.Find("Accesories");
            accesories.localPosition = new(0f, accesories.localPosition.y + (1f - body.localScale.y), 0f);
        
            body.localScale = new(1f, body.localScale.y / 0.65f, 1f);

            this.CharacterController.height = 2f;
        }
    }
}
