using UnityEngine;

public class Circuito : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            GestorPartida gestor =
                Object.FindFirstObjectByType<GestorPartida>();

            if (gestor != null)
            {
                gestor.ActivarCircuito();
            }

            gameObject.SetActive(false);
        }
    }
}