using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private int index;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(index > CheckPointManager.instance.lastCheckpointIndex)
            {
                CheckPointManager.instance.lastCheckpointIndex = index;
            }
        }
    }
}
