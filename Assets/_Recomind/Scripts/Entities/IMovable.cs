using UnityEngine;

namespace _Recomind.Scripts.Entities
{
    public interface IMovable
    {
        void Jump();
        void Move(Vector2 direction);
    }
}