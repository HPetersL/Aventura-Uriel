using UnityEngine;

public class HogueraSanacion : MonoBehaviour
{
    [Header("Configuración de Sanación")]
    [Tooltip("Tiempo en segundos entre cada sanación de medio corazón")]
    public float tiempoEntreCuras = 0.5f; 
    public AudioClip sonidoSanar;

    private float tiempoUltimaCura;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Time.time >= tiempoUltimaCura + tiempoEntreCuras)
            {
                HealthSystem saludUriel = collision.GetComponent<HealthSystem>();
                
                if (saludUriel != null)
                {
                    bool seCuro = saludUriel.Sanar(1);
                    
                    if (seCuro)
                    {
                        tiempoUltimaCura = Time.time;
                        
                        if (sonidoSanar != null)
                        {
                            AudioSource.PlayClipAtPoint(sonidoSanar, Camera.main.transform.position, 1f);
                        }
                    }
                }
            }
        }
    }
}