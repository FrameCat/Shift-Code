using UnityEngine;
using UnityEngine.SceneManagement;

public class WinBallBonus : MonoBehaviour
{
    public GameObject particles;
    public GameObject[] wallsObstacle;

    private void Awake()
    {
        particles.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            particles.SetActive(true);
            wallsObstacle[0].SetActive(false);
            wallsObstacle[1].SetActive(false);
            Invoke("NextBonusLevel", 3f);
        }
    }

    void NextBonusLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
