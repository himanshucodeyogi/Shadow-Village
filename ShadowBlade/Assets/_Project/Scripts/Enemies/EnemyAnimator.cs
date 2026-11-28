using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Picks the enemy's sprite from its state: walk cycle while moving, idle when standing,
    /// and the wind-up and strike poses during attacks (PRD 6.3 telegraphs).
    /// </summary>
    [RequireComponent(typeof(EnemyBase))]
    public class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Sprite idle;
        [SerializeField] private Sprite[] walk = System.Array.Empty<Sprite>();
        [SerializeField] private Sprite windUp;
        [SerializeField] private Sprite strike;
        [SerializeField, Min(0f)] private float walkFramesPerSecond = 8f;

        private EnemyBase enemy;
        private float walkCycle;

        private void Awake() => enemy = GetComponent<EnemyBase>();

        private void LateUpdate()
        {
            if (enemy.State == EnemyState.Dead)
                return;
            body.sprite = Current();
        }

        private Sprite Current()
        {
            switch (enemy.Pose)
            {
                case EnemyPose.WindUp when windUp != null:
                    return windUp;
                case EnemyPose.Strike when strike != null:
                    return strike;
            }

            if (enemy.IsMoving && walk.Length > 0)
            {
                walkCycle += Time.deltaTime * walkFramesPerSecond;
                return walk[(int)walkCycle % walk.Length];
            }
            return idle;
        }
    }
}
