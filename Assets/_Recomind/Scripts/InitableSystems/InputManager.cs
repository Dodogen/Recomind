using System;
using _Recomind.Scripts.Core;
using UnityEngine;

namespace _Recomind.Scripts.InitableSystems
{
    public class InputManager: InitializableMonoBehaviour
    {
        [SerializeField] private PlayerInputActions inputActionsAsset;

        public PlayerInputActions CurrentInput => inputActionsAsset;

        public void SwitchToGameplayInput()
        {
            inputActionsAsset.UI.Disable();
            inputActionsAsset.Player.Enable();
        }

        public void SwitchToUiInput()
        {
            inputActionsAsset.Player.Disable();
            inputActionsAsset.UI.Enable();
        }

        public void SwitchToCutsceneInput()
        {
            throw new NotImplementedException();
        }
    }
}