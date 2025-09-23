using UnityEngine;

public class HeadCollisionHandler : MonoBehaviour
{
    public Transform xrRig;             // El XR Origin o XR Rig raíz
    public float pushBackDistance = 0.1f;
    public float smoothSpeed = 10f;     // Velocidad del suavizado

    private Vector3? targetPosition = null;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            SetTargetPosition(other);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            SetTargetPosition(other);
        }
    }

    void Update()
    {
        if (targetPosition.HasValue)
        {
            xrRig.position = Vector3.Lerp(xrRig.position, targetPosition.Value, Time.deltaTime * smoothSpeed);

            // Detener suavizado si ya estamos cerca del destino
            if (Vector3.Distance(xrRig.position, targetPosition.Value) < 0.01f)
            {
                targetPosition = null;
            }
        }
    }

    private void SetTargetPosition(Collider other)
    {
        // Calcula dirección desde el punto más cercano en el collider
        Vector3 closestPoint = other.ClosestPoint(transform.position);
        Vector3 pushDirection = (transform.position - closestPoint).normalized;
        pushDirection.y = 0; // No empujar verticalmente

        // Calcula posición destino
        targetPosition = xrRig.position + pushDirection * pushBackDistance;
    }
}