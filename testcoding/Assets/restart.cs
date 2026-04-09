using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public GameObject menuPanel;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 10f)
        {
            menuPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }
}