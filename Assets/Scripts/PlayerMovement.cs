
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float speed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 2.5f;
    public float standingHeight = 2f;
    public Transform playerCamera;
    public float standingCameraHeight = 0.65f;
    public float crouchCameraHeight = 0.35f;

    private Vector3 velocity;
    private bool isCrouching = false;

    void Update()
    {
        bool isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = (transform.right * x + transform.forward * z).normalized;

        //isCrouching = Input.GetKey(KeyCode.LeftControl);
        if(Input.GetKey(KeyCode.LeftControl))
        {
            isCrouching = true;
        }
        else if (isCrouching && CanStandUp())
        {
            isCrouching = false;
        }

        if (isCrouching)
        {
            controller.height = crouchHeight;
            controller.center = new Vector3(0f, -0.5f, 0f);

            playerCamera.localPosition = new Vector3(0f, crouchCameraHeight, 0f);
        }
        else
        {
            controller.height = standingHeight;
            controller.center = Vector3.zero;

            playerCamera.localPosition = new Vector3(0f, standingCameraHeight, 0f);
        }

        //float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : speed;
        float currentSpeed = isCrouching ? crouchSpeed :
            Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : speed;

        controller.Move(move * currentSpeed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    //bool CanStandUp()
    //{
    //    float radius = controller.radius;

    //    Vector3 center = transform.position + Vector3.up * standingHeight / 2f;

    //    Vector3 bottom = center + Vector3.up * (radius - 0.05f);
    //    Vector3 top = center = Vector3.up * *(standingHeight - radius);

    //    Collider[] hits = Physics.OverlapCapsule(bottom, top, radius);

    //    foreach(Collider hit in hits)
    //    {
    //        if(hit.transform != transform)
    //        {
    //            return false;
    //        }
    //    }

    //    return true;

    bool CanStandUp()
    {
        float radius = controller.radius;

        Vector3 bottom = transform.position + Vector3.up * radius;
        Vector3 top = transform.position + Vector3.up * (standingHeight - radius);

        Collider[] hits = Physics.OverlapCapsule(bottom, top, radius);

        foreach (Collider hit in hits)
        { 
            if(hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                continue;
            }

            return false;
        }
        return true;
    }
}
