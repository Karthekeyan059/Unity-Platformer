using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public int damage = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HealthManager.instance.TakeDamage(damage);
        }
    }

     

}
