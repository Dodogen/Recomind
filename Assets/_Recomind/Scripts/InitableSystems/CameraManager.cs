using _Recomind.Scripts.Core;
using _Recomind.Scripts.Util;
using Unity.Cinemachine;
using UnityEngine;

namespace _Recomind.Scripts.InitableSystems
{
    public class CameraManager: InitializableMonoBehaviour
    {
        [SerializeField] private CinemachineCamera followCamera;
        [SerializeField] private CinemachineCamera cutsceneCamera;

        private GameObject _followTarget;

        public override void Initialize()
        {
            base.Initialize();
            _followTarget = ServiceLocator.GetSystem<PlayerManager>().Player.gameObject;
            SetFollowCameraTarget(_followTarget.transform);
        }

        private void SetFollowCameraTarget(Transform followTarget)
        {
            followCamera.Follow = followTarget;
            followCamera.LookAt = followTarget;
            followCamera.Priority = 10;
        }
    }
}