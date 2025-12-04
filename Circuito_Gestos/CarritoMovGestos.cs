using UnityEngine;

public class CarritoMovGestos : MonoBehaviour
{

    [Header("Velocidad y Giro")]
    public float velocidad_movimiento = 10f;
    public float distancia_ejes = 2.5f; 
    public float anguloMaxGiroRueda = 30f;



    [Header("Ruedas")]
    public Transform ruedaDelanteraIzq;
    public Transform ruedaDelanteraDer;
    public Transform ruedaTraseraIzq;
    public Transform ruedaTraseraDer;
    public Vector3 ejeRotacionRueda = Vector3.right;


    [Header("Referencia a Gestos")]
    public GestoReceiver receiver;

    private float anguloDireccion = 0f;


    void Update()
    {
        float moveInput = 0f;
        float turnInput = 0f;

 
        MapearGestos(ref moveInput, ref turnInput);


        anguloDireccion = turnInput * anguloMaxGiroRueda;
        float distancia = moveInput * velocidad_movimiento * Time.deltaTime;


        MoverYGirarChasis(distancia);

        RotarRuedas(distancia);
    }


private void MapearGestos(ref float moveInput, ref float turnInput)
{
    switch(receiver.gestoActual)
    {
        case "Avanzar":
            moveInput = 1f;
            turnInput = 0f;
            break;

        case "Retroceder":
            moveInput = -1f;
            turnInput = 0f;
            break;

        case "Izquierda":
            moveInput = 0.5f;
            turnInput = -1f;
            break;

        case "Derecha":
            moveInput = 0.5f;
            turnInput = 1f;
            break;

        case "Alto":
        case "stop":
        default:
            moveInput = 0f;
            turnInput = 0f;
            break;
    }


    Debug.Log("Gesto recibido: " + receiver.gestoActual);
}

    private void MoverYGirarChasis(float distancia)
    {

        if(Mathf.Abs(anguloDireccion) > 0.1f)
        {
            float radio = distancia_ejes / Mathf.Sin(Mathf.Deg2Rad * anguloDireccion);
            float anguloRotacion = (distancia / radio) * Mathf.Rad2Deg;
            transform.Rotate(0, anguloRotacion, 0);
        }

        transform.Translate(Vector3.forward * distancia, Space.Self);
    }

    void RotarRuedas(float distancia)
    {

        float rot = distancia * 360f;

        if(ruedaDelanteraIzq != null)
            ruedaDelanteraIzq.localRotation = Quaternion.Euler(rot, anguloDireccion, 0);
        if(ruedaDelanteraDer != null)
            ruedaDelanteraDer.localRotation = Quaternion.Euler(rot, anguloDireccion, 0);

        if(ruedaTraseraIzq != null)
            ruedaTraseraIzq.Rotate(rot * ejeRotacionRueda.x, 0, 0);
        if(ruedaTraseraDer != null)
            ruedaTraseraDer.Rotate(rot * ejeRotacionRueda.x, 0, 0);
    }
}