using UnityEngine;

public class Fruit : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -1f)
        {
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.FruitMissed();
            }

            Destroy(gameObject);
        }
    }
}
