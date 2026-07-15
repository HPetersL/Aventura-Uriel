using UnityEngine;
using TMPro;

// Controla la Inteligencia Artificial basica de persecucion, la gestion de daño 
// recibido y el sistema de "Aggro Reset" (retorno a la posicion original).
public class EnemigoFantasma : MonoBehaviour
{
    [Header("Estadísticas")]
    public int vidaMaxima = 3;
    private int vidaActual;
    public int danoAlJugador = 1;
    public float velocidadPersecucion = 1.6f; 

    [Header("Comportamiento e Inteligencia")]
    public float rangoDespertar = 4f; 
    public float rangoOlvido = 10f; 
    
    private bool estaDespierto = false; 
    private Vector2 posicionInicial;

    [Header("Mensajes de Consola")]
    public bool esElFantasmaPrincipal = false;
    private bool mensajeMostrado = false;

    [Header("Interfaz Flotante")]
    public TextMeshProUGUI textoVida; 

    [Header("Recompensas")]
    public GameObject cofreADestruir;
    public AudioClip sonidoMuerte;

    private Transform jugador;
    private float tiempoInmunidad = 0.4f; 
    private float tiempoUltimoGolpe;

    void Start()
    {
        // Guardamos las coordenadas iniciales para la mecanica de Aggro Reset
        vidaActual = vidaMaxima;
        posicionInicial = transform.position; 
        ActualizarUI();

        // Localizacion dinamica del jugador mediante su Tag
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null) jugador = objJugador.transform;
    }

    void Update()
    {
        if (jugador != null)
        {
            // Calculo vectorial de la distancia entre la entidad y el jugador
            float distancia = Vector2.Distance(transform.position, jugador.position);

            if (!estaDespierto)
            {
                // Mecanica de retorno pacifico al punto de origen
                if (Vector2.Distance(transform.position, posicionInicial) > 0.1f)
                {
                    transform.position = Vector2.MoveTowards(transform.position, posicionInicial, velocidadPersecucion * Time.deltaTime);
                }

                // Fase de deteccion y alerta
                if (distancia <= rangoDespertar)
                {
                    estaDespierto = true; 
                    
                    // LOG DE CONSOLA: Ingreso a la sala
                    if (esElFantasmaPrincipal && !mensajeMostrado)
                    {
                        Debug.Log("Derrota al fantasma para conseguir la llave.");
                        mensajeMostrado = true;
                    }
                }
            }
            else 
            {
                // Mecanica de Correa: Pierde el interes si la distancia es extrema
                if (distancia > rangoOlvido)
                {
                    estaDespierto = false; 
                    vidaActual = vidaMaxima; 
                    ActualizarUI();
                }
                else
                {
                    // Algoritmo de persecucion
                    transform.position = Vector2.MoveTowards(transform.position, jugador.position, velocidadPersecucion * Time.deltaTime);
                }
            }
        }
    }

    // Detecta la colision fisica superpuesta para infligir daño al jugador.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            HealthSystem salud = collision.GetComponent<HealthSystem>();
            if (salud != null) salud.RecibirDano(danoAlJugador);
        }
    }

    // Recibe el daño del jugador, con validacion de "Frames de Inmunidad" temporales.
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Ataque") && Time.time >= tiempoUltimoGolpe + tiempoInmunidad)
        {
            RecibirDano(1); 
        }
    }

    private void RecibirDano(int cantidad)
    {
        tiempoUltimoGolpe = Time.time; 
        vidaActual -= cantidad;
        ActualizarUI();

        // Destruccion de la entidad y liberacion de recompensas
        if (vidaActual <= 0)
        {
            if (cofreADestruir != null) Destroy(cofreADestruir);
            if (sonidoMuerte != null) AudioSource.PlayClipAtPoint(sonidoMuerte, Camera.main.transform.position, 1f);
            
            Destroy(gameObject);
        }
    }

    private void ActualizarUI()
    {
        if (textoVida != null) textoVida.text = vidaActual + "/" + vidaMaxima;
    }
}