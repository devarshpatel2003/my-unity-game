using UnityEngine;

public class AutomaticDoor : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;
    public GameObject centerSeal;

    public float openDistance = 1.7f;
    public float openSpeed = 2f;

    private Vector3 leftClosedPosition;
    private Vector3 RightClosedPosition;

    private bool playerNearby = false;

    void Start()
    {
        leftClosedPosition = leftDoor.localPosition;
        RightClosedPosition = rightDoor.localPosition;
    }

    void Update()
    {
        Vector3 leftTarget = playerNearby
            ? leftClosedPosition + Vector3.left * openDistance
            : leftClosedPosition;

        Vector3 rightTarget = playerNearby
            ? RightClosedPosition + Vector3.right * openDistance
            : RightClosedPosition;

        leftDoor.localPosition = Vector3.Lerp(
            leftDoor.localPosition,
            leftTarget,
            Time.deltaTime * openSpeed
        );

        rightDoor.localPosition = Vector3.Lerp(
            rightDoor.localPosition,
            rightTarget,
            Time.deltaTime * openSpeed
        );

        centerSeal.SetActive(!playerNearby);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Player entered Door Trigger!");

        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
