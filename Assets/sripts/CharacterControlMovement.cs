using UnityEngine;
using System;


public class CharacterControlMovement : MonoBehaviour
{
    [SerializeField] Camera fpcamera;
    [SerializeField] float speed = 5f;
    [SerializeField] float gravity = 9.81f;
    [SerializeField] float jumpheight = 1f;
    private float fallspeed;
    private CharacterController CharacterController;


    void Start()
    {
        if (!TryGetComponent(out this.CharacterController)) throw new Exception("Player has no CharacterController");
        this.fpcamera.tag = "MainCamera";
    }

    void Update()
    {
        VerticalMovement();
        Lookaround();
        Keybindspressed();
    }

    public void Movement()
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        Vector3 move = forward * Input.GetAxis("Vertical") + right * Input.GetAxis("Horizontal");
        move.Normalize();
        move *= this.speed;

        this.CharacterController.Move(move * Time.deltaTime);
    }

    private float xRotation = 0f;
    public void Lookaround()
    {
        float mouseX = Input.GetAxis("Mouse X") * 400f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * 400f * Time.deltaTime;             
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        fpcamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        this.CharacterController.transform.Rotate(0f, mouseX, 0f);
    }

    public void VerticalMovement()
    {
        if (this.CharacterController.isGrounded)
        {
            this.fallspeed = -1f;
            if (Input.GetButtonDown("Jump")) this.fallspeed = Mathf.Sqrt(2 * this.jumpheight * this.gravity);
        }
        else
        {
            this.fallspeed -= this.gravity * Time.deltaTime;
        }
        this.CharacterController.Move(new Vector3(0, this.fallspeed * Time.deltaTime, 0));
    }
    private void Keybindspressed()
    {
        // Hier ifs kein else if sonst kann man nur shift oder control in einem frame man soll aber beides können
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            speed = 7f;
            fpcamera.fieldOfView = 90;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = 5f;
            fpcamera.fieldOfView = 80;
        }
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            Vector3 characterHeight = this.CharacterController.transform.localScale;
            characterHeight.y /= 2f;
            this.CharacterController.transform.localScale = characterHeight;

            Transform weapon_handle = this.CharacterController.transform.Find("Cube");  // Cube ist die Hand, in der der Player die Waffe hällt. 
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y *= 2f;
            weapon_handle.localScale = handleHeight;
        }
        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            Vector3 characterHeight = this.CharacterController.transform.localScale;
            characterHeight.y *= 2f;
            this.CharacterController.transform.localScale = characterHeight;

            Transform weapon_handle = this.CharacterController.transform.Find("Cube");
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y /= 2f;
            weapon_handle.localScale = handleHeight;
        }
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
        {
            this.Movement();
        }
    }

}
