using UnityEngine;
using UnityEngine.SceneManagement;

public class GarageCarSelector : MonoBehaviour
{
    public GameObject[] cars;
    private int currentCarIndex = 0;

    void Start()
    {
        ShowCar(currentCarIndex);
    }

    void ShowCar(int index)
    {
        for (int i = 0; i < cars.Length; i++)
            cars[i].SetActive(i == index);
    }

    public void NextCar()
    {
        currentCarIndex = (currentCarIndex + 1) % cars.Length;
        ShowCar(currentCarIndex);
    }

    public void PreviousCar()
    {
        currentCarIndex--;
        if (currentCarIndex < 0)
            currentCarIndex = cars.Length - 1;

        ShowCar(currentCarIndex);
    }

    public void PlayGame()
    {
        PlayerPrefs.SetInt("SelectedCar", currentCarIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene("RoadScene"); // road scene ka naam same
    }
}
