using UnityEngine;

public class S4_MovRotCompuesto : MonoBehaviour
{
    [Header("Movimiento y Dirección")]
    [SerializeField] float velocidad_movimiento = 10f;
    [SerializeField] float distancia_ejes = 2.5f;
    [SerializeField] float anguloMaxGiroRueda = 30f;

    [Header("Velocidad de giro del volante")]
    [SerializeField] float velocidadGiro = 2f;

    [Header("Referencias de Ruedas (opcional)")]
    [SerializeField] Transform ruedaDelanteraIzq;
    [SerializeField] Transform ruedaDelanteraDer;
    [SerializeField] Transform ruedaTraseraIzq;
    [SerializeField] Transform ruedaTraseraDer;

    private float direccionMovimiento = 0f;  
    private float direccionGiro = 0f;        
    private float anguloDireccionActual = 0f;

    void Update()
    {
      
        if (Input.GetKeyDown(KeyCode.W))
        {
            direccionMovimiento = 1f;

          
            direccionGiro = 0f;
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            direccionMovimiento = -1f;

       
            direccionGiro = 0f;
        }

        if (Input.GetKeyDown(KeyCode.A))
            direccionGiro = -1f;

        if (Input.GetKeyDown(KeyCode.D))
            direccionGiro = 1f;

 
        float anguloObjetivo = direccionGiro * anguloMaxGiroRueda;
        anguloDireccionActual = Mathf.Lerp(anguloDireccionActual, anguloObjetivo, Time.deltaTime * velocidadGiro);


        float distancia = direccionMovimiento * velocidad_movimiento * Time.deltaTime;

        if (Mathf.Abs(anguloDireccionActual) > 0.01f)
        {
            float radio = distancia_ejes / Mathf.Sin(Mathf.Deg2Rad * anguloDireccionActual);
            float anguloRotacion = (distancia / radio) * Mathf.Rad2Deg;
            transform.Rotate(0, anguloRotacion, 0);
        }

        transform.Translate(Vector3.forward * distancia);


        RotarRuedas(distancia);
    }

    void RotarRuedas(float distancia)
    {
        float rot = distancia * 360f;

        if (ruedaDelanteraIzq != null)
            ruedaDelanteraIzq.localRotation = Quaternion.Euler(rot, anguloDireccionActual, 0);

        if (ruedaDelanteraDer != null)
            ruedaDelanteraDer.localRotation = Quaternion.Euler(rot, anguloDireccionActual, 0);

        if (ruedaTraseraIzq != null)
            ruedaTraseraIzq.localRotation = Quaternion.Euler(rot, 0, 0);

        if (ruedaTraseraDer != null)
            ruedaTraseraDer.localRotation = Quaternion.Euler(rot, 0, 0);
    }
}
