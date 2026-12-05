/*      MATH-IN-HORROR : SceneLoader.cs
 *      by Tobias Zobel
 *      this Script was build with the help of AI
*/

using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

namespace Core
{
    // A script to prevent redundant game objects. Only one player, camera, etc. needed
    public class SceneLoader : MonoBehaviour
    {
        private static SceneLoader Instance { get; set; }

        [Header("Player References")] 
        [SerializeField] private Transform playerTransform;
        [SerializeField] private CharacterController characterController;
        
        [Header("Default Scene")] 
        [SerializeField] private string firstSceneToLoad = "NonEuclideanRooms";

        private string _currentLoadedScene;
        private bool _isLoading;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            if (SceneManager.sceneCount > 1)
            {
                for (int sceneIndex = 0; sceneIndex < SceneManager.sceneCount; sceneIndex++)
                {
                    Scene scene = SceneManager.GetSceneAt(sceneIndex);
                    if (scene.name != gameObject.scene.name)
                    {
                        _currentLoadedScene = scene.name;
                        SceneManager.SetActiveScene(scene);
                        MovePlayerToSpawnPoint();
                        return;
                    }
                }
            }

            if (!string.IsNullOrEmpty(firstSceneToLoad))
            {
                LoadScene(firstSceneToLoad);
            }
        }

        public void LoadScene(string sceneName)
        {
            if (_isLoading || sceneName == _currentLoadedScene) return;
            StartCoroutine(SwitchSceneRoutine(sceneName));
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator SwitchSceneRoutine(string newSceneName)
        {
            _isLoading = true;

            if (!string.IsNullOrEmpty(_currentLoadedScene))
            {
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(_currentLoadedScene);
                if (unloadOp != null)
                {
                    while (!unloadOp.isDone) yield return null;
                }
            }

            AsyncOperation loadOp = SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive);
            if (loadOp == null)
            {
                Debug.LogError($"[SceneLoader] Couldn't load '{newSceneName}'");
                _isLoading = false;
                yield break;
            }

            while (!loadOp.isDone) yield return null;

            _currentLoadedScene = newSceneName;

            Scene loadedScene = SceneManager.GetSceneByName(newSceneName);
            if (loadedScene.IsValid())
            {
                SceneManager.SetActiveScene(loadedScene);
            }

            MovePlayerToSpawnPoint();
            _isLoading = false;
        }

        // Move Player at spawnPoint of the scene
        private void MovePlayerToSpawnPoint()
        {
            GameObject spawnPoint = GameObject.FindWithTag("Respawn");
            if (spawnPoint == null)
            {
                Debug.LogWarning($"[SceneLoader] No game object with Tag 'Respawn' in {_currentLoadedScene}");
                return;
            }

            if (playerTransform != null)
            {
                if (characterController != null)
                {
                    characterController.enabled = false;
                }

                playerTransform.SetPositionAndRotation(spawnPoint.transform.position, spawnPoint.transform.rotation);

                if (characterController != null)
                {
                    characterController.enabled = true;
                }
            }
        }
    }
}
