using UnityEngine;

public class Collection : MonoBehaviour
{
    public int scoreValue = 1;
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Score.score += scoreValue;
            Destroy(gameObject);
        }
    }
}
