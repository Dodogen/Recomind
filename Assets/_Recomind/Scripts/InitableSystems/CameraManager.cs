using System;
using _Recomind.Scripts.Core;
using UnityEngine;
using Unity.Cinemachine;

namespace _Recomind.Scripts.InitableSystems
{
    public class CameraManager: InitializableMonoBehaviour
    {
        [SerializeField] private CinemachineCamera followCamera;
        [SerializeField] private CinemachineCamera cutsceneCamera;

        //TODO add follow target for player
        public override void Initialize()
        {
            base.Initialize();
            //TODO create getPlayer method
        }

        private void LateUpdate()
        {
            throw new NotImplementedException();
        }
    }
}