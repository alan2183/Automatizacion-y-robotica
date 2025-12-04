using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;

public class GestoReceiver : MonoBehaviour
{
    public string gestoActual = "stop";
    public int puerto = 5051;

    private static GestoReceiver instanciaUnica;
    private UdpClient udpClient;

    void Awake()
    {
        
        if (instanciaUnica != null && instanciaUnica != this)
        {
            Destroy(gameObject);
            return;
        }

        instanciaUnica = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        try
        {
       
            if (udpClient == null)
            {
                udpClient = new UdpClient(puerto);
                Debug.Log("UDP escuchando en puerto: " + puerto);
                udpClient.BeginReceive(ReceiveCallback, null);
            }
        }
        catch (SocketException ex)
        {
            Debug.LogError("⚠ ERROR: El puerto ya está en uso: " + ex.Message);
        }
    }

    private void ReceiveCallback(System.IAsyncResult ar)
    {
        if (udpClient == null) return;

        IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
        byte[] data = udpClient.EndReceive(ar, ref remoteEP);
        string mensaje = Encoding.UTF8.GetString(data);

        gestoActual = mensaje.Trim();  

        udpClient.BeginReceive(ReceiveCallback, null); 
    }

    private void OnApplicationQuit()
    {
        CerrarSocket();
    }

    private void OnDestroy()
    {
        CerrarSocket();
    }

    void CerrarSocket()
    {
        if (udpClient != null)
        {
            udpClient.Close();
            udpClient.Dispose();
            udpClient = null;
            Debug.Log("UDP cerrado correctamente.");
        }
    }
}
