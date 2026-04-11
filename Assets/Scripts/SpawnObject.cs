using System.Collections;
using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    [SerializeField] GameObject Worker;
    [SerializeField] GameObject bluePheromone;


    [SerializeField] public Vector2 spawnPosition;

    [SerializeField] public float workerTimer = 1;

    [SerializeField] public int workerCount = 0;
    [SerializeField] public int maxWorkerCount = 5;

    private void Start()
    {
        StartCoroutine(spawnLivingObject(workerTimer, Worker, spawnPosition));
    }

    public IEnumerator spawnLivingObject(float count, GameObject gameObject, Vector2 spawnPosition)
    {
        yield return new WaitForSeconds(count);

        if (workerCount < maxWorkerCount)
        {
            Instantiate(gameObject, spawnPosition, Quaternion.identity);
            workerCount++;
            StartCoroutine(spawnLivingObject(count, gameObject, spawnPosition));
        }
    }
  
    public IEnumerator spawnNonLivingObject(float count, GameObject gameObject, Vector2 spawnPosition, Quaternion spawnRotation)
    {
        yield return new WaitForSeconds(count);
        Instantiate(gameObject,spawnPosition, spawnRotation);


    }

}
