using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.Game.Infrastructure.SceneManagement
{
    public class SceneSwitcher : ISceneSwitcher
    {
        public async UniTask Switch(string sceneName)
        {
            //await LoadSceneAsync("Boot");
            await LoadSceneAsync(sceneName);
        }

        private UniTask LoadSceneAsync(string sceneName) =>
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single).ToUniTask();
    }
}