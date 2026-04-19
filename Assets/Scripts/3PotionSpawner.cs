using UnityEngine;
using System.Collections;

public class Level3PotionSpawner : MonoBehaviour
{
    public GameObject greenPotionPrefab;
    public GameObject redPotionPrefab;

    public Transform[] potionSpots;

    public float minGreenTime = 1f;
    public float maxGreenTime = 4f;

    void Start()
    {
        for (int i = 0; i < potionSpots.Length; i++)
        {
            StartCoroutine(SpawnGreenThenRed(potionSpots[i]));
        }
    }

    IEnumerator SpawnGreenThenRed(Transform spot)
    {
        GameObject greenPotion = Instantiate(greenPotionPrefab, spot.position, Quaternion.identity);

        float waitTime = Random.Range(minGreenTime, maxGreenTime);
        yield return new WaitForSeconds(waitTime);

        if (greenPotion != null)
        {
            Destroy(greenPotion);
        }

        Instantiate(redPotionPrefab, spot.position, Quaternion.identity);
    }
}