using UnityEngine;

public class Fan : MonoBehaviour
{
     

    public float blowForce = 2f;

    private float originalGravity;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            originalGravity = rb.gravityScale;
            rb.gravityScale = 0f;   // disable gravity
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            rb.AddForce(Vector2.up * blowForce, ForceMode2D.Force);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            rb.gravityScale = originalGravity; // restore gravity
        }
    }


}
