using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject[] fruitPrefabs;
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;
    public float spawnInterval = 1.5f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnFruit), 1f, spawnInterval);
    }

    void SpawnFruit()
    {
        bool spawnLeft = Random.value > 0.5f;
        Transform spawnPoint = spawnLeft ? leftSpawnPoint : rightSpawnPoint;

        GameObject fruit = Instantiate(
            fruitPrefabs[Random.Range(0, fruitPrefabs.Length)],
            spawnPoint.position,
            Quaternion.identity
        );

        Rigidbody rb = fruit.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 direction = spawnLeft ? Vector3.right : Vector3.left;
            Vector3 force = (Vector3.up + direction * 0.5f) * Random.Range(4f, 6f);
            rb.AddForce(force, ForceMode.Impulse);
        }
    }
}
