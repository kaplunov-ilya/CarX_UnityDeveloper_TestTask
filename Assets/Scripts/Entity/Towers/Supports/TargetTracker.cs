using UnityEngine;

namespace Entity.Towers.Supports
{
    public sealed class TargetTracker
    {
        private readonly Transform _rotateTransform;
        private readonly Transform _aimOrigin;
        private readonly float _rotationSpeed; // градусы в секунду
        
        public TargetTracker(Transform rotateTransform, Transform aimOrigin, float rotationSpeed)
        {
            _rotateTransform = rotateTransform;
            _aimOrigin = aimOrigin;
            _rotationSpeed = rotationSpeed;
        }
        
        public void Track(Vector3 target, float deltaTime)
        {
            Vector3 direction = target - _aimOrigin.position;

            if (direction.sqrMagnitude < 0.0001f)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            float step = _rotationSpeed * deltaTime;

            _rotateTransform.rotation = Quaternion.RotateTowards(
                _rotateTransform.rotation,
                targetRotation,
                step
                );
        }

        public bool IsLookingAt(Vector3 target)
        {
            Vector3 direction = target - _aimOrigin.position;

            if (direction.sqrMagnitude < 0.0001f)
                return true;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            return Quaternion.Angle(_rotateTransform.rotation, targetRotation) < 0.01f;
        }
    }
}