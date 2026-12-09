using UnityEngine;

public class LevelSpawner : MonoBehaviour
{
    [SerializeField] private BalloonController balloon;
    [SerializeField] private GameObject bubblePrefab;
    [SerializeField] private GameObject branchPrefab;
    [SerializeField] private float spawnAheadDistance = 12f;
    [SerializeField] private float verticalSpacing = 2.2f;
    [SerializeField] private float branchChance = 0.42f;
    [SerializeField] private float minX = -7.4f;
    [SerializeField] private float maxX = 7.4f;

    private float nextSpawnY = 2f;

    public void Configure(BalloonController player, GameObject bubble, GameObject branch)
    {
        balloon = player;
        bubblePrefab = bubble;
        branchPrefab = branch;
    }

    private void Update()
    {
        if (balloon == null || balloon.IsBurst)
        {
            return;
        }

        while (nextSpawnY < balloon.transform.position.y + spawnAheadDistance)
        {
            SpawnRow(nextSpawnY);
            nextSpawnY += verticalSpacing;
        }
    }

    private void SpawnRow(float y)
    {
        if (Random.value < branchChance)
        {
            SpawnBranch(y);
        }

        int bubbles = Random.Range(1, 3);
        for (int i = 0; i < bubbles; i++)
        {
            float x = Random.Range(minX + 0.6f, maxX - 0.6f);
            GameObject bubble = Instantiate(bubblePrefab, new Vector3(x, y + Random.Range(-0.35f, 0.35f), 0f), Quaternion.identity);
            bubble.SetActive(true);
        }
    }

    private void SpawnBranch(float y)
    {
        bool fromLeft = Random.value > 0.5f;
        float length = Random.Range(2.4f, 4.9f);
        float x = fromLeft ? minX + length * 0.5f : maxX - length * 0.5f;
        float angle = fromLeft ? Random.Range(-18f, 18f) : Random.Range(162f, 198f);
        GameObject branch = Instantiate(branchPrefab, new Vector3(x, y, 0f), Quaternion.Euler(0f, 0f, angle));
        branch.transform.localScale = new Vector3(length, Random.Range(0.22f, 0.34f), 1f);
        branch.SetActive(true);
    }
}
