using Common;
using UnityEngine;

namespace SpaceShooter
{
    public class Projectile : ProjectileBase
    {
        [SerializeField] private ImpactEffect m_ImpactEffectPrefab;
        protected override void OnHit(DestructibleBase destructible)
        {
            if (destructible is Destructible spaceShooterDestructible)
            {
                if (m_parent == Player.Instance.ActiveShip)
                {
                    Player.Instance.AddScore(spaceShooterDestructible.ScoreValue);

                    if (destructible is SpaceShip)
                    {
                        if (destructible.HitPoints <= 0)
                            Player.Instance.AddKill();
                    }
                }
            }

        }

        protected override void OnProjectileLifeEnd(Collider2D col, Vector2 pos)
        {
            if (m_ImpactEffectPrefab != null)
                Instantiate(m_ImpactEffectPrefab, pos, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
