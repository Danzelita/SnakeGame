using _Project.Scripts.Game.UI.Screens.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.UI.Services.Screen
{
    public interface IScreenService
    {
        UniTask SetScreen<TScreen>() where TScreen : ScreenBase;
    }
}