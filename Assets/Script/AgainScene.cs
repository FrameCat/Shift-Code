using UnityEngine;

public class AgainScene : MonoBehaviour
{
    public void Again()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
