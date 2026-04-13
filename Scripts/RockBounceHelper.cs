using UnityEngine;

public class RockBounceHelper : MonoBehaviour
{
    private Rigidbody2D rb;
    private float minHorizontalSpeed = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Solo reacciona a las paredes
        if (!collision.gameObject.name.StartsWith("Wall")) return;

        Vector2 vel = rb.linearVelocity;

        // Si toca pared lateral asegura que siga moviéndose
        if (collision.gameObject.name == "WallLeft" ||
            collision.gameObject.name == "WallRight")
        {
            // Invierte X y mantiene velocidad minima
            float newX = -vel.x;
            if (Mathf.Abs(newX) < minHorizontalSpeed)
                newX = minHorizontalSpeed * Mathf.Sign(newX);

            rb.linearVelocity = new Vector2(newX, vel.y);
        }
    }
}