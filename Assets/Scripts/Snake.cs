using UnityEngine;
using System.Collections.Generic;
public class Snake : MonoBehaviour
{
    private Vector2 dir = Vector2.zero;
    private List<Transform> segments = new List<Transform>();
    public int initSize = 3;

    public Transform segmentPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RestartLevel();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            dir = Vector2.up;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            dir = Vector2.down;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            dir = Vector2.left;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            dir = Vector2.right;
        }
    }

    private void FixedUpdate()
    {
        for (int i = segments.Count - 1; i > 0; --i)
        {
            segments[i].position = segments[i - 1].position;
        }

        this.transform.position = new Vector3(
            Mathf.Round(this.transform.position.x) + dir.x,
            Mathf.Round(this.transform.position.y) + dir.y,
            0.0f);
    }

    private void Grow()
    {
        Transform segment = Instantiate(this.segmentPrefab);
        segment.position = segments[segments.Count - 1].position;
        segments.Add(segment);
    }

    private void RestartLevel()
    {
        for (int i = 1; i < segments.Count; i++)
        {
            Destroy(segments[i].gameObject);
        }
        segments.Clear();
        segments.Add(this.transform);

        for (int i = 1; i < this.initSize; i++)
        {
            segments.Add(Instantiate(this.segmentPrefab));
        }
        
        this.transform.position = Vector3.zero;
        dir = Vector2.zero;

        

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Food"))
        {
            Grow();
        }
        else if (other.gameObject.CompareTag("Obstacle"))
        {
            RestartLevel();
        }
    }
}
