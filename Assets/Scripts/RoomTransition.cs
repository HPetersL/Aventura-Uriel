using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RoomTransition : MonoBehaviour
{
    [Header("Coordenadas de Destino")]
    public Vector2 posicionUrielSalida; 
    public Vector3 posicionCamaraNueva; 

    [Header("Efecto Visual")]
    public Image fadeScreen; 
    public float velocidadFade = 2f;

    [Header("Audio")]
    public AudioClip sonidoTransicion;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (sonidoTransicion != null)
            {
                AudioSource.PlayClipAtPoint(sonidoTransicion, Camera.main.transform.position, 1f);
            }

            StartCoroutine(Transicion(collision.transform));
        }
    }

    private IEnumerator Transicion(Transform jugador)
    {
        Color c = fadeScreen.color;
        while (c.a < 1f)
        {
            c.a += Time.deltaTime * velocidadFade;
            fadeScreen.color = c;
            yield return null;
        }

        jugador.position = posicionUrielSalida;
        Camera.main.transform.position = new Vector3(posicionCamaraNueva.x, posicionCamaraNueva.y, Camera.main.transform.position.z);

        while (c.a > 0f)
        {
            c.a -= Time.deltaTime * velocidadFade;
            fadeScreen.color = c;
            yield return null;
        }
    }
}