using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody rb;
    private Vector2 inputMovimiento;

    public InputActionReference move;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        inputMovimiento = move.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 movimiento = new Vector3(inputMovimiento.x, 0f, inputMovimiento.y);
        rb.linearVelocity = movimiento * velocidad;
    }
}