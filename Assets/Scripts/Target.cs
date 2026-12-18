using UnityEngine;
using System.Collections;

public class Target : MonoBehaviour
{
    public int health = 3;
    public Renderer targetRenderer;
    private Color originalColor;

    public float moveDistance = 2f;
    public float moveSpeed = 2f;

    private Vector3 startPosition;
    private bool movingRight = true;

    void Start()
    {

        startPosition = transform.position;
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
            Debug.Log(gameObject.name + " Renderer: " + targetRenderer);
        }

        originalColor = targetRenderer.material.color;
    }

    public void Hit()
    {
        health--;
        ScoreManager.instance.AddHit();
        //ScoreManager.instance.UpdateAccuracy();

        ScoreManager.instance.AddScore(10);

        StartCoroutine(FlashTarget());

        Debug.Log("Target Health: " + health);

        if (health <= 0)
        {
            targetRenderer.enabled = false;
            GetComponent<Collider>().enabled = false;

            //Destroy(gameObject);
            StartCoroutine(RespawnTarget());
        }
    }

    IEnumerator FlashTarget()
    {
        targetRenderer.material.color = Color.red;

        yield return new WaitForSeconds(0.15f);

        targetRenderer.material.color = originalColor;
    }

    IEnumerator RespawnTarget()
    {
        yield return new WaitForSeconds(3f);

        health = 3;
        targetRenderer.enabled = true;
        GetComponent<Collider>().enabled = true;
    }

    void Update()
    {
        Vector3 leftPostion = startPosition + Vector3.left * moveDistance;
        Vector3 rightPosition = startPosition + Vector3.right * moveDistance;

        Vector3 targetPosition = movingRight ? rightPosition : leftPostion;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            movingRight = !movingRight;
        }
    }
}