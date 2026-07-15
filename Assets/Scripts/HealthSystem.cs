using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

// Gestiona los puntos de salud, la actualizacion de la interfaz de usuario, 
// y el estado de vida/muerte del personaje principal.
public class HealthSystem : MonoBehaviour
{
    [Header("Estadísticas")]
    public int vidaMaxima = 6;
    private int vidaActual;
    public bool estaMuerto = false; 

    [Header("Interfaz (Canvas)")]
    public Image[] corazones;
    public Sprite corazonLleno;
    public Sprite corazonMedio;
    public Sprite corazonVacio;

    [Header("Sistema de Muerte y Transición")]
    public Transform puntoDeControl;
    public AudioClip sonidoDerrota;
    public Image imagenFadeNegro; 
    public float duracionFade = 1.5f; 

    [Header("Feedback (Game Feel)")]
    public AudioClip sonidoDano;
    private CinemachineImpulseSource generadorTemblor;

    private Rigidbody2D rb; 

    void Start()
    {
        vidaActual = vidaMaxima;
        rb = GetComponent<Rigidbody2D>(); 
        generadorTemblor = GetComponent<CinemachineImpulseSource>(); // Inicializamos el generador de temblor
        
        ActualizarInterfaz();

        if (imagenFadeNegro != null)
        {
            Color c = imagenFadeNegro.color;
            c.a = 0f;
            imagenFadeNegro.color = c;
            imagenFadeNegro.raycastTarget = false; 
        }

        // LOG DE CONSOLA: Inicio de la mision
        Debug.Log("Misión iniciada: Busca la llave.");
    }

    // Reduce la salud del jugador, dispara el Game Feel y verifica si entra en estado de derrota.
    public void RecibirDano(int cantidad)
    {
        if (estaMuerto) return; 

        vidaActual -= cantidad;
        if (vidaActual < 0) vidaActual = 0;

        ActualizarInterfaz();
        
        // Sonido y Temblor de camara por daño al jugador
        if (sonidoDano != null && vidaActual > 0)
        {
            AudioSource.PlayClipAtPoint(sonidoDano, Camera.main.transform.position, 1f);
        }

        if (generadorTemblor != null && vidaActual > 0)
        {
            generadorTemblor.GenerateImpulse(); 
        }

        if (vidaActual == 0)
        {
            Debug.Log("Jugador derrotado. Iniciando respawn en la hoguera...");
            StartCoroutine(SecuenciaMuerte());
        }
    }

    // Corrutina que maneja la transicion cinematica, el bloqueo de fisicas 
    // y el teletransporte seguro del jugador al punto de control.
    private IEnumerator SecuenciaMuerte()
    {
        estaMuerto = true; 

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; 
            rb.constraints = RigidbodyConstraints2D.FreezeAll; 
        }

        if (sonidoDerrota != null)
        {
            AudioSource.PlayClipAtPoint(sonidoDerrota, Camera.main.transform.position, 1f);
        }

        if (imagenFadeNegro != null)
        {
            float tiempo = 0;
            Color colorActual = imagenFadeNegro.color;
            
            while (tiempo < duracionFade)
            {
                tiempo += Time.deltaTime;
                colorActual.a = Mathf.Lerp(0f, 1f, tiempo / duracionFade);
                imagenFadeNegro.color = colorActual;
                yield return null; 
            }
        }
        else
        {
            yield return new WaitForSeconds(duracionFade);
        }

        if (puntoDeControl != null)
        {
            transform.position = puntoDeControl.position;
        }

        Sanar(vidaMaxima);

        if (imagenFadeNegro != null)
        {
            float tiempo = 0;
            Color colorActual = imagenFadeNegro.color;
            
            while (tiempo < duracionFade)
            {
                tiempo += Time.deltaTime;
                colorActual.a = Mathf.Lerp(1f, 0f, tiempo / duracionFade);
                imagenFadeNegro.color = colorActual;
                yield return null;
            }
        }

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation; 
        }

        estaMuerto = false; 
    }

    // Restaura puntos de salud al jugador. Retorna 'true' si hubo curacion efectiva.
    public bool Sanar(int cantidad)
    {
        if (vidaActual >= vidaMaxima) return false; 
        vidaActual += cantidad;
        if (vidaActual > vidaMaxima) vidaActual = vidaMaxima;
        ActualizarInterfaz();
        return true; 
    }

    // Algoritmo que calcula que sprite de corazon (lleno, medio, vacio) 
    // asignar a cada imagen del arreglo en el Canvas.
    private void ActualizarInterfaz()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            int puntosParaLlenar = (i * 2) + 2;
            int puntosParaMedio = (i * 2) + 1;

            if (vidaActual >= puntosParaLlenar) corazones[i].sprite = corazonLleno;
            else if (vidaActual == puntosParaMedio) corazones[i].sprite = corazonMedio;
            else corazones[i].sprite = corazonVacio;
        }
    }
}