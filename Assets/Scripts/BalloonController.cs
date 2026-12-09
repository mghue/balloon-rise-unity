using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class BalloonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float horizontalSpeed = 5.5f;
    [SerializeField] private float baseLift = 3.2f;
    [SerializeField] private float liftPerAir = 0.055f;
    [SerializeField] private float screenPadding = 0.65f;

    [Header("Air")]
    [SerializeField] private float startingAir = 42f;
    [SerializeField] private float airLossPerSecond = 7.5f;
    [SerializeField] private float bubbleAirGain = 14f;
    [SerializeField] private float burstAirLimit = 100f;
    [SerializeField] private float lowAirLimit = 4f;

    private Rigidbody2D body;
    private Camera mainCamera;
    private float air;
    private bool isBurst;

    public float Air01 => Mathf.Clamp01(air / burstAirLimit);
    public float AirAmount => air;
    public bool IsBurst => isBurst;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        air = startingAir;
    }

    private void FixedUpdate()
    {
        if (isBurst)
        {
            return;
        }

        float input = Input.GetAxisRaw("Horizontal");
        float lift = baseLift + air * liftPerAir;
        body.linearVelocity = new Vector2(input * horizontalSpeed, lift);
        ClampToCamera();
    }

    private void Update()
    {
        if (isBurst)
        {
            return;
        }

        air = Mathf.Max(0f, air - airLossPerSecond * Time.deltaTime);
        transform.localScale = Vector3.one * Mathf.Lerp(0.72f, 1.28f, Air01);

        if (air <= lowAirLimit)
        {
            Burst("The balloon ran out of air.");
        }
    }

    public void AddAir(float amount)
    {
        if (isBurst)
        {
            return;
        }

        air += amount;
        if (air >= burstAirLimit)
        {
            Burst("Too much air made the balloon burst.");
        }
    }

    public void Burst(string reason)
    {
        if (isBurst)
        {
            return;
        }

        isBurst = true;
        body.linearVelocity = Vector2.zero;
        body.gravityScale = 1.6f;
        GameManager.Instance.EndGame(reason);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out AirBubble bubble))
        {
            AddAir(bubble.AirValue > 0f ? bubble.AirValue : bubbleAirGain);
            bubble.Collect();
        }
        else if (other.TryGetComponent<BranchObstacle>(out _))
        {
            Burst("A branch popped the balloon.");
        }
    }

    private void ClampToCamera()
    {
        if (mainCamera == null)
        {
            return;
        }

        Vector3 position = transform.position;
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;
        position.x = Mathf.Clamp(position.x, -halfWidth + screenPadding, halfWidth - screenPadding);
        transform.position = position;
    }
}
