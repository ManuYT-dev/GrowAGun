using System;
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
    private float gravity = 9.81f;
    private float fallspeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
       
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
    public void Lookaround()
    {
        float mouseX = Input.GetAxis("Mouse X") * 400f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * 400f * Time.deltaTime;        
        characterController.transform.Rotate(0f, mouseX, 0f);
        fpcamera.transform.Rotate(-mouseY, 0f, 0f);
        if (fpcamera.transform.rotation.x > 90)
        {
            Debug.Log("hallo");
            Quaternion temp = fpcamera.transform.rotation;
            temp.x = 90;
            fpcamera.transform.rotation = temp;
        }
        else if (fpcamera.transform.rotation.x < -90f)
        {
            Debug.Log("hallo");
            Quaternion temp = fpcamera.transform.rotation;
            temp.x = -90f;
            fpcamera.transform.rotation = temp;
        }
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
        else if (Input.GetKeyDown(KeyCode.LeftControl) && characterController.isGrounded)
        {
            Vector3 characterHeight = characterController.transform.localScale;
            characterHeight.y /= 2f;
            characterController.transform.localScale = characterHeight;
        }
        else if (Input.GetKeyUp(KeyCode.LeftControl) && characterController.isGrounded)
        {
            Vector3 characterHeight = characterController.transform.localScale;
            characterHeight.y *= 2f;
            characterController.transform.localScale = characterHeight;
        }
    }

}
