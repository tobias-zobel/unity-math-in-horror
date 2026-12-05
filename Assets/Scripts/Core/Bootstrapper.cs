/*      MATH-IN-HORROR : Bootstrapper.cs
 *      by Tobias Zobel
 *      this Script was build with the help of AI
*/

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
    // 
    public class Bootstrapper
    {
        private const string CoreSceneName = "CoreScene";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureCoreSceneIsLoaded()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).name == CoreSceneName)
                {
                    return;
                }
            }

            SceneManager.LoadScene(CoreSceneName, LoadSceneMode.Additive);
        }
    }
}
