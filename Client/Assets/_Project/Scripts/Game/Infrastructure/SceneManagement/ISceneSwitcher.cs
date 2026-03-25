using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.Infrastructure.SceneManagement
{
    public interface ISceneSwitcher
    {
        UniTask Switch(string sceneName);
    }
}