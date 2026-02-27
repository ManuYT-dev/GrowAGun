using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Speed;
    public float JumpForce;
    private bool isGrounded;
    private CapsuleCollider bean_col;
    private Rigidbody bean;
    public Vector3 movement = new(0, 0, 0);
    public Camera camera_current;
    public Camera camera_first_person;
    public Camera camera_third_person;
    public bool sprint_toggled;
    public bool sneak_toggled;

    void Start()
    {
        camera_current = getCamera("First-Person");
        camera_first_person = getCamera("First-Person");
        camera_third_person = getCamera("Third-Person");
        bean = GetComponent<Rigidbody>();
        bean_col = GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        Keybinds();
        float mouseX = Input.GetAxis("Mouse X") * 400f * Time.deltaTime;
        transform.Rotate(0f, mouseX, 0f);
    }

    void FixedUpdate()
    {
        if (isGrounded)
        {
            float moveX = Input.GetAxis("Vertical");
            float moveZ = Input.GetAxis("Horizontal");

            movement = bean.transform.forward * moveX;
            movement += bean.transform.right * moveZ;
            movement *= Speed * Time.fixedDeltaTime;

            Debug.Log($"unten min: {bean_col.bounds.min.y}");
            Debug.Log($"unten max: {bean_col.bounds.max.y}");
        }
        bean.MovePosition(bean.position + movement);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }
    
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && bean_col.bounds.min.y >= collision.collider.bounds.max.y)
            isGrounded = false;
    }

    void Keybinds()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Vector3 v = bean.linearVelocity;
            bean.linearVelocity = v;
            bean.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
                Cursor.lockState = CursorLockMode.None;

            else if (Cursor.lockState == CursorLockMode.None)
                Cursor.lockState = CursorLockMode.Locked;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (!sprint_toggled)
            {
                sprint_toggled = true;
                camera_current.fieldOfView += 10;
                Speed += 2;
            }
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            if (sprint_toggled)
            {
                sprint_toggled = false;
                camera_current.fieldOfView -= 10;
                Speed -= 2;
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            if (!sneak_toggled)
            {
                sneak_toggled = true;
                float bean_min = bean_col.bounds.min.y;

                // Change scale of Bean
                Vector3 temp = bean.transform.localScale;
                temp.y /= 2f;
                bean.transform.localScale = temp;

                // Change position of Bean
                temp = bean.position;                   
                temp.y -= (temp.y - bean_min) / 2;                                
                bean.MovePosition(temp);
                bean_col = GetComponent<CapsuleCollider>();
            }
        }

        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            if (sneak_toggled)
            {
                sneak_toggled = false;
                float bean_min = bean_col.bounds.min.y;
                Debug.Log(bean_min);
                Debug.Log(bean_col.bounds.max.y);

                // Change scale of Bean
                Vector3 temp = bean.transform.localScale;
                temp.y *= 2f;
                bean.transform.localScale = temp;
                if (!isGrounded)
                {
                    temp.y += (temp.y - bean_min) / 2;
                }
                Debug.Log($"unten min: {bean_col.bounds.min.y}");
                Debug.Log($"unten max: {bean_col.bounds.max.y}");
                bean_col = GetComponent<CapsuleCollider>();
            }
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            if (camera_current == getCamera("First-Person"))
            {
                Camera target = getCamera("Third-Person");
                camera_current = target;
                target.enabled = true;
                target.tag = "MainCamera";
                camera_first_person.enabled = false;
                camera_first_person.tag = "Untagged";
            }

            else
            {
                Camera target = getCamera("First-Person");
                camera_current = target;
                target.enabled = true;
                target.tag = "MainCamera";
                camera_third_person.enabled = false;
                camera_third_person.tag = "Untagged";
            }
        }
    }

    Camera getCamera(string name)
    {
        return transform.Find(name).GetComponent<Camera>();
    }
   
}
