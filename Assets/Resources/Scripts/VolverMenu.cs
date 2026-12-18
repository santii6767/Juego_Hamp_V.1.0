using UnityEngine;
using UnityEngine.SceneManagement;

public class VolverMenu : MonoBehaviour
{

    //funcion para ir a la escena del gameplay
    public void IrGamePlay()
    {
        SceneManager.LoadScene("GamePlay");
        Debug.Log("He Cambiado de escena");
    }




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
