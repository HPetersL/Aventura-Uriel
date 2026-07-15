using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorMenu : MonoBehaviour
{
    public void VolverAlInicio()
    {
        SceneManager.LoadScene("Menu"); 
    }
}