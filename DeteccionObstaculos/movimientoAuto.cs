using UnityEngine;

public class movimientoAuto : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 100f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Vertical") * speed * Time.deltaTime;  // W y S
        float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime; // A y D

        rb.MovePosition(rb.position + transform.forward * move);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));
    }
}
