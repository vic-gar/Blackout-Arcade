using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GestorPartida : MonoBehaviour
{
    public int meta = 3;
    public Renderer salida;

    public Light luzPrincipal;
    public float intensidadRestaurada = 1.5f;

    public TextMeshProUGUI textoCircuitos;
    public TextMeshProUGUI textoMensaje;
    public TextMeshProUGUI textoTiempo;

    public Animator[] personajesAnimators;

    public float tiempoRestante = 120f;

    private int circuitosActivos = 0;
    private bool terminada = false;

    void Start()
    {
        ActualizarTextoCircuitos();
        ActualizarTextoTiempo();

        MostrarMensaje(
            "ENCUENTRA Y REACTIVA LOS 3 CIRCUITOS\n\n" +
            "\n\nY TEN CUIDADO CON LAS DESCARGAS ELÉCTRICAS"
        );
    }

    void Update()
    {
        if (terminada) return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            ActualizarTextoTiempo();
            Perder();
            return;
        }

        ActualizarTextoTiempo();
    }

    public bool MisionCumplida
    {
        get { return circuitosActivos >= meta; }
    }

    public void ActivarCircuito()
    {
        if (terminada) return;

        circuitosActivos++;

        ActualizarTextoCircuitos();

        MostrarMensaje(
            "CIRCUITO ACTIVADO " +
            circuitosActivos +
            "/" +
            meta
        );

        Debug.Log(
            "Circuito activado (" +
            circuitosActivos +
            " de " +
            meta +
            ")"
        );

        if (MisionCumplida)
        {
            Debug.Log("Energía restaurada. Ve a la salida.");

            MostrarMensaje(
                "ENERGÍA RESTAURADA - VE A LA SALIDA"
            );

            if (salida != null)
            {
                salida.material.color = Color.green;
            }

            if (luzPrincipal != null)
            {
                luzPrincipal.intensity = intensidadRestaurada;

                RenderSettings.ambientSkyColor =
                    new Color(0.65f, 0.72f, 0.80f);

                RenderSettings.ambientEquatorColor =
                    new Color(0.55f, 0.60f, 0.68f);

                RenderSettings.ambientGroundColor =
                    new Color(0.35f, 0.38f, 0.42f);
            }
        }
    }

    public void Ganar()
    {
        if (terminada) return;

        terminada = true;

        Debug.Log("¡Ganaste! El arcade volvió a tener energía.");

        MostrarMensaje("HAS RESTAURADO LA ENERGIA");

        foreach (Animator animatorPersonaje in personajesAnimators)
        {
            if (animatorPersonaje != null)
            {
                animatorPersonaje.SetFloat("energia", 1f);
            }
        }

        Invoke("Reiniciar", 3f);
    }

    public void Perder()
    {
        if (terminada) return;

        terminada = true;

        Debug.Log("Perdiste.");

        MostrarMensaje("FALLASTE, INTENTA DE NUEVO");

        Invoke("Reiniciar", 3f);
    }

    void Reiniciar()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    void ActualizarTextoCircuitos()
    {
        if (textoCircuitos != null)
        {
            textoCircuitos.text =
                "CIRCUITOS " +
                circuitosActivos +
                "/" +
                meta;
        }
    }

    void MostrarMensaje(string mensaje)
    {
        if (textoMensaje != null)
        {
            textoMensaje.text = mensaje;

            CancelInvoke("OcultarMensaje");
            Invoke("OcultarMensaje", 3f);
        }
    }

    void OcultarMensaje()
    {
        if (textoMensaje != null)
        {
            textoMensaje.text = "";
        }
    }

    void ActualizarTextoTiempo()
    {
        if (textoTiempo != null)
        {
            int minutos =
                Mathf.FloorToInt(
                    tiempoRestante / 60f
                );

            int segundos =
                Mathf.FloorToInt(
                    tiempoRestante % 60f
                );

            textoTiempo.text =
                minutos.ToString("00") +
                ":" +
                segundos.ToString("00");

            if (tiempoRestante <= 20f)
            {
                textoTiempo.color = Color.red;
            }
            else
            {
                textoTiempo.color = Color.white;
            }
        }
    }
}