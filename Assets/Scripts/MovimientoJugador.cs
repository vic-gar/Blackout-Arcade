using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 4f;
    public float velocidadGiro = 90f;

    private Rigidbody rb;
    private float verticalInput;
    private float horizontalInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        transform.Rotate(
            Vector3.up,
            Time.deltaTime * velocidadGiro * horizontalInput
        );
    }

    void FixedUpdate()
    {
        rb.MovePosition(
            rb.position
            + transform.forward
            * verticalInput
            * velocidad
            * Time.fixedDeltaTime
        );
    }
}