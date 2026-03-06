using UnityEngine;

namespace Entity.Towers.Supports
{
    public static class TurretAimPredictor
    {
        private const float DefaultConvergeTimeTolerance = 0.001f;

        public static bool GetPredictPosition(Vector3 towerPos,
                                               Vector3 towerForward,
                                               float bulletSpeed,
                                               float invRotationSpeed,
                                               Vector3 enemyPos,
                                               Vector3 enemyVel,
                                               out Vector3 aimPosition,
                                               int maxIterations = 10,
                                               float launchDelay = 0f)
        {
            if (enemyVel.sqrMagnitude < 1e-6f)
            {
                Debug.Log($"Ускорение врага 0");
                aimPosition = enemyPos;
                return true;
            }
            
            aimPosition = enemyPos;
            var lookDirection = towerForward;
            
            // Решаем фикс-точку:
            // t = launchDelay + rotateTime(t) + flightTime(t)
            // aim(t) = enemyPos + enemyVel * t
            float timeToHit = Mathf.Max(0f, launchDelay);

            for (int i = 0; i < maxIterations; i++)
            {
                var futureEnemyPos = GetEnemyPositionAtTime(enemyPos, enemyVel, timeToHit);
                var toFuture = futureEnemyPos - towerPos;

                float timeToRotate = GetRotationTime(lookDirection, toFuture, invRotationSpeed);
                float timeToIntercept = toFuture.magnitude / bulletSpeed;
                float totalTime = launchDelay + timeToRotate + timeToIntercept;

                aimPosition = futureEnemyPos;
                
                if (Mathf.Abs(totalTime - timeToHit) <= DefaultConvergeTimeTolerance)
                    return true;

                timeToHit = totalTime;
                lookDirection = GetForwardToPoint(towerPos, aimPosition);
            }
            
            return false;
        }
        
        private static float GetRotationTime(
            Vector3 towerForward,
            Vector3 toTarget,
            float invRotationSpeed)
        {
            float dx = toTarget.x;
            float dz = toTarget.z;
            float fx = towerForward.x;
            float fz = towerForward.z;

            float invLenT = 1f / Mathf.Sqrt(dx * dx + dz * dz);
            float invLenF = 1f / Mathf.Sqrt(fx * fx + fz * fz);
            float cosAngle = (dx * fx + dz * fz) * invLenT * invLenF;

            float angle = Mathf.Acos(Mathf.Clamp(cosAngle, -1f, 1f)) * Mathf.Rad2Deg;
            return angle * invRotationSpeed;
        }
        
        private static Vector3 GetEnemyPositionAtTime(Vector3 enemyPos, Vector3 enemyVel, float time)
        {
            return new Vector3(
                enemyPos.x + enemyVel.x * time,
                enemyPos.y + enemyVel.y * time,
                enemyPos.z + enemyVel.z * time
                );
        }
        
        private static Vector3 GetForwardToPoint(Vector3 towerPos, Vector3 targetPoint)
        {
            float dx = targetPoint.x - towerPos.x;
            float dz = targetPoint.z - towerPos.z;

            float invLen = 1f / Mathf.Sqrt(dx * dx + dz * dz);
            return new Vector3(dx * invLen, 0f, dz * invLen);
        }
    }
}