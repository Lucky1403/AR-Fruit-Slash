using System.Collections.Generic;
using UnityEngine;

public class SlashGesture : MonoBehaviour
{
    public LineRenderer lineRenderer;
    private List<Vector3> swipePoints = new List<Vector3>();
    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;
        lineRenderer.positionCount = 0;
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchPos = touch.position;
            touchPos.z = 0.3f; // Adjust if needed
            Vector3 worldPos = arCamera.ScreenToWorldPoint(touchPos);

            if (touch.phase == TouchPhase.Began)
            {
                swipePoints.Clear();
                swipePoints.Add(worldPos);
            }
            else if (touch.phase == TouchPhase.Moved)
            {
                swipePoints.Add(worldPos);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                swipePoints.Add(worldPos);
                DrawSlash();
                CheckSlashCollision();
                Invoke(nameof(ClearSlash), 0.3f); // clear after short delay
            }
        }
    }

    void DrawSlash()
    {
        if (swipePoints.Count < 2) return;

        lineRenderer.positionCount = swipePoints.Count;
        lineRenderer.SetPositions(swipePoints.ToArray());
    }

    void ClearSlash()
    {
        lineRenderer.positionCount = 0;
    }

    void CheckSlashCollision()
    {
        for (int i = 0; i < swipePoints.Count - 1; i++)
        {
            Vector3 start = swipePoints[i];
            Vector3 end = swipePoints[i + 1];
            Vector3 direction = end - start;
            float distance = Vector3.Distance(start, end);

            RaycastHit[] hits = Physics.SphereCastAll(start, 0.05f, direction.normalized, distance);

            foreach (var hit in hits)
            {
                if (hit.collider.CompareTag("Fruit"))
                {
                    Destroy(hit.collider.gameObject);
                    // Optional: Play sound, animation, score update
                }
            }
        }
    }
}
