using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    public GameObject[] cars;
    public CameraFollow cameraFollow;

    void Start()
    {
        int index = PlayerPrefs.GetInt("CarIndexValue", 0);

        GameObject playerCar = Instantiate(
            cars[index],
            transform.position,
            Quaternion.identity
        );

        cameraFollow.SetTarget(playerCar.transform);
    }
}
