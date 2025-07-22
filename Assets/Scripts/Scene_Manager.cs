using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LostRealms.Managers
{
    public class Scene_Manager : MonoBehaviour
    {
        #region Singleton Shit
        private static Scene_Manager _instance;
        public static Scene_Manager Instance => _instance;
        #endregion

        private void Awake()
        {
            _instance = this;
        }

        public void RestartLevel(GameObject source)
        {
            SceneManager.LoadScene(source.scene.name);
        }

        public void LoadLevel(string sceneName, GameObject source)
        {
            //SceneManager.LoadScene(sceneName);
            StartCoroutine(SceneLoader(sceneName, source));
        }


        private static IEnumerator SceneLoader(string sceneName, GameObject source)
        {
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName);
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(source.scene.name);
            loadOp.allowSceneActivation = false;
            while (!loadOp.isDone)
            {
                if (loadOp.progress >= 0.9f && unloadOp.isDone)
                {
                    Debug.Log("Scene loaded!");
                    loadOp.allowSceneActivation = true;
                    yield break;
                }
                yield return null;
            }

        }
    }
}