using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Atencion : MonoBehaviour
{
    [SerializeField] private GameObject[] platillo_a_aparecer;
    [SerializeField] private GameObject[] aviso;
    [SerializeField] private GameObject texto_final;
    [SerializeField] private GameObject puerta_abierta;
    [SerializeField] private GameObject puerta_cerrada;
    private Vector3 initialPosition; 
    private Vector3 initialRotation;
    private int indiceActual = 0;
    private Rigidbody rb;
    public int addition;
    private bool tocandoPiso = false;

    [Tooltip("Altura mínima antes de hacer respawn")]
    public float fallThreshold = -10f;

    private void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation.eulerAngles; // Fix: Convert Quaternion to Vector3 using .eulerAngles  
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogWarning("El objeto no tiene un Rigidbody asignado.");
        }
    }

    private void Update()
    {
      
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("mesa" + (indiceActual + addition)))
        {
            // Cambiar color del objeto con tag "indicando"
            GameObject indicandoObj = GameObject.FindGameObjectWithTag("indicando");
            if (indicandoObj != null)
            {
                Renderer renderer = indicandoObj.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Color currentColor = renderer.material.color;
                    Color verde = Color.green;
                    Color amarillo = Color.yellow;
                    Color rojo = Color.red;
                    Color rosa = Color.pink;

                    // Compara colores usando un margen de tolerancia
                    bool esVerde = Approximately(currentColor, verde);
                    bool esAmarillo = Approximately(currentColor, amarillo);
                    bool esRojo = Approximately(currentColor, rojo);
                    bool esRosa = Approximately(currentColor, rosa);

                    if (!esVerde && !esAmarillo && !esRojo)
                    {
                        renderer.material.color = rojo;
                        Debug.Log("Color cambiado a rojo");
                    }
                    else if (esRojo)
                    {
                        Debug.Log("Color cambiado a amarillo");
                        renderer.material.color = amarillo;
                    }
                    else if (esAmarillo)
                    {
                        Debug.Log("Color cambiado a verde");
                         //indiceActual++;
                        renderer.material.color = verde;
                        texto_final.SetActive(true);
                        puerta_abierta.SetActive(true);
                        puerta_cerrada.SetActive(false);
                    } else if (esVerde)
                    {
                        Debug.Log("Color cambiado a rosa");
                        renderer.material.color = rosa;
                        
                    }
                }
            }

            if (platillo_a_aparecer[indiceActual] != null)
            {
                platillo_a_aparecer[indiceActual].SetActive(true);
            }

            aviso[indiceActual].SetActive(false);
            this.gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PISO"))
        {
            // Play sound on collision with "PISO"
            tocandoPiso = true;
            AudioSource audioSource = GetComponent<AudioSource>();

            audioSource.Play();
        StartCoroutine(WaitAndRespawn(3));
        
        }
        if (collision.gameObject.CompareTag("Player"))
        {
                       tocandoPiso = false;
        }
    }
    private IEnumerator WaitAndRespawn(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        if (tocandoPiso)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        if (rb == null) return;
        transform.position = initialPosition;
        transform.rotation = Quaternion.Euler(initialRotation); // Fix: Use Quaternion.Euler to set rotation
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
    }

    // Función auxiliar para comparar colores con tolerancia
    private bool Approximately(Color a, Color b, float tolerance = 0.05f)
    {
        return Mathf.Abs(a.r - b.r) < tolerance &&
               Mathf.Abs(a.g - b.g) < tolerance &&
               Mathf.Abs(a.b - b.b) < tolerance;
    }
}