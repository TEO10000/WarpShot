using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 200f; // grados por segundo
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Movimiento hacia adelante/atrás (W/S)
        float move = moveInput.y * speed;

        // Rotación (A/D)
        float rotation = -moveInput.x * rotationSpeed * Time.fixedDeltaTime;

        // Aplica la rotación
        rb.MoveRotation(rb.rotation + rotation);

        // Aplica el movimiento en la dirección actual del frente del jugador
        Vector2 direction = transform.up * move;
        rb.linearVelocity = direction;
    }

    // Llamado automáticamente por el nuevo sistema Input System
    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}


/*using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Nuevo método compatible con versiones modernas de Unity 6:
        rb.linearVelocity = moveInput * speed;
    }

    // Esta función la llama automáticamente el Player Input (Send Messages)
    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
public class PlayerMove : MonoBehaviour
{
    [SerializeField]
    private float _speed= 5f;
    private Rigidbody2D _rigidbody;
    private Vector2 _movementInput;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }
    
    private void FixedUpdate()
    {
        _rigidbody.velocity = _movementInput *_speed;
        /*Vector2 movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        _rigidbody.MovePosition(_rigidbody.position + movement * Time.fixedDeltaTime * 5f);
        
        
    }
    private void OnMove(InputValue inputValue)
    {
        _movementInput=inputValue.Get<Vector2>();
    }

}
*/