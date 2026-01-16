using UnityEngine;
using UnityEngine.SceneManagement;

public class CarCollision : MonoBehaviour
{
    // Agar PlayerCar kisi obstacle se collide kare
    private void OnCollisionEnter(Collision collision)
    {
        // Agar collision object tag “Obstacle” ya “Traffic” ho
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Traffic"))
        {
            Debug.Log("Game Over! Car hit something.");

            // Option 1: reload scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            // Option 2: ya time scale 0 karke game stop
            // Time.timeScale = 0f;
        }
    }
}
