using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JefeFinal : MonoBehaviour
{
    // estado Dormido para que no cruce el mapa
    private enum Estado { Dormido, Persiguiendo, Cargando, Atacando, Enfriamiento }
    private Estado estadoActual = Estado.Dormido;

    [Header("Estadísticas")]
    public int vidaMaxima = 16; 
    private int vidaActual;
    public float velocidadPersecucion = 1.8f; 

    [Header("Mecánicas de Combate")]
    public float rangoDespertar = 5f; // Radio de despertar aprox
    public float distanciaAtaque = 1.5f; 
    public float tiempoCarga = 0.6f;     
    public float duracionAtaque = 0.3f;  
    public float cooldownAtaque = 1.0f;  

    [Header("Interfaz Flotante (Corazones)")]
    public Image[] corazones;
    public Sprite corazonLleno;
    public Sprite corazonMedio;
    public Sprite corazonVacio;

    [Header("Referencias")]
    public GameObject armaHitbox; 
    public SpriteRenderer spriteCuerpo; 
    public AudioClip sonidoMuerte;

    [Header("Recompensas")]
    public GameObject portalVictoria;

    private Transform jugador;
    private float tiempoUltimoGolpe;
    private float tiempoInmunidad = 0.3f;

    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarUI();

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null) jugador = objJugador.transform;

        if (armaHitbox != null) armaHitbox.SetActive(false);
    }

    void Update()
    {
        if (jugador == null) return;

        switch (estadoActual)
        {
            case Estado.Dormido:
                // radio de deteccipn
                float distanciaDormido = Vector2.Distance(transform.position, jugador.position);
                if (distanciaDormido <= rangoDespertar)
                {
                    estadoActual = Estado.Persiguiendo;
                }
                break;

            case Estado.Persiguiendo:
                float distanciaAtaqueActual = Vector2.Distance(transform.position, jugador.position);
                
                if (distanciaAtaqueActual > distanciaAtaque)
                {
                    transform.position = Vector2.MoveTowards(transform.position, jugador.position, velocidadPersecucion * Time.deltaTime);
                }
                else
                {
                    StartCoroutine(SecuenciaAtaque());
                }
                break;
        }
    }

    private IEnumerator SecuenciaAtaque()
    {
        estadoActual = Estado.Cargando;
        if (spriteCuerpo != null) spriteCuerpo.color = Color.red;
        yield return new WaitForSeconds(tiempoCarga);

        estadoActual = Estado.Atacando;
        if (spriteCuerpo != null) spriteCuerpo.color = Color.white;
        if (armaHitbox != null) armaHitbox.SetActive(true);
        yield return new WaitForSeconds(duracionAtaque);

        estadoActual = Estado.Enfriamiento;
        if (armaHitbox != null) armaHitbox.SetActive(false);
        yield return new WaitForSeconds(cooldownAtaque);

        estadoActual = Estado.Persiguiendo;
    }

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

        if (spriteCuerpo != null) StartCoroutine(EfectoDanio());

        if (vidaActual <= 0)
        {
            if (portalVictoria != null)
            {
                portalVictoria.transform.SetParent(null); 
                portalVictoria.SetActive(true);
            }

            if (sonidoMuerte != null) AudioSource.PlayClipAtPoint(sonidoMuerte, Camera.main.transform.position, 1f);
            Destroy(gameObject);
        }
    }

    private IEnumerator EfectoDanio()
    {
        Color colorOriginal = spriteCuerpo.color;
        spriteCuerpo.color = Color.white; 
        yield return new WaitForSeconds(0.1f);
        if (estadoActual != Estado.Cargando) spriteCuerpo.color = colorOriginal;
    }

    private void ActualizarUI()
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDespertar);
    }
}