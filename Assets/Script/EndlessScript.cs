using UnityEngine;

public class EndlessRoad : MonoBehaviour
{
    [SerializeField] private Transform nextRoadSegment;      // Next road prefab
    [SerializeField] private float roadLength = 50f;         // Length of this road segment

    private Transform playerCarTransform;                    // Spawned car

    void Start()
    {
        // 🔹 Automatically find the spawned car by tag "PlayerCar"
        if (playerCarTransform == null)
        {
            GameObject car = GameObject.FindWithTag("Player");
            if (car != null)
                playerCarTransform = car.transform;
            else
                Debug.LogWarning("PlayerCar not found! Make sure spawned car has tag 'PlayerCar'");
        }
    }

    void Update()
    {
        if (playerCarTransform == null || nextRoadSegment == null) return;

        // 🔹 Check if player car crossed this road segment
        if (playerCarTransform.position.z > transform.position.z + roadLength)
        {
            // Move next road segment forward
            nextRoadSegment.position = new Vector3(
                nextRoadSegment.position.x,
                nextRoadSegment.position.y,
                transform.position.z + roadLength * 2
            );

            // Swap this road with next segment (for endless effect)
            Transform temp = transform;
            transform.position = nextRoadSegment.position - new Vector3(0, 0, roadLength);
        }
    }

    // Optional: Set spawned car manually if needed
    public void SetPlayerCar(GameObject car)
    {
        if (car != null)
            playerCarTransform = car.transform;
    }
}
