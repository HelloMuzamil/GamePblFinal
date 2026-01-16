using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI scoreText;



Transform carTransform;
    Rigidbody carRb;

    float distance;
    float score;
    Vector3 lastPos;

    // 🔴 RoadCarLoader se call hota hai
    public void SetCar(GameObject car)
    {
        carTransform = car.transform;
        carRb = car.GetComponent<Rigidbody>();

        lastPos = carTransform.position;

        Debug.Log("UI CONNECTED WITH: " + car.name);
    }

    void Update()
    {
        if (carTransform == null || carRb == null) return;

        // SPEED (using correct Rigidbody property)
        float speed = Vector3.Distance(carTransform.position, lastPos) / Time.deltaTime;
        speedText.text = Mathf.RoundToInt(speed * 3.6f) + " km/h";

        // DISTANCE
        float delta = Vector3.Distance(carTransform.position, lastPos);
        distance += delta;
        lastPos = carTransform.position;
        distanceText.text = Mathf.RoundToInt(distance) + " m";

        // SCORE
        score = distance + speed * 0.1f;
        scoreText.text = Mathf.RoundToInt(score).ToString();
    }

}
