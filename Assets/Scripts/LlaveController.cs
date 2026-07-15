using UnityEngine;

public class LlaveController : MonoBehaviour
{
    [Header("Conexiones")]
    [Tooltip("Arrastra aquí el objeto visual/sólido de la puerta cerrada")]
    public GameObject puertaBloqueo; 

    [Header("Audio")]
    public AudioClip sonidoRecoger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (sonidoRecoger != null)
            {
                AudioSource.PlayClipAtPoint(sonidoRecoger, Camera.main.transform.position, 1f);
            }

            Debug.Log("La puerta se ha desbloqueado.");

            if (puertaBloqueo != null)
            {
                Destroy(puertaBloqueo);
            }

            Destroy(gameObject);
        }
    }
}