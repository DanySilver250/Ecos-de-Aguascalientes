using System.Collections;
using UnityEngine;

public class AnimacionSecuencial : MonoBehaviour
{
    [Header("Animadores de las piezas")]
    public Animator pieza1;
    public Animator pieza2;
    public Animator pieza3;
    public Animator pieza4;

    [Header("Duración de cada animación (segundos)")]
    public float duracionAnimacion = 2.0f;

    void Start()
    {
        StartCoroutine(EjecutarAnimaciones());
    }

    IEnumerator EjecutarAnimaciones()
    {
        // Orden personalizado: pieza1 → pieza3 → pieza2 → pieza4

        if (pieza1 != null)
        {
            pieza1.SetTrigger("Play");
            yield return new WaitForSeconds(duracionAnimacion);
        }

        if (pieza3 != null)
        {
            pieza3.SetTrigger("Play");
            yield return new WaitForSeconds(duracionAnimacion);
        }

        if (pieza2 != null)
        {
            pieza2.SetTrigger("Play");
            yield return new WaitForSeconds(duracionAnimacion);
        }

        if (pieza4 != null)
        {
            pieza4.SetTrigger("Play");
            yield return new WaitForSeconds(duracionAnimacion);
        }
    }
}


