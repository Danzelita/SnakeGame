using UnityEngine;

namespace _Project.Scripts.Game.UI.Screens.Core
{
    public abstract class ScreenBase : MonoBehaviour
    {
        public virtual void OnOpen() { }
        public virtual void OnClose() { }
    }
}