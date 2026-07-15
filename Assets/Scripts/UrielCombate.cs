using System.Collections;
using UnityEngine;

public class UrielCombate : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public GameObject hitboxEspada;
    public float duracionAtaque = 0.2f;
    private bool estaAtacando = false;

    public AudioClip sonidoEspada;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !estaAtacando)
        {
            StartCoroutine(RealizarAtaque());
        }
    }

    private IEnumerator RealizarAtaque()
    {
        estaAtacando = true;

        if (sonidoEspada != null)
        {
            AudioSource.PlayClipAtPoint(sonidoEspada, Camera.main.transform.position, 1f);
        }

        hitboxEspada.SetActive(true);

        yield return new WaitForSeconds(duracionAtaque);

        hitboxEspada.SetActive(false);
        estaAtacando = false;
    }
}