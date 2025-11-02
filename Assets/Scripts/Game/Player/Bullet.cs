using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Aplica velocidad hacia adelante
        rb.linearVelocity = transform.right * speed;

        // Destruir automáticamente después de cierto tiempo como respaldo
        Destroy(gameObject, lifetime);
    }

    // Si la bala tiene un Collider con "Is Trigger" activado:
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Evita que se destruya al chocar con el jugador o con otras balas
        if (!other.CompareTag("Player") && !other.CompareTag("Bullet"))
        {
            // Aquí puedes aplicar daño, efectos, etc.
            Debug.Log($"La bala impactó con: {other.name}");
            Destroy(gameObject);
        }
    }

    // Si la bala usa colisiones físicas normales:
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player") && !collision.collider.CompareTag("Bullet"))
        {
            Debug.Log($"Impacto con: {collision.collider.name}");
            Destroy(gameObject);
        }
    }

    // Cuando sale del campo de visión de la cámara
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
