using UnityEngine;

namespace _Recomind.Scripts.Core
{
    public abstract class InitializableMonoBehaviour : MonoBehaviour, IInitializable
    {
        public uint InitOrder;
        public virtual void Initialize(){}
    }
}