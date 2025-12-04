using UnityEngine;

public class AutoControl : MonoBehaviour
{
    public float velocidad = 10f;
    public float velocidadGiro = 50f;
    public Transform[] puntosRuta;
    private int indiceActual = 0;

    public float distanciaDeteccion = 20f; // rango del raycast
    public float frenadoSuavidad = 3f; //freno

    private float velocidadActual;
    private bool frenar = false;

    void Start()
    {
        velocidadActual = velocidad;
    }

    void Update()
    {
        if (puntosRuta.Length == 0) return;

        // Movimiento hacia el siguiente punto
        Transform destino = puntosRuta[indiceActual];
        Vector3 direccion = (destino.position - transform.position).normalized;

        // Detección por raycast
        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, transform.forward, out hit, distanciaDeteccion))
        {
            if (hit.collider.CompareTag("Peaton"))
            {
                frenar = true;
            }
            else
            {
                frenar = false;
            }
        }
        else
        {
            frenar = false;
        }

        // Frenado suave
        if (frenar)
            velocidadActual = Mathf.Lerp(velocidadActual, 0, Time.deltaTime * frenadoSuavidad);
        else
            velocidadActual = Mathf.Lerp(velocidadActual, velocidad, Time.deltaTime * frenadoSuavidad);

        // Movimiento 
        transform.position += direccion * velocidadActual * Time.deltaTime;

        // Rotación suave
        Quaternion rotacionDeseada = Quaternion.LookRotation(direccion);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, Time.deltaTime * velocidadGiro * 0.02f);

        // Cambio de punto cuando llega
        if (Vector3.Distance(transform.position, destino.position) < 2f)
        {
            indiceActual = (indiceActual + 1) % puntosRuta.Length;
        }
    }
}
