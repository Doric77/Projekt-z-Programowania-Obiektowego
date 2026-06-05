using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExitPortal : MonoBehaviour
{
    public static int requestedLevelVariant = 0;

    public string targetSceneName = "Level2";
    public int targetLevelVariant = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name != "Player" || string.IsNullOrWhiteSpace(targetSceneName))
        {
            return;
        }

        requestedLevelVariant = targetLevelVariant;
        SceneManager.LoadScene(targetSceneName);
    }
}
