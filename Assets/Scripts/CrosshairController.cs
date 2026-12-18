using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    public RectTransform topLine;
    public RectTransform bottomLine;
    public RectTransform leftLine;
    public RectTransform rightLine;

    public float normalGap = 12f;
    public float movementGap = 25f;
    public float shootingGap = 35f;
    public float expandSpeed = 10f;
    private float shootingTimer = 0f;
    public float shootingDuration = 0.15f;

    private float currentGap;
    private bool isShooting;
    public Transform player;

    void Start()
    {
        currentGap = normalGap;
    }

    void Update()
    {
        if (shootingTimer > 0f)
        {
            shootingTimer -= Time.deltaTime;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool isMoving = horizontal != 0 || vertical != 0;

        //if (isMoving)
        //{
        //    currentGap = movementGap;
        //}
        //else
        //{
        //    currentGap = normalGap;
        //}
        float targetGap = isMoving ? movementGap : normalGap;

        if (shootingTimer > 0f)
        {
            targetGap = Mathf.Max(targetGap, shootingGap);
        }

        currentGap = Mathf.Lerp(currentGap, targetGap, expandSpeed * Time.deltaTime);

        topLine.anchoredPosition = Vector2.Lerp(
            topLine.anchoredPosition,
            new Vector2(0, currentGap),
            expandSpeed * Time.deltaTime
        );

        bottomLine.anchoredPosition = Vector2.Lerp(
            bottomLine.anchoredPosition,
            new Vector2(0, -currentGap),
            expandSpeed * Time.deltaTime
        );

        leftLine.anchoredPosition = Vector2.Lerp(
            leftLine.anchoredPosition,
            new Vector2(-currentGap, 0),
            expandSpeed * Time.deltaTime
        );

        rightLine.anchoredPosition = Vector2.Lerp(
            rightLine.anchoredPosition,
            new Vector2(currentGap, 0),
            expandSpeed * Time.deltaTime
        );
    }

    public void OnShoot()
    {
        //currentGap = shootingGap;
        shootingTimer = shootingDuration;
    }
}