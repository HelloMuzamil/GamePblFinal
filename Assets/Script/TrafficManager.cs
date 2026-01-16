using System.Collections;
using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    [Header("Lane Positions")]
    [SerializeField] private Transform[] lane;

    [Header("Traffic Prefabs")]
    [SerializeField] private GameObject[] trafficVehicle;

    private CarController carController;

    // 🔹 Runtime me player car assign
    public void SetPlayerCar(GameObject car)
    {
        carController = car.GetComponent<CarController>();
        if (carController == null)
            Debug.LogError("CarController missing on player car!");
    }

    void Start()
    {
        StartCoroutine(TrafficSpawner());
    }

    IEnumerator TrafficSpawner()
    {
        while (true)
        {
            // Safety check
            if (carController == null)
            {
                yield return null;
                continue;
            }

            float speed = carController.CarSpeed();

            // Normalize speed (0–1)
            float t = Mathf.InverseLerp(10f, 60f, speed);

            // Higher speed → shorter wait
            float waitTime = Mathf.Lerp(6f, 2f, t);

            SpawnTrafficVehicle();

            yield return new WaitForSeconds(waitTime);
        }
    }

    void SpawnTrafficVehicle()
    {
        int laneIndex = Random.Range(0, lane.Length);
        int vehicleIndex = Random.Range(0, trafficVehicle.Length);

        // 🔹 Spawn ahead of player, not lane
        Vector3 spawnPos = lane[laneIndex].position;
        spawnPos.z = carController.transform.position.z + 80f; // 80 units ahead of player

        Instantiate(
            trafficVehicle[vehicleIndex],
            spawnPos,
            Quaternion.identity
        );
    }
}
