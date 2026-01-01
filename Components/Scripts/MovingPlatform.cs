using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform start, end;

    public float movingSpeed = 2f;

    private Vector3 targetPos;
    public void Start()
    {
        targetPos = end.position;
        transform.position = start.position;
    }
    //start,go->V2_pos(x1,y1,z1) ,end -> V2_pso(x2,y2,z1)
    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            movingSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position,targetPos) < 0.01f)
        {
            if (targetPos == end.position)
            {
                targetPos = start.position;
            }
            else
            {
                targetPos = end.position;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
