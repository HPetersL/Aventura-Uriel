using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalTransicion : MonoBehaviour
{
    public string nombreEscena = "PantallaVictoria"; 
    public AudioClip sonidoPortal;
    public float delayTransicion = 1.2f; // Segundos de pausa dramática

    private bool enTransicion = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !enTransicion)
        {
            StartCoroutine(ViajarPorPortal(collision.gameObject));
        }
    }

    private IEnumerator ViajarPorPortal(GameObject jugador)
    {
        enTransicion = true;

        jugador.SetActive(false);

        if (sonidoPortal != null)
        {
            AudioSource.PlayClipAtPoint(sonidoPortal, Camera.main.transform.position, 1f);
        }

        yield return new WaitForSeconds(delayTransicion);

        SceneManager.LoadScene(nombreEscena);
    }
}