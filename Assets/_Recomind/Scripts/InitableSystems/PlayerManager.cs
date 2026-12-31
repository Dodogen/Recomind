using _Recomind.Scripts.Core;
using _Recomind.Scripts.Player;
using UnityEngine;

namespace _Recomind.Scripts.InitableSystems
{
    public class PlayerManager: InitializableMonoBehaviour
    {
        [SerializeField] private PlayerCharacter playerPrefab;

        public PlayerCharacter Player { get; private set; }

        public override void Initialize()
        {
            base.Initialize();

            Player = Instantiate(playerPrefab);
        }
    }
}