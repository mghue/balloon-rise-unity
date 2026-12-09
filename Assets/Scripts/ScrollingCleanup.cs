using UnityEngine;

public class ScrollingCleanup : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float destroyBelowDistance = 18f;

    public void SetTarget(Transform followTarget)
    {
        target = followTarget;
    }

    private void Update()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        if (target != null && transform.position.y < target.position.y - destroyBelowDistance)
        {
            Destroy(gameObject);
        }
    }
}
