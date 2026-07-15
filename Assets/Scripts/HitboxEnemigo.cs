using UnityEngine;

public class HitboxEnemigo : MonoBehaviour
{
    [Tooltip("Cantidad de daño que hace esta arma")]
    public int dano = 2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            HealthSystem salud = collision.GetComponent<HealthSystem>();
            if (salud != null)
            {
                salud.RecibirDano(dano);
            }
        }
    }
}