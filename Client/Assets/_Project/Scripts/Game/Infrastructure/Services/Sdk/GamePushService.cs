using Cysharp.Threading.Tasks;
using GamePush;

namespace _Project.Scripts.Game.Infrastructure.Services.Sdk
{
    public class GamePushService : ISdkService
    {
        public UniTask InitializeAsync()
        {
            while (GP_Init.isReady == false)
                return UniTask.NextFrame();
            
            return UniTask.CompletedTask;
        }
    }
}