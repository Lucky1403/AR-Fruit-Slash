using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashHandler : MonoBehaviour
{
    public float slashRange = 0.5f;
    public LayerMask fruitLayer;

    public void LeftSlash()
    {
        DoSlash(Vector3.left);
    }

    public void RightSlash()
    {
        DoSlash(Vector3.right);
    }

    void DoSlash(Vector3 direction)
{
    Vector3 origin = Camera.main.transform.position + direction * 0.3f;

    Collider[] hits = Physics.OverlapSphere(origin, slashRange, fruitLayer);

    if (hits.Length == 0)
    {
        Debug.Log("No fruit hit!");
    }

    foreach (Collider hit in hits)
    {
        if (hit.CompareTag("Fruit"))
        {
            Debug.Log("Fruit sliced: " + hit.name);
            FindObjectOfType<GameManager>().AddScore(1);
            Destroy(hit.gameObject);
        }
    }
}
}
