using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    //funcion para ir a la escena del gameplay
    public void IrGamePlay() 
    {
        SceneManager.LoadScene("GamePlay");
        Debug.Log("He Cambiado de escena");
    }

    public void IrMenu()
    {
        SceneManager.LoadScene("Menu");
        Debug.Log("He Cambiado de escena");
    }

}
