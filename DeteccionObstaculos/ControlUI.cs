using UnityEngine;

public class ControlUI : MonoBehaviour
{
    public GameObject peaton;
    private bool visible = false;

    public void AparecerPeaton()
    {
        if (peaton == null)
        {
            Debug.LogError("No se asigno el objeto Peaton");
            return;
        }

        visible = !visible; // alternar visibilidad
        peaton.SetActive(visible);
    }
}
