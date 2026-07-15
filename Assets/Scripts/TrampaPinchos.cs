using UnityEngine;

public class TrampaDano : MonoBehaviour
{
    [Header("Configuración de Daño")]
    [Tooltip("1 = Medio corazón, 2 = Corazón completo")]
    public int cantidadDano = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            HealthSystem saludUriel = collision.GetComponent<HealthSystem>();
            
            if (saludUriel != null)
            {
                saludUriel.RecibirDano(cantidadDano);
            }
        }
    }
}