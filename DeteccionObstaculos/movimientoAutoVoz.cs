using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class VoiceCarController : MonoBehaviour
{
    public float moveSpeed = 5f;     // velocidad hacia adelante o atras
    public float turnAngle = 90f;    // angulo de giro por comando
    private Rigidbody rb;

    private UdpClient udpClient;
    private Thread receiveThread;
    private string currentCommand = "";
    private bool turning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Configura el receptor UDP
        udpClient = new UdpClient(5005);
        receiveThread = new Thread(ReceiveData);
        receiveThread.IsBackground = true;
        receiveThread.Start();

        Debug.Log("Esperando comandos de voz en puerto 5005...");
    }

    void FixedUpdate()
    {
        // Mover hacia adelante o atrás
        if (currentCommand == "avanza")
        {
            rb.MovePosition(rb.position + transform.forward * moveSpeed * Time.deltaTime);
        }
        else if (currentCommand == "retrocede")
        {
            rb.MovePosition(rb.position - transform.forward * moveSpeed * Time.deltaTime);
        }
        else if (currentCommand == "detente")
        {
         //se detiene 
        }
    }

    void Update()
    {
        // Si el comando fue izquierda o derecha, gira una sola vez a 90°
        if (!turning)
        {
            if (currentCommand == "gira_izquierda")
            {
                StartCoroutine(RotateByAngle(-turnAngle));
            }
            else if (currentCommand == "gira_derecha")
            {
                StartCoroutine(RotateByAngle(turnAngle));
            }
        }
    }

    System.Collections.IEnumerator RotateByAngle(float angle)
    {
        turning = true;

        Quaternion startRot = transform.rotation;
        Quaternion endRot = transform.rotation * Quaternion.Euler(0f, angle, 0f);

        float elapsed = 0f;
        float duration = 0.3f; // duración del giro 

        while (elapsed < duration)
        {
            transform.rotation = Quaternion.Slerp(startRot, endRot, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = endRot;
        turning = false;

        // limpia el comando para evitar que se repita
        currentCommand = "";
    }

    void ReceiveData()
    {
        IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 5005);
        while (true)
        {
            try
            {
                byte[] data = udpClient.Receive(ref remoteEP);
                currentCommand = Encoding.UTF8.GetString(data).Trim().ToLower();
                Debug.Log("Comando recibido: " + currentCommand);
            }
            catch (System.Exception e)
            {
                Debug.LogError(e.ToString());
            }
        }
    }

    void OnApplicationQuit()
    {
        if (receiveThread != null) receiveThread.Abort();
        if (udpClient != null) udpClient.Close();
    }
}
