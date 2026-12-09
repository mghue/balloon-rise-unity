using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class AirBubble : MonoBehaviour
{
    [SerializeField] private float airValue = 14f;
    [SerializeField] private float bobSpeed = 2.8f;
    [SerializeField] private float bobAmount = 0.12f;

    private Vector3 startPosition;
    private float phase;

    public float AirValue => airValue;

    private void Awake()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
        startPosition = transform.position;
        phase = Random.value * Mathf.PI * 2f;
    }

    private void Update()
    {
        transform.position = startPosition + Vector3.right * (Mathf.Sin(Time.time * bobSpeed + phase) * bobAmount);
        transform.Rotate(0f, 0f, 40f * Time.deltaTime);
    }

    public void Collect()
    {
        Destroy(gameObject);
    }
}
