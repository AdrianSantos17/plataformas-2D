using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{
    [Header("Configuración de Audio")]
    public AudioSource sfxSource;   
    public AudioClip sonidoBoton;  

    public void Jugar()
    {
        ReproducirSonido();
        Invoke("CargarSiguienteEscena", 0.2f);
    }

    private void CargarSiguienteEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Salir()
    {
        ReproducirSonido();
        Debug.Log("Salir...");
        Application.Quit();
    }

    public void ReproducirSonido()
    {
        if (sfxSource != null && sonidoBoton != null)
        {
            sfxSource.PlayOneShot(sonidoBoton);
        }
    }
}