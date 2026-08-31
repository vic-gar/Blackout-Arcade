using UnityEngine;

public class Salida : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Jugador")) return;

        GestorPartida gestor =
            Object.FindFirstObjectByType<GestorPartida>();

        if (gestor == null) return;

        if (gestor.MisionCumplida)
        {
            gestor.Ganar();
        }
        else
        {
            Debug.Log("Todavía faltan circuitos por activar.");
        }
    }
}