
using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public Transform playerBody;

    public float mouseSensitivity = 100f;
    public float recoilRecoverySpeed = 5f;

    private float xRotation = 0f;
    private float recoilOffset = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        //recoilOffset = Mathf.Lerp(recoilOffset, 0f, 5f * Time.deltaTime);
        recoilOffset = Mathf.Lerp(recoilOffset, 0f, recoilRecoverySpeed * Time.deltaTime);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.localRotation = Quaternion.Euler(xRotation - recoilOffset, 0f, 0f);

        playerBody.Rotate(Vector3.up * mouseX);
    }

    //public void ApplyRecoil(float recoilAmount)
    //{
    //    xRotation -= recoilAmount;
    //    xRotation = Mathf.Clamp(xRotation, -90f, 90f);

    //    transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    //}
    public void ApplyRecoil(float recoilAmount)
    {
        recoilOffset += recoilAmount;
    }
}
