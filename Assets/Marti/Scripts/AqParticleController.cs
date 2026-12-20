using System.Collections;
using UnityEngine;

public class AqParticleController : MonoBehaviour
{
    [SerializeField] private Transform firstTarget;
    private PlayerController playerTarget;
    private Vector3 refVelocity;
    [SerializeField] private float smoothTime;
    [SerializeField] private float arrivalThreshold;
    [SerializeField] private float aqAmount;

    void OnEnable()
    {
        playerTarget = FindAnyObjectByType<PlayerController>();
        StartCoroutine(flyCoroutine());
    }

    private IEnumerator flyCoroutine()
    {
        refVelocity = Vector3.zero;

        // Incia la corrutina y espera hasta que esa termine
        yield return flyTo(firstTarget);

        // Repite la corrutina con el nuevo target
        yield return flyTo(playerTarget.transform);

        // Final de la segunda corrutina
        playerTarget.RecoverAq(aqAmount);
        Destroy(gameObject);
    }

    private IEnumerator flyTo(Transform target)
    {
        // Se lee target.position en cada frame por si el objetivo se mueve
        while ((transform.position - target.position).sqrMagnitude > arrivalThreshold * arrivalThreshold) //Se multiplica arrivalThreshold por sí mismo porque usamos sqrMagnitude
        {
            transform.position = Vector3.SmoothDamp(transform.position, target.position, ref refVelocity, smoothTime);

            yield return null;
        }
    }
}
