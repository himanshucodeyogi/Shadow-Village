using Game.Player;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Enemy sight (PRD 6.3): range + angle in the facing direction, with a line-of-sight check
    /// against Ground so walls block vision. A disguised player is never seen.
    /// </summary>
    public class VisionCone : MonoBehaviour
    {
        private static readonly Vector2 PlayerChestOffset = new(0f, 1.1f);

        [SerializeField] private Vector2 eyeOffset = new(0f, 1.5f);
        [SerializeField] private LayerMask obstacleMask;
        [Tooltip("Degrees the cone points up (+) or down (−); tower gunners look down at the path.")]
        [SerializeField, Range(-80f, 80f)] private float tilt;

        public Vector2 Eye => (Vector2)transform.position + eyeOffset;

        private Vector2 Forward(int facing) => Quaternion.Euler(0f, 0f, tilt * facing) * new Vector2(facing, 0f);

        public bool CanSee(PlayerController target, int facing, float range, float angle)
        {
            if (target == null || !target.IsAlive || target.IsDisguised)
                return false;

            Vector2 eye = Eye;
            Vector2 targetPoint = (Vector2)target.transform.position + PlayerChestOffset;
            Vector2 toTarget = targetPoint - eye;
            if (toTarget.sqrMagnitude > range * range)
                return false;
            if (Vector2.Angle(Forward(facing), toTarget) > angle * 0.5f)
                return false;

            return !Physics2D.Linecast(eye, targetPoint, obstacleMask);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            var enemy = GetComponent<EnemyBase>();
            if (enemy == null || enemy.Config == null)
                return;

            float range = enemy.Config.VisionRange;
            float half = enemy.Config.VisionAngle * 0.5f;
            Vector2 forward = Forward(enemy.Facing == 0 ? -1 : enemy.Facing);
            Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.8f);
            Gizmos.DrawLine(Eye, Eye + (Vector2)(Quaternion.Euler(0f, 0f, half) * forward) * range);
            Gizmos.DrawLine(Eye, Eye + (Vector2)(Quaternion.Euler(0f, 0f, -half) * forward) * range);
        }
#endif
    }
}
