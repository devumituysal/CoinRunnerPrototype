using UnityEngine;

public class RandomScenePositioner : MonoBehaviour
{
    [SerializeField] private Transform[] objectsToPosition;
    [SerializeField] private Transform player;

    [SerializeField] private float minX = -7.2f;
    [SerializeField] private float maxX = 7.2f;
    [SerializeField] private float minY = -3.4f;
    [SerializeField] private float maxY = 3.4f;

    [SerializeField] private float minDistanceFromPlayer = 1.5f;

    private void Start()
    {
        PositionObjectsRandomly();
    }

    private void PositionObjectsRandomly()
    {
        foreach (Transform objectTransform in objectsToPosition)
        {
            objectTransform.position = GetRandomPositionAwayFromPlayer();
        }
    }

    private Vector3 GetRandomPositionAwayFromPlayer()
    {
        Vector3 randomPosition;
        int safetyCounter = 0;

        do
        {
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);

            randomPosition = new Vector3(randomX, randomY, 0f);
            safetyCounter++;
        }
        while (Vector3.Distance(randomPosition, player.position) < minDistanceFromPlayer && safetyCounter < 50);

        return randomPosition;
    }
}