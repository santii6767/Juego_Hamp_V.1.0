using UnityEngine;
using System.Collections;

public class ModoAutomatico : MonoBehaviour
{
    public GameObject[] bloquesColores;
    public bool flag;
    private Coroutine Corrutina_01;

    private IEnumerator CorrutinaRotarAutomatico()
    {
        if (flag == false)
            CambiarRojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        RotarAutomatico();
    }


    public void RotarAutomatico()
    {
        if (flag == false)
        {
            StartCoroutine(CorrutinaRotarAutomatico());
        }
        flag = true;
    }

    public void DetenerCorrutinas()
    {
        StopAllCoroutines();

    }

    public void DetenerUnaCorrutina()
    {
        StopCoroutine(Corrutina_01);
        Corrutina_01 = null;
    }
     
    


    public void CambiarRojo()
    {
        bloquesColores[0].SetActive(true);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }
}
