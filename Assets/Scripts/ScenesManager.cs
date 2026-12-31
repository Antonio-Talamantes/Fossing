using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    private const int GameScene = 1;
    private AsyncOperation pendingLoad;

    public void Playable()
    {
        if (pendingLoad != null && !pendingLoad.isDone) return;

        if (SceneManager.sceneCountInBuildSettings <= GameScene)
        {
            Debug.LogError("Add the gameplay scene at build index 1 before pressing Play.", this);
            return;
        }

        pendingLoad = SceneManager.LoadSceneAsync(GameScene);
    }
}
