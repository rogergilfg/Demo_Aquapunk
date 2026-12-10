using UnityEngine;

public class CameraController : MonoBehaviour
{
    [HideInInspector] public Transform target;
    [SerializeField] float smoothTime;
    //[SerializeField] private Vector3 offset;
    private Vector3 camVelocity;
    
    private void Start()
    {

    }

    void FixedUpdate()
    {
        Vector3 targetPos = new Vector3(target.position.x, transform.position.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref camVelocity, smoothTime);
    }

    public void SetTarget(Transform _target)
    {
        target = _target;
    }
}
