using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _bulletSpeed = 10f;
    [SerializeField] private float _fireRate = 0.2f; // tiempo entre disparos
    private float _nextFireTime = 0f;

    void Update()
    {
        // Mantén presionada H para disparar continuamente
        if (Input.GetKey(KeyCode.H) && Time.time >= _nextFireTime)
        {
            FireBullet();
            _nextFireTime = Time.time + _fireRate;
        }
    }

    private void FireBullet()
    {
        GameObject bullet = Instantiate(_bulletPrefab, transform.position, transform.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * _bulletSpeed;

        // Agrega el componente que destruye la bala fuera de cámara
        bullet.AddComponent<DestroyOffscreen>();
    }
}

// --- Script auxiliar para eliminar la bala fuera de cámara ---
public class DestroyOffscreen : MonoBehaviour
{
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
