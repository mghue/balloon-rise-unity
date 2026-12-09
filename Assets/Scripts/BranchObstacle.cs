using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BranchObstacle : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }
}
