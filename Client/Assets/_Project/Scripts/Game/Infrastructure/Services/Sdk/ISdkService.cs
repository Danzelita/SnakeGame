using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.Infrastructure.Services.Sdk
{
    public interface ISdkService
    {
        public UniTask InitializeAsync();
    }
}