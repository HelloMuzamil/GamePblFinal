using UnityEngine;

public class RoadCarLoader : MonoBehaviour
{
    public GameObject[] carPrefabs;
    public Transform spawnPoint;

    public CameraFollow cameraFollow;
    public UIManager uiManager;
    public TrafficManager trafficManager;
    public EndlessRoad[] endlessRoads; // sab road pieces

    void Start()
    {
        int selectedCar = PlayerPrefs.GetInt("SelectedCar", 0);

        // 🔥 SPAWN CAR
        GameObject spawnedCar = Instantiate(
            carPrefabs[selectedCar],
            spawnPoint.position,
            spawnPoint.rotation
        );

        // 🔥 PLAYER TAG (VERY IMPORTANT)
        spawnedCar.tag = "PlayerCar";

        // 🔥 CAMERA FOLLOW
        if (cameraFollow != null)
            cameraFollow.SetTarget(spawnedCar.transform);

        // 🔥 UI CONNECT
        if (uiManager != null)
            uiManager.SetCar(spawnedCar);

        // 🔥 TRAFFIC CONNECT
        if (trafficManager != null)
            trafficManager.SetPlayerCar(spawnedCar);

        // 🔥 ENDLESS ROAD CONNECT
        if (endlessRoads != null)
        {
            foreach (EndlessRoad road in endlessRoads)
            {
                road.SetPlayerCar(spawnedCar);
            }
        }
    }
}
