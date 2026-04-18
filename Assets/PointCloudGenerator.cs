using UnityEngine;

public class PointCloudGenerator : MonoBehaviour
{
    public int numberOfPoints = 1000; // сколько точек
    public float range = 10f; // радиус генерации
    public GameObject pointPrefab; // префаб для каждой точки (можно просто Sphere маленький)

    void Start()
    {
        for (int i = 0; i < numberOfPoints; i++)
        {
            Vector3 randomPosition = new Vector3(
                Random.Range(-range, range),
                Random.Range(-range, range),
                Random.Range(-range, range)
            );
            Instantiate(pointPrefab, randomPosition, Quaternion.identity, transform);
        }
    }
}