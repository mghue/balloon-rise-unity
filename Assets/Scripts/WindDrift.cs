using UnityEngine;

public class WindDrift : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.15f;
    [SerializeField] private float speed = 1.5f;

    private float phase;
    private Vector3 startPosition;

    private void Awake()
    {
        phase = Random.Range(0f, Mathf.PI * 2f);
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.position = startPosition + Vector3.right * (Mathf.Sin(Time.time * speed + phase) * amplitude);
    }
}
