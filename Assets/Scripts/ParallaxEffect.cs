using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    private Transform cam;
    [SerializeField]
    private float porcentaje;
    private Vector3 prevPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main.transform;
        prevPos = cam.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 loQueSeHaMovido = cam.position - prevPos;
        transform.Translate(loQueSeHaMovido * porcentaje);
        prevPos = cam.position;
    }
}
