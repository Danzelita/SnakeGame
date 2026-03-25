using TMPro;
using UnityEngine;

namespace _Project.Scripts.Game.Gameplay.Snakes.Skins
{
    public class NicknameDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nickText;

        public void SetNickname(string nickname) => 
            _nickText.text = nickname;
    }
}