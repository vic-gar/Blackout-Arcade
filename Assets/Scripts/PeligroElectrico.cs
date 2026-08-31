using UnityEngine;

public class PeligroElectrico : MonoBehaviour
{
    public enum EjeMovimiento
    {
        X,
        Y,
        Z
    }

    public float velocidad = 2f;
    public float alcance = 3f;
    public EjeMovimiento eje = EjeMovimiento.X;

    private Vector3 origen;

    void Start()
    {
        origen = transform.position;
    }

    void Update()
    {
        float desfase =
            Mathf.PingPong(
                Time.time * velocidad,
                alcance * 2f
            ) - alcance;

        if (eje == EjeMovimiento.X)
        {
            transform.position =
                origen + new Vector3(desfase, 0f, 0f);
        }
        else if (eje == EjeMovimiento.Y)
        {
            transform.position =
                origen + new Vector3(0f, desfase, 0f);
        }
        else
        {
            transform.position =
                origen + new Vector3(0f, 0f, desfase);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            GestorPartida gestor =
                Object.FindFirstObjectByType<GestorPartida>();

            if (gestor != null)
            {
                gestor.Perder();
            }
        }
    }
}