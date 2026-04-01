using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;



public class CharacterControlMovement : MonoBehaviour
{
    private CharacterController characterController;
    public Camera fpcamera;
    private float moveinput;
    private float turninput;
    private float jumpforce = 1f;
    public float speed = 5f;
    public float gravity = 9.81f;
    private float fallspeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        fpcamera.tag = "MainCamera";
    }

    // Update is called once per frame
    void Update()
    {
        GetInputMovement();
        VerticalMovement();
        Lookaround();
        Keybindspressed();
        Movement();  
    }

   
    public void GetInputMovement()
    {
        moveinput = Input.GetAxis("Vertical");
        turninput = Input.GetAxis("Horizontal");
    }

    public void Movement()
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 move = forward * moveinput + right * turninput;

        move.y = fallspeed;

        move *= speed;

        characterController.Move(move * Time.deltaTime);
    }

    private float xRotation = 0f;
    public void Lookaround()
    {
        float mouseX = Input.GetAxis("Mouse X") * 400f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * 400f * Time.deltaTime;             
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        fpcamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        characterController.transform.Rotate(0f, mouseX, 0f);
    }

    public void VerticalMovement()
    {
        if (characterController.isGrounded)
        {
            fallspeed = -1f;
        }

        if (characterController.isGrounded && Input.GetButtonDown("Jump"))
        {
            fallspeed = Mathf.Sqrt(jumpforce * 2f * gravity);
            
        }
        else
        {
            fallspeed -= gravity*Time.deltaTime;
        }
        
    }
    private void Keybindspressed()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            speed = 7f;
            fpcamera.fieldOfView = 90;
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = 5f;
            fpcamera.fieldOfView = 80;
        }
        else if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            Vector3 characterHeight = characterController.transform.localScale;
            characterHeight.y /= 2f;
            characterController.transform.localScale = characterHeight;

            Transform weapon_handle = characterController.transform.Find("Cube");  // Cube ist die Hand, in der der Player die Waffe hällt. 
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y *= 2f;
            weapon_handle.localScale = handleHeight;
        }
        else if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            Vector3 characterHeight = characterController.transform.localScale;
            characterHeight.y *= 2f;
            characterController.transform.localScale = characterHeight;

            Transform weapon_handle = characterController.transform.Find("Cube");
            Vector3 handleHeight = weapon_handle.localScale;
            handleHeight.y /= 2f;
            weapon_handle.localScale = handleHeight;
        }
    }

}
