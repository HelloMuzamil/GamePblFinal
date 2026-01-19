using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Gameplay UI Groups")]
    [SerializeField] private GameObject speedGroup;      // "Speed" parent
    [SerializeField] private GameObject scoreGroup;      // "Score" parent
    [SerializeField] private GameObject distanceGroup;   // "Distance" parent
    
    [Header("Gameplay UI Texts")]
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI scoreText;
    
    [Header("Game Over Panel")]
    [SerializeField] private GameObject gameoverpanel;
    [SerializeField] private TextMeshProUGUI ActualScoreText;      // YourScoreText
    [SerializeField] private TextMeshProUGUI ActualDistanceText;   // Panel ke andar TotalDistance
    [SerializeField] private TextMeshProUGUI ActualMaximuSpeed;    // Panel ke andar MaximumSpeed

    Transform carTransform;
    Rigidbody carRb;

    float distance;
    float score;
    float maxSpeed = 0f;
    float currentSpeedKmh = 0f;
    Vector3 lastPos;

    private bool isGameOver = false;

    void Start()
    {
        // ✅ TIME SCALE RESET (safety check for scene reload)
        Time.timeScale = 1f;
        
        // 🔥 GAME START PAR GAMEPLAY UI SHOW
        if (speedGroup != null) speedGroup.SetActive(true);
        if (scoreGroup != null) scoreGroup.SetActive(true);
        if (distanceGroup != null) distanceGroup.SetActive(true);
            
        if (gameoverpanel != null)
            gameoverpanel.SetActive(false);

        // GAMEPLAY UI - INITIAL VALUES
        if (speedText) speedText.text = "0 km/h";
        if (distanceText) distanceText.text = "0 m";
        if (scoreText) scoreText.text = "0";

        // GAME OVER PANEL TEXTS - CLEAR
        if (ActualDistanceText) ActualDistanceText.text = "00km";
        if (ActualMaximuSpeed) ActualMaximuSpeed.text = "00km/h";
        if (ActualScoreText) ActualScoreText.text = "000";
    }

    public void SetCar(GameObject car)
    {
        if (car == null)
        {
            Debug.LogError("❌ Car is NULL in UIManager!");
            return;
        }

        carTransform = car.transform;
        carRb = car.GetComponent<Rigidbody>();

        if (carRb == null)
        {
            Debug.LogError("❌ Car doesn't have Rigidbody!");
            return;
        }

        if (carTransform != null)
            lastPos = carTransform.position;

        Debug.Log("✅ UI CONNECTED WITH: " + car.name);
    }

    void Update()
    {
        if (isGameOver) return;
        
        if (carTransform == null || carRb == null) return;

        // SPEED
        float currentSpeed = Vector3.Distance(carTransform.position, lastPos) / Time.deltaTime;
        currentSpeedKmh = currentSpeed * 3.6f;
        
        if (speedText) 
            speedText.text = Mathf.RoundToInt(currentSpeedKmh) + " km/h";

        // MAX SPEED
        if (currentSpeedKmh > maxSpeed)
            maxSpeed = currentSpeedKmh;

        // DISTANCE
        float delta = Vector3.Distance(carTransform.position, lastPos);
        distance += delta;
        lastPos = carTransform.position;
        
        if (distanceText)
            distanceText.text = Mathf.RoundToInt(distance) + " m";

        // SCORE
        score = distance + currentSpeed * 0.1f;
        if (scoreText)
            scoreText.text = Mathf.RoundToInt(score).ToString();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // 🔥 GAMEPLAY UI GROUPS HIDE KARO
        if (speedGroup != null) speedGroup.SetActive(false);
        if (scoreGroup != null) scoreGroup.SetActive(false);
        if (distanceGroup != null) distanceGroup.SetActive(false);

        if (gameoverpanel != null)
        {
            // VALUES SET KARO
            if (ActualDistanceText != null)
            {
                float distanceKm = distance / 1000f;
                ActualDistanceText.text = distanceKm.ToString("F2") + "km";
            }

            if (ActualMaximuSpeed != null)
            {
                ActualMaximuSpeed.text = Mathf.RoundToInt(maxSpeed) + "km/h";
            }

            if (ActualScoreText != null)
            {
                ActualScoreText.text = Mathf.RoundToInt(score).ToString();
            }

            // PANEL SHOW KARO
            gameoverpanel.SetActive(true);
            Time.timeScale = 0f;

            Debug.Log("🎮 GAME OVER - Distance: " + distance + "m, Max Speed: " + maxSpeed + "km/h, Score: " + score);
        }
    }

    public void ResetGame()
    {
        isGameOver = false;
        distance = 0f;
        score = 0f;
        maxSpeed = 0f;
        currentSpeedKmh = 0f;
        Time.timeScale = 1f;
        
        // GAMEPLAY UI WAPAS SHOW KARO
        if (speedGroup != null) speedGroup.SetActive(true);
        if (scoreGroup != null) scoreGroup.SetActive(true);
        if (distanceGroup != null) distanceGroup.SetActive(true);
            
        if (gameoverpanel != null)
            gameoverpanel.SetActive(false);
    }
    
    public void tryagain()
    {
        // ✅ PEHLE TIME SCALE RESET KARO (MAIN FIX)
        Time.timeScale = 1f;
        
        Scene currentscene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentscene.name);
    }
}